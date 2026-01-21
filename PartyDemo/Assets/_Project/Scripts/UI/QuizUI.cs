using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using Mirror;

public class QuizUI : MonoBehaviour
{
    [Header("Question")]
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI questionNumberText;

    [Header("Timer")]
    public TextMeshProUGUI timerText;
    public Image timerFill;

    [Header("Options")]
    public Button[] optionButtons;
    public TextMeshProUGUI[] optionTexts;
    public Image[] optionBackgrounds;

    [Header("Buzz In")]
    public Button buzzInButton;
    public TextMeshProUGUI buzzInText;

    [Header("Status")]
    public GameObject waitingPanel;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI buzzedPlayerText;

    [Header("Result")]
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;

    [Header("Scoreboard")]
    public Transform scoreboardContainer;
    public GameObject scoreEntryPrefab;

    [Header("Final Results")]
    public GameObject finalResultsPanel;
    public Transform finalRankingContainer;
    public Button returnToLobbyButton;

    [Header("Colors")]
    public Color defaultOptionColor = Color.white;
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;
    public Color selectedColor = Color.yellow;

    private Dictionary<uint, GameObject> scoreEntries = new Dictionary<uint, GameObject>();
    private QuizManager quizManager;
    private float maxTime = 10f;

    void Start()
    {
        quizManager = QuizManager.Instance;

        if (quizManager != null)
        {
            quizManager.OnQuestionUpdated += UpdateQuestion;
            quizManager.OnStateUpdated += UpdateState;
            quizManager.OnTimerUpdated += UpdateTimer;
            quizManager.OnQuestionIndexUpdated += UpdateQuestionNumber;
            quizManager.OnPlayerBuzzedIn += OnPlayerBuzzedIn;
            quizManager.OnAnswerResult += OnAnswerResult;
            quizManager.OnQuizEnded += OnQuizEnded;
        }

        // 綁定按鈕
        buzzInButton.onClick.AddListener(OnBuzzInClicked);
        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i;
            optionButtons[i].onClick.AddListener(() => OnOptionClicked(index));
        }

        if (returnToLobbyButton != null)
        {
            returnToLobbyButton.onClick.AddListener(OnReturnToLobbyClicked);
        }

        // 訂閱玩家事件
        PlayerNetwork.OnPlayerJoined += OnPlayerJoined;
        PlayerNetwork.OnPlayerLeft += OnPlayerLeft;

