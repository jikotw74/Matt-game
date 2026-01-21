using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Text;
using System.Collections;

public class SimpleAutoTest
{
    private static StringBuilder testReport = new StringBuilder();
    private static int testStep = 0;
    private static int errorCount = 0;

    [MenuItem("Game/Simple Auto Test")]
    public static void RunSimpleTest()
    {
        testReport.Clear();
        testStep = 0;
        errorCount = 0;

        testReport.AppendLine("\n" + new string('=', 60));
        testReport.AppendLine("=== Quiz Party Game 自動化測試 ===");
        testReport.AppendLine($"測試時間: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        testReport.AppendLine(new string('=', 60));

        // 確保在 Edit Mode
        if (EditorApplication.isPlaying)
        {
            Log("正在停止 Play Mode...");
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += () => StartTestAfterStop();
            return;
        }

        StartTest();
    }

    private static void StartTestAfterStop()
    {
        if (!EditorApplication.isPlaying)
        {
            StartTest();
        }
        else
        {
            EditorApplication.delayCall += () => StartTestAfterStop();
        }
    }

    private static void StartTest()
    {
        // Step 1: 打開 MainMenu 場景
        Step("打開 MainMenu 場景");
        try
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
            Pass("MainMenu 場景已打開");
        }
        catch (System.Exception e)
        {
            Fail($"無法打開 MainMenu 場景: {e.Message}");
            PrintReport();
            return;
        }

        // Step 2: 檢查場景中的元件
        Step("檢查 MainMenu 場景元件");
        var networkManager = Object.FindObjectOfType<GameNetworkManager>();
        var mainMenuUI = Object.FindObjectOfType<MainMenuUI>();
        var canvas = GameObject.Find("Canvas");

        if (networkManager == null)
            Fail("找不到 GameNetworkManager");
        else
            Pass("✓ GameNetworkManager 存在");

        if (mainMenuUI == null)
            Fail("找不到 MainMenuUI");
        else
            Pass("✓ MainMenuUI 存在");

        if (canvas == null)
            Fail("找不到 Canvas");
        else
            Pass("✓ Canvas 存在");

        if (mainMenuUI != null)
        {
            if (mainMenuUI.hostButton == null)
                Fail("Host Button 引用為空");
            else
                Pass("✓ Host Button 已設置");

            if (mainMenuUI.joinButton == null)
                Fail("Join Button 引用為空");
            else
                Pass("✓ Join Button 已設置");

            if (mainMenuUI.playerNameInput == null)
                Fail("Player Name Input 引用為空");
            else
                Pass("✓ Player Name Input 已設置");
        }

        // Step 3: 進入 Play Mode 並執行測試
        Step("進入 Play Mode");
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        EditorApplication.isPlaying = true;
        Log("正在進入 Play Mode...");
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            Log("已進入 Play Mode");

            // 使用延遲調用來執行 Play Mode 測試
            EditorApplication.delayCall += () => RunPlayModeTest();
        }
        else if (state == PlayModeStateChange.ExitingPlayMode)
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.delayCall += () => PrintReport();
        }
    }

    private static void RunPlayModeTest()
    {
        // Step 4: 在 Play Mode 中檢查
        Step("Play Mode 檢查");

        var networkManager = Object.FindObjectOfType<GameNetworkManager>();
        if (networkManager != null)
        {
            Pass($"✓ NetworkManager 實例存在");
            Log($"  - maxConnections: {networkManager.maxConnections}");
        }
        else
        {
            Fail("NetworkManager 實例不存在");
        }

        // Step 5: 模擬 Host Game
        Step("模擬 Host Game");
        var mainMenuUI = Object.FindObjectOfType<MainMenuUI>();
        if (mainMenuUI != null && mainMenuUI.hostButton != null)
        {
            Pass("準備模擬點擊 Host Button");
            mainMenuUI.hostButton.onClick.Invoke();
            Log("已觸發 Host Button 點擊事件");

            // 延遲檢查場景切換
            EditorApplication.delayCall += () => CheckLobbySceneAfterDelay(0);
        }
        else
        {
            Fail("無法找到 Host Button");
            EditorApplication.isPlaying = false;
        }
    }

    private static void CheckLobbySceneAfterDelay(int attemptCount)
    {
        if (attemptCount > 30) // 最多等待 3 秒
        {
            Fail("等待場景切換超時 (3秒)");
            EditorApplication.isPlaying = false;
            return;
        }

        var currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        if (currentScene == "Lobby")
        {
            // 場景已切換到 Lobby
            Step("檢查 Lobby 場景");
            Pass($"✓ 成功切換到 Lobby 場景");

            // 延遲檢查玩家
            EditorApplication.delayCall += () => CheckLobbyPlayers(0);
        }
        else
        {
            // 繼續等待
            EditorApplication.delayCall += () => CheckLobbySceneAfterDelay(attemptCount + 1);
        }
    }

    private static void CheckLobbyPlayers(int attemptCount)
    {
        if (attemptCount > 20) // 最多等待 2 秒
        {
            Fail("等待玩家生成超時 (2秒)");
            FinalizeTest();
            return;
        }

        var players = Object.FindObjectsOfType<PlayerNetwork>();
        var lobbyUI = Object.FindObjectOfType<LobbyUI>();
        var lobbyManager = Object.FindObjectOfType<LobbyManager>();

        if (players.Length > 0)
        {
            Pass($"✓ 找到 {players.Length} 個玩家");
            foreach (var player in players)
            {
                Log($"  - {player.playerName} (isLocal: {player.isLocalPlayer})");
            }

            if (lobbyUI != null)
                Pass("✓ LobbyUI 存在");
            else
                Fail("找不到 LobbyUI");

            if (lobbyManager != null)
                Pass("✓ LobbyManager 存在");
            else
                Fail("找不到 LobbyManager");

            FinalizeTest();
        }
        else
        {
            // 繼續等待
            EditorApplication.delayCall += () => CheckLobbyPlayers(attemptCount + 1);
        }
    }

    private static void FinalizeTest()
    {
        Step("測試總結");
        if (errorCount == 0)
        {
            testReport.AppendLine("\n✓✓✓ 所有測試通過！ ✓✓✓");
        }
        else
        {
            testReport.AppendLine($"\n✗✗✗ 測試失敗: {errorCount} 個錯誤 ✗✗✗");
        }

        testReport.AppendLine("\n正在停止 Play Mode...");

        // 延遲停止以確保報告被打印
        EditorApplication.delayCall += () => {
            EditorApplication.isPlaying = false;
        };
    }

    private static void PrintReport()
    {
        testReport.AppendLine(new string('=', 60));
        Debug.Log(testReport.ToString());
    }

    private static void Step(string description)
    {
        testStep++;
        testReport.AppendLine($"\n[步驟 {testStep}] {description}");
    }

    private static void Pass(string message)
    {
        testReport.AppendLine($"  ✓ {message}");
    }

    private static void Fail(string message)
    {
        errorCount++;
        testReport.AppendLine($"  ✗ {message}");
    }

    private static void Log(string message)
    {
        testReport.AppendLine($"  {message}");
    }
}
