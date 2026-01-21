using Mirror;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class QuizManager : NetworkBehaviour
{
    public static QuizManager Instance { get; private set; }

    [Header("Settings")]
    public int totalQuestions = 5;
    public int scoreForCorrect = 100;
    public int scoreForWrong = -50;
    public float buzzInTimeLimit = 5f;
    public float answerTimeLimit = 10f;
    public float showQuestionDelay = 2f;
    public float showAnswerDelay = 2f;
    public float betweenQuestionDelay = 2f;

    [Header("Questions")]
    public List<QuestionSO> questionPool;

    // === 同步狀態 ===
    [SyncVar(hook = nameof(OnQuestionChanged))]
    public QuestionData currentQuestion;

    [SyncVar(hook = nameof(OnStateChanged))]
    public QuizState quizState = QuizState.Idle;

    [SyncVar(hook = nameof(OnQuestionIndexChanged))]
    public int currentQuestionIndex = 0;

    [SyncVar(hook = nameof(OnTimerChanged))]
    public float timer = 0;

    [SyncVar(hook = nameof(OnBuzzedPlayerChanged))]
    public uint buzzedInPlayerId = 0;

    // === 事件 ===
    public event System.Action<QuestionData> OnQuestionUpdated;
    public event System.Action<QuizState> OnStateUpdated;
    public event System.Action<int> OnQuestionIndexUpdated;
    public event System.Action<float> OnTimerUpdated;
    public event System.Action<PlayerNetwork> OnPlayerBuzzedIn;
    public event System.Action<PlayerNetwork, bool, int> OnAnswerResult;
    public event System.Action OnQuizEnded;

    // 內部狀態
    private List<QuestionSO> shuffledQuestions;
    private bool answerSubmitted = false;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // === SyncVar Hooks ===
    void OnQuestionChanged(QuestionData oldQ, QuestionData newQ)
    {
        OnQuestionUpdated?.Invoke(newQ);
    }

    void OnStateChanged(QuizState oldState, QuizState newState)
    {
        Debug.Log($"[Quiz] State: {oldState} → {newState}");
        OnStateUpdated?.Invoke(newState);
    }

    void OnQuestionIndexChanged(int oldIndex, int newIndex)
    {
        OnQuestionIndexUpdated?.Invoke(newIndex);
    }

    void OnTimerChanged(float oldTime, float newTime)
    {
        OnTimerUpdated?.Invoke(newTime);
    }

    void OnBuzzedPlayerChanged(uint oldId, uint newId)
    {
        if (newId != 0)
        {
            var player = GetPlayerByNetId(newId);
            if (player != null)
            {
                OnPlayerBuzzedIn?.Invoke(player);
            }
        }
    }

    // === 開始遊戲 ===
    public override void OnStartServer()
    {
        base.OnStartServer();

        // 場景載入後自動開始
        StartCoroutine(WaitAndStart());
    }

    [Server]
    IEnumerator WaitAndStart()
    {
        yield return new WaitForSeconds(1f);
        StartQuiz();
    }

    [Server]
    public void StartQuiz()
    {
        if (questionPool == null || questionPool.Count == 0)
        {
            Debug.LogError("[Quiz] No questions in pool!");
            return;
        }

        // 洗牌題目
        shuffledQuestions = questionPool
            .OrderBy(x => Random.value)
            .Take(totalQuestions)
            .ToList();

        currentQuestionIndex = 0;

        Debug.Log($"[Quiz] Starting quiz with {shuffledQuestions.Count} questions");

        RpcOnQuizStart();
        StartCoroutine(QuizLoop());
    }

    [ClientRpc]
    void RpcOnQuizStart()
    {
        Debug.Log("[Quiz] Quiz started!");
    }

    [Server]
    IEnumerator QuizLoop()
    {
        for (int i = 0; i < shuffledQuestions.Count; i++)
        {
            currentQuestionIndex = i + 1;

            // 1. 顯示題目
            yield return ShowQuestion(shuffledQuestions[i]);

            // 2. 等待搶答
            yield return WaitForBuzzIn();

            // 3. 如果有人搶答,等待答案
            if (buzzedInPlayerId != 0)
            {
                yield return WaitForAnswer();
            }
            else
            {
                // 沒人搶答,顯示答案
                RpcShowTimeUp();
            }

            // 4. 顯示正確答案
            yield return ShowCorrectAnswer();

            // 5. 間隔
            yield return new WaitForSeconds(betweenQuestionDelay);
        }

        // 遊戲結束
        EndQuiz();
    }

    [Server]
    IEnumerator ShowQuestion(QuestionSO question)
    {
        quizState = QuizState.ShowingQuestion;
        currentQuestion = QuestionData.FromSO(question);
        buzzedInPlayerId = 0;
        answerSubmitted = false;

        Debug.Log($"[Quiz] Question {currentQuestionIndex}: {question.questionText}");

        yield return new WaitForSeconds(showQuestionDelay);
    }

    [Server]
    IEnumerator WaitForBuzzIn()
    {
        quizState = QuizState.WaitingBuzzIn;
        timer = buzzInTimeLimit;

        while (timer > 0 && buzzedInPlayerId == 0)
        {
            yield return new WaitForSeconds(0.1f);
            timer = Mathf.Max(0, timer - 0.1f);
        }

        Debug.Log(buzzedInPlayerId != 0
            ? $"[Quiz] Player {buzzedInPlayerId} buzzed in!"
            : "[Quiz] No one buzzed in");
    }

    [Server]
    IEnumerator WaitForAnswer()
    {
        quizState = QuizState.WaitingAnswer;
        timer = answerTimeLimit;
        answerSubmitted = false;

        while (timer > 0 && !answerSubmitted)
        {
            yield return new WaitForSeconds(0.1f);
            timer = Mathf.Max(0, timer - 0.1f);
        }

        // 時間到還沒回答,算答錯
        if (!answerSubmitted)
        {
            var player = GetPlayerByNetId(buzzedInPlayerId);
            if (player != null)
            {
                player.AddScore(scoreForWrong);
                player.RpcShowWrongEffect();
                RpcShowAnswerResult(player.netId, false, currentQuestion.correctAnswerIndex);
            }
        }
    }

    [Server]
    IEnumerator ShowCorrectAnswer()
    {
        quizState = QuizState.ShowingAnswer;
        yield return new WaitForSeconds(showAnswerDelay);
    }

    // === 搶答和答題 ===
    [Server]
    public void TryBuzzIn(PlayerNetwork player)
    {
        if (quizState != QuizState.WaitingBuzzIn)
        {
            Debug.Log($"[Quiz] Buzz rejected: wrong state ({quizState})");
            return;
        }

        if (buzzedInPlayerId != 0)
        {
            Debug.Log("[Quiz] Buzz rejected: someone already buzzed");
            return;
        }

        buzzedInPlayerId = player.netId;
        player.RpcShowBuzzInEffect();
        RpcOnPlayerBuzzIn(player.netId);

        Debug.Log($"[Quiz] {player.playerName} buzzed in!");
    }

    [Server]
    public void SubmitAnswer(PlayerNetwork player, int answerIndex)
    {
        if (quizState != QuizState.WaitingAnswer)
        {
            Debug.Log("[Quiz] Answer rejected: wrong state");
            return;
        }

        if (player.netId != buzzedInPlayerId)
        {
            Debug.Log("[Quiz] Answer rejected: not the buzzed player");
            return;
        }

        if (answerSubmitted)
        {
            Debug.Log("[Quiz] Answer rejected: already submitted");
            return;
        }

        answerSubmitted = true;
        bool correct = answerIndex == currentQuestion.correctAnswerIndex;

        if (correct)
        {
            player.AddScore(scoreForCorrect);
            player.RpcShowCorrectEffect();
        }
        else
        {
            player.AddScore(scoreForWrong);
            player.RpcShowWrongEffect();
        }

        Debug.Log($"[Quiz] {player.playerName} answered {(correct ? "correctly" : "wrong")}");

        RpcShowAnswerResult(player.netId, correct, currentQuestion.correctAnswerIndex);
    }

    [Server]
    void EndQuiz()
    {
        quizState = QuizState.Ended;

        // 計算排名
        var players = FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None)
            .OrderByDescending(p => p.score)
            .ToList();

        Debug.Log("=== Final Results ===");
        for (int i = 0; i < players.Count; i++)
        {
            Debug.Log($"{i + 1}. {players[i].playerName}: {players[i].score}");
        }

        RpcShowFinalResults();
    }

    // === ClientRpc ===
    [ClientRpc]
    void RpcOnPlayerBuzzIn(uint playerId)
    {
        var player = GetPlayerByNetId(playerId);
        Debug.Log($"[Client] {player?.playerName} buzzed in!");
    }

    [ClientRpc]
    void RpcShowAnswerResult(uint playerId, bool correct, int correctIndex)
    {
        var player = GetPlayerByNetId(playerId);
        OnAnswerResult?.Invoke(player, correct, correctIndex);
    }

    [ClientRpc]
    void RpcShowTimeUp()
    {
        Debug.Log("[Client] Time's up! No one buzzed in.");
    }

    [ClientRpc]
    void RpcShowFinalResults()
    {
        Debug.Log("[Client] Quiz ended!");
        OnQuizEnded?.Invoke();
    }

    // === Helper ===
    PlayerNetwork GetPlayerByNetId(uint netId)
    {
        return FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None)
            .FirstOrDefault(p => p.netId == netId);
    }

    public List<PlayerNetwork> GetAllPlayers()
    {
        return FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None).ToList();
    }

    public List<PlayerNetwork> GetRankedPlayers()
    {
        return GetAllPlayers().OrderByDescending(p => p.score).ToList();
    }
}