        // 初始化已存在的玩家
        foreach (var player in FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None))
        {
            OnPlayerJoined(player);
        }

        // 初始狀態
        finalResultsPanel.SetActive(false);
        resultPanel.SetActive(false);
        ResetOptions();
    }

    void OnDestroy()
    {
        if (quizManager != null)
        {
            quizManager.OnQuestionUpdated -= UpdateQuestion;
            quizManager.OnStateUpdated -= UpdateState;
            quizManager.OnTimerUpdated -= UpdateTimer;
            quizManager.OnQuestionIndexUpdated -= UpdateQuestionNumber;
            quizManager.OnPlayerBuzzedIn -= OnPlayerBuzzedIn;
            quizManager.OnAnswerResult -= OnAnswerResult;
            quizManager.OnQuizEnded -= OnQuizEnded;
        }

        PlayerNetwork.OnPlayerJoined -= OnPlayerJoined;
        PlayerNetwork.OnPlayerLeft -= OnPlayerLeft;
    }

    void UpdateQuestion(QuestionData question)
    {
        questionText.text = question.questionText;

        for (int i = 0; i < optionTexts.Length; i++)
        {
            optionTexts[i].text = $"{(char)('A' + i)}. {question.GetOption(i)}";
        }

        ResetOptions();
    }

    void UpdateState(QuizState state)
    {
        // 重設 UI
        resultPanel.SetActive(false);
        waitingPanel.SetActive(false);
        buzzedPlayerText.text = "";

        switch (state)
        {
            case QuizState.ShowingQuestion:
                statusText.text = "Get ready...";
                buzzInButton.gameObject.SetActive(false);
                SetOptionsInteractable(false);
                ResetOptions();
                break;

            case QuizState.WaitingBuzzIn:
                statusText.text = "BUZZ IN!";
                buzzInButton.gameObject.SetActive(true);
                buzzInButton.interactable = true;
                buzzInText.text = "BUZZ!";
                SetOptionsInteractable(false);
                maxTime = quizManager.buzzInTimeLimit;
                break;

            case QuizState.WaitingAnswer:
                statusText.text = "Select your answer!";
                buzzInButton.gameObject.SetActive(false);

                // 只有搶到的人可以選答案
                bool canAnswer = PlayerNetwork.LocalPlayer != null &&
                                 PlayerNetwork.LocalPlayer.netId == quizManager.buzzedInPlayerId;
                SetOptionsInteractable(canAnswer);
                maxTime = quizManager.answerTimeLimit;
                break;

            case QuizState.ShowingAnswer:
                statusText.text = "Answer revealed!";
                buzzInButton.gameObject.SetActive(false);
                SetOptionsInteractable(false);
                break;

            case QuizState.Ended:
                // 由 OnQuizEnded 處理
                break;
        }
    }

    void UpdateTimer(float time)
    {
        timerText.text = Mathf.CeilToInt(time).ToString();
        timerFill.fillAmount = time / maxTime;

        // 時間緊迫時變紅
        timerText.color = time <= 3 ? Color.red : Color.white;
    }

    void UpdateQuestionNumber(int number)
    {
        questionNumberText.text = $"Question {number}/{quizManager.totalQuestions}";
    }

    void OnPlayerBuzzedIn(PlayerNetwork player)
    {
        buzzedPlayerText.text = $"{player.playerName} buzzed in!";

        // 禁用搶答按鈕
        if (PlayerNetwork.LocalPlayer != null && PlayerNetwork.LocalPlayer.netId != player.netId)
        {
            buzzInButton.interactable = false;
            buzzInText.text = "Too late!";
        }
    }

    void OnAnswerResult(PlayerNetwork player, bool correct, int correctIndex)
    {
        resultPanel.SetActive(true);

        if (correct)
        {
            resultText.text = $"{player.playerName} is correct! +{quizManager.scoreForCorrect}";
            resultText.color = correctColor;
        }
        else
        {
            resultText.text = $"{player.playerName} is wrong! {quizManager.scoreForWrong}";
            resultText.color = wrongColor;
        }

        // 高亮正確答案
        for (int i = 0; i < optionBackgrounds.Length; i++)
        {
            if (i == correctIndex)
            {
                optionBackgrounds[i].color = correctColor;
            }
        }
    }

    void OnQuizEnded()
    {
        finalResultsPanel.SetActive(true);

        // 清空並重建排名
        foreach (Transform child in finalRankingContainer)
        {
            Destroy(child.gameObject);
        }

        var rankedPlayers = quizManager.GetRankedPlayers();
        for (int i = 0; i < rankedPlayers.Count; i++)
        {
            var entry = Instantiate(scoreEntryPrefab, finalRankingContainer);
            var texts = entry.GetComponentsInChildren<TextMeshProUGUI>();
            if (texts.Length >= 2)
            {
                texts[0].text = $"{i + 1}. {rankedPlayers[i].playerName}";
                texts[1].text = rankedPlayers[i].score.ToString();
            }

            // 第一名特殊顏色
            if (i == 0)
            {
                var image = entry.GetComponent<Image>();
                if (image != null) image.color = new Color(1f, 0.84f, 0f, 0.5f);
            }
        }
    }

    void OnBuzzInClicked()
    {
        if (PlayerNetwork.LocalPlayer != null)
        {
            PlayerNetwork.LocalPlayer.CmdBuzzIn();
            buzzInButton.interactable = false;
            buzzInText.text = "Waiting...";
        }
    }

    void OnOptionClicked(int index)
    {
        if (PlayerNetwork.LocalPlayer != null)
        {
            PlayerNetwork.LocalPlayer.CmdSubmitAnswer(index);
            SetOptionsInteractable(false);

            // 標記選擇的選項
            optionBackgrounds[index].color = selectedColor;
        }
    }

    void OnReturnToLobbyClicked()
    {
        // 只有 Host 可以觸發
        if (NetworkServer.active)
        {
            GameNetworkManager.Instance?.ReturnToLobby();
        }
    }

    void SetOptionsInteractable(bool interactable)
    {
        foreach (var button in optionButtons)
        {
            button.interactable = interactable;
        }
    }

    void ResetOptions()
    {
        foreach (var bg in optionBackgrounds)
        {
            bg.color = defaultOptionColor;
        }
    }

    // === Scoreboard ===
    void OnPlayerJoined(PlayerNetwork player)
    {
        var entry = Instantiate(scoreEntryPrefab, scoreboardContainer);
        scoreEntries[player.netId] = entry;
        UpdateScoreEntry(player);

        player.OnScoreUpdated += _ => UpdateScoreEntry(player);
        player.OnNameUpdated += _ => UpdateScoreEntry(player);
    }

    void OnPlayerLeft(PlayerNetwork player)
    {
        if (scoreEntries.TryGetValue(player.netId, out var entry))
        {
            Destroy(entry);
            scoreEntries.Remove(player.netId);
        }
    }

    void UpdateScoreEntry(PlayerNetwork player)
    {
        if (!scoreEntries.TryGetValue(player.netId, out var entry)) return;

        var texts = entry.GetComponentsInChildren<TextMeshProUGUI>();
        if (texts.Length >= 2)
        {
            texts[0].text = player.playerName;
            texts[1].text = player.score.ToString();
        }

        // 排序計分板
        SortScoreboard();
    }

    void SortScoreboard()
    {
        var players = FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None)
            .OrderByDescending(p => p.score)
            .ToList();

        for (int i = 0; i < players.Count; i++)
        {
            if (scoreEntries.TryGetValue(players[i].netId, out var entry))
            {
                entry.transform.SetSiblingIndex(i);
            }
        }
    }
}
