using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Text;
using System.Collections.Generic;

/// <summary>
/// 完全自動化測試系統 - 自動執行 Host/Join/Ready/場景切換測試
/// </summary>
public class FullAutoTester : MonoBehaviour
{
    private static FullAutoTester instance;
    private List<string> testLog = new List<string>();
    private float testStartTime;
    private bool isHost;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        testStartTime = Time.time;

        // 判斷是 Host 還是 Client
        isHost = !IsCloneProject();

        Log($"=== 自動化測試開始 ===");
        Log($"模式: {(isHost ? "Host" : "Client")}");
        Log($"時間: {System.DateTime.Now:HH:mm:ss}");

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Log($"場景載入: {scene.name}");

        if (scene.name == "MainMenu")
        {
            StartCoroutine(HandleMainMenu());
        }
        else if (scene.name == "Lobby")
        {
            StartCoroutine(HandleLobby());
        }
        else if (scene.name == "QuizGame")
        {
            StartCoroutine(HandleQuizGame());
        }
    }

    IEnumerator HandleMainMenu()
    {
        yield return new WaitForSeconds(1f);

        var mainMenuUI = FindObjectOfType<MainMenuUI>();
        if (mainMenuUI == null)
        {
            LogError("找不到 MainMenuUI");
            yield break;
        }

        if (isHost)
        {
            Log("[Host] 準備點擊 Host Game...");

            // 設置玩家名稱
            if (mainMenuUI.playerNameInput != null)
            {
                mainMenuUI.playerNameInput.text = "Auto Host";
            }

            yield return new WaitForSeconds(0.5f);

            // 點擊 Host Button
            if (mainMenuUI.hostButton != null)
            {
                Log("[Host] 點擊 Host Game");
                mainMenuUI.hostButton.onClick.Invoke();
            }
            else
            {
                LogError("[Host] Host Button 為空");
            }
        }
        else
        {
            Log("[Client] 準備點擊 Join Game...");

            // 設置玩家名稱和 IP
            if (mainMenuUI.playerNameInput != null)
            {
                mainMenuUI.playerNameInput.text = "Auto Client";
            }
            if (mainMenuUI.ipAddressInput != null)
            {
                mainMenuUI.ipAddressInput.text = "127.0.0.1";
            }

            yield return new WaitForSeconds(1f); // Client 多等一點，確保 Host 先啟動

            // 點擊 Join Button
            if (mainMenuUI.joinButton != null)
            {
                Log("[Client] 點擊 Join Game");
                mainMenuUI.joinButton.onClick.Invoke();
            }
            else
            {
                LogError("[Client] Join Button 為空");
            }
        }
    }

    IEnumerator HandleLobby()
    {
        yield return new WaitForSeconds(2f); // 等待網路初始化

        Log($"[Lobby] 進入 Lobby 場景");

        // 檢查玩家
        var players = FindObjectsOfType<PlayerNetwork>();
        Log($"[Lobby] 找到 {players.Length} 個玩家");
        foreach (var player in players)
        {
            Log($"  - {player.playerName} (isLocal: {player.isLocalPlayer})");
        }

        // 檢查 LobbyUI
        var lobbyUI = FindObjectOfType<LobbyUI>();
        if (lobbyUI == null)
        {
            LogError("[Lobby] 找不到 LobbyUI");
            yield break;
        }

        Log("[Lobby] LobbyUI 找到");

        // 等待一下，確保網路同步完成
        yield return new WaitForSeconds(2f);

        // 自動點擊 Ready
        Log("[Lobby] 準備點擊 Ready 按鈕...");
        if (lobbyUI.readyButton != null)
        {
            Log("[Lobby] 點擊 Ready!");
            lobbyUI.readyButton.onClick.Invoke();

            // 驗證 Ready 狀態
            yield return new WaitForSeconds(0.5f);
            var localPlayer = PlayerNetwork.LocalPlayer;
            if (localPlayer != null)
            {
                Log($"[Lobby] Ready 狀態: {localPlayer.isReady}");
            }
        }
        else
        {
            LogError("[Lobby] Ready Button 為空");
        }

        // 等待倒數和場景切換
        Log("[Lobby] 等待倒數和場景切換...");
    }

    IEnumerator HandleQuizGame()
    {
        yield return new WaitForSeconds(2f);

        Log($"[QuizGame] ✓ 成功進入 QuizGame 場景!");

        // 檢查玩家
        var players = FindObjectsOfType<PlayerNetwork>();
        Log($"[QuizGame] 找到 {players.Length} 個玩家");
        foreach (var player in players)
        {
            Log($"  - {player.playerName} (Index: {player.playerIndex}, Color: {player.playerColor})");
        }

        // 檢查 QuizManager
        var quizManager = FindObjectOfType<QuizManager>();
        if (quizManager != null)
        {
            Log("[QuizGame] ✓ QuizManager 存在");
        }
        else
        {
            LogError("[QuizGame] QuizManager 不存在");
        }

        // 檢查 QuizUI
        var quizUI = FindObjectOfType<QuizUI>();
        if (quizUI != null)
        {
            Log("[QuizGame] ✓ QuizUI 存在");
        }
        else
        {
            LogError("[QuizGame] QuizUI 不存在");
        }

        // 等待一下後生成最終報告
        yield return new WaitForSeconds(3f);
        GenerateFinalReport();
    }

    void GenerateFinalReport()
    {
        float testDuration = Time.time - testStartTime;

        StringBuilder report = new StringBuilder();
        report.AppendLine("\n" + new string('=', 70));
        report.AppendLine("=== 自動化測試完成報告 ===");
        report.AppendLine(new string('=', 70));

        foreach (var log in testLog)
        {
            report.AppendLine(log);
        }

        report.AppendLine($"\n總測試時間: {testDuration:F1} 秒");
        report.AppendLine(new string('=', 70));

        Debug.Log(report.ToString());

        // 保存報告到文件
        SaveReportToFile(report.ToString());
    }

    void SaveReportToFile(string report)
    {
        string fileName = $"AutoTest_{(isHost ? "Host" : "Client")}_{System.DateTime.Now:HHmmss}.txt";
        string filePath = System.IO.Path.Combine(Application.dataPath, "..", "TestReports", fileName);

        // 確保目錄存在
        string directory = System.IO.Path.GetDirectoryName(filePath);
        if (!System.IO.Directory.Exists(directory))
        {
            System.IO.Directory.CreateDirectory(directory);
        }

        try
        {
            System.IO.File.WriteAllText(filePath, report);
            Debug.Log($"測試報告已保存到: {filePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"保存報告失敗: {e.Message}");
        }
    }

    void Log(string message)
    {
        string timestampedMessage = $"[{Time.time:F1}s] {message}";
        testLog.Add(timestampedMessage);
        Debug.Log(timestampedMessage);
    }

    void LogError(string message)
    {
        string timestampedMessage = $"[{Time.time:F1}s] ✗ {message}";
        testLog.Add(timestampedMessage);
        Debug.LogError(timestampedMessage);
    }

    bool IsCloneProject()
    {
        // ParrelSync Clone 的專案路徑會包含 "_Clone_"
        string projectPath = Application.dataPath;
        return projectPath.Contains("_Clone_");
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void OnRuntimeMethodLoad()
    {
        // 檢查是否啟用自動測試
        if (PlayerPrefs.GetInt("FullAutoTest_Enabled", 0) == 1)
        {
            var tester = new GameObject("FullAutoTester");
            tester.AddComponent<FullAutoTester>();
            Debug.Log("[FullAutoTester] 自動測試系統已啟動");
        }
    }
}
