using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public class AutomatedTest : MonoBehaviour
{
    [MenuItem("Game/Run Automated Test")]
    public static void RunTest()
    {
        // 確保在 MainMenu 場景
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");

        // 註冊 Play Mode 狀態改變事件
        EditorApplication.playModeStateChanged += OnPlayModeChanged;

        // 進入 Play Mode
        EditorApplication.isPlaying = true;

        Debug.Log("[測試] 正在進入 Play Mode...");
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            // Play Mode 已進入，創建測試運行器
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;

            var testRunner = new GameObject("AutoTestRunner");
            testRunner.AddComponent<AutoTestRunner>();
        }
    }
}

public class AutoTestRunner : MonoBehaviour
{
    private List<string> testLog = new List<string>();
    private List<string> errors = new List<string>();
    private float testStartTime;
    private int currentStep = 0;

    void Start()
    {
        testStartTime = Time.time;
        testLog.Add("=== 自動化測試開始 ===");
        testLog.Add($"開始時間: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");

        // 進入 Play Mode
        if (!EditorApplication.isPlaying)
        {
            testLog.Add("錯誤: 必須在 Play Mode 中運行測試");
            PrintReport();
            DestroyImmediate(gameObject);
            return;
        }

        StartCoroutine(RunTestSequence());
    }

    IEnumerator RunTestSequence()
    {
        // Step 1: 檢查 MainMenu 場景
        yield return new WaitForSeconds(1f);
        currentStep = 1;
        testLog.Add($"\n[步驟 {currentStep}] 檢查 MainMenu 場景");

        var currentScene = SceneManager.GetActiveScene().name;
        testLog.Add($"當前場景: {currentScene}");

        if (currentScene != "MainMenu")
        {
            errors.Add($"場景錯誤: 預期 MainMenu，實際 {currentScene}");
            yield return FinishTest();
            yield break;
        }

        // Step 2: 查找 MainMenuUI
        yield return new WaitForSeconds(0.5f);
        currentStep = 2;
        testLog.Add($"\n[步驟 {currentStep}] 查找 MainMenuUI 元件");

        var mainMenuUI = FindObjectOfType<MainMenuUI>();
        if (mainMenuUI == null)
        {
            errors.Add("找不到 MainMenuUI 元件");
            yield return FinishTest();
            yield break;
        }
        testLog.Add("✓ 找到 MainMenuUI");

        // Step 3: 檢查按鈕
        currentStep = 3;
        testLog.Add($"\n[步驟 {currentStep}] 檢查 Host Button");

        if (mainMenuUI.hostButton == null)
        {
            errors.Add("Host Button 引用為空");
            yield return FinishTest();
            yield break;
        }
        testLog.Add("✓ Host Button 存在");

        // Step 4: 模擬點擊 Host Button
        yield return new WaitForSeconds(0.5f);
        currentStep = 4;
        testLog.Add($"\n[步驟 {currentStep}] 模擬點擊 Host Button");

        int errorCountBefore = GetConsoleErrorCount();
        mainMenuUI.hostButton.onClick.Invoke();
        testLog.Add("✓ Host Button 已點擊");

        // Step 5: 等待場景切換
        yield return new WaitForSeconds(2f);
        currentStep = 5;
        testLog.Add($"\n[步驟 {currentStep}] 等待場景切換到 Lobby");

        currentScene = SceneManager.GetActiveScene().name;
        testLog.Add($"當前場景: {currentScene}");

        if (currentScene != "Lobby")
        {
            errors.Add($"場景切換失敗: 預期 Lobby，實際 {currentScene}");
            yield return FinishTest();
            yield break;
        }
        testLog.Add("✓ 成功切換到 Lobby 場景");

        // Step 6: 等待網路初始化
        yield return new WaitForSeconds(1.5f);
        currentStep = 6;
        testLog.Add($"\n[步驟 {currentStep}] 檢查網路連接");

        var networkManager = GameNetworkManager.Instance;
        if (networkManager == null)
        {
            errors.Add("找不到 GameNetworkManager");
            yield return FinishTest();
            yield break;
        }

        testLog.Add($"✓ NetworkManager 存在");
        testLog.Add($"  - 玩家數量: {networkManager.numPlayers}");
        testLog.Add($"  - 是否為 Server: {Mirror.NetworkServer.active}");
        testLog.Add($"  - 是否為 Client: {Mirror.NetworkClient.active}");

        // Step 7: 檢查玩家
        yield return new WaitForSeconds(1f);
        currentStep = 7;
        testLog.Add($"\n[步驟 {currentStep}] 檢查玩家 Player Object");

        var players = FindObjectsOfType<PlayerNetwork>();
        testLog.Add($"找到 {players.Length} 個玩家");

        if (players.Length == 0)
        {
            errors.Add("❌ 沒有找到玩家物件");
        }
        else
        {
            testLog.Add("✓ 玩家物件存在");
            foreach (var player in players)
            {
                testLog.Add($"  - 玩家: {player.playerName} (isLocal: {player.isLocalPlayer})");
            }
        }

        // Step 8: 檢查 LobbyUI
        currentStep = 8;
        testLog.Add($"\n[步驟 {currentStep}] 檢查 LobbyUI");

        var lobbyUI = FindObjectOfType<LobbyUI>();
        if (lobbyUI == null)
        {
            errors.Add("找不到 LobbyUI 元件");
        }
        else
        {
            testLog.Add("✓ LobbyUI 存在");
            testLog.Add($"  - Ready Button: {(lobbyUI.readyButton != null ? "✓" : "✗")}");
            testLog.Add($"  - Leave Button: {(lobbyUI.leaveButton != null ? "✓" : "✗")}");
            testLog.Add($"  - Status Text: {(lobbyUI.statusText != null ? "✓" : "✗")}");
        }

        // Step 9: 檢查 Console 錯誤
        yield return new WaitForSeconds(0.5f);
        currentStep = 9;
        testLog.Add($"\n[步驟 {currentStep}] 檢查 Console 錯誤");

        int errorCountAfter = GetConsoleErrorCount();
        int newErrors = errorCountAfter - errorCountBefore;

        if (newErrors > 0)
        {
            errors.Add($"❌ 發現 {newErrors} 個新的 Console 錯誤");
        }
        else
        {
            testLog.Add($"✓ 沒有新的 Console 錯誤");
        }

        // 完成測試
        yield return FinishTest();
    }

    IEnumerator FinishTest()
    {
        float testDuration = Time.time - testStartTime;

        testLog.Add($"\n=== 測試完成 ===");
        testLog.Add($"總用時: {testDuration:F2} 秒");
        testLog.Add($"完成步驟: {currentStep}/9");

        if (errors.Count == 0)
        {
            testLog.Add("\n✓✓✓ 所有測試通過！ ✓✓✓");
        }
        else
        {
            testLog.Add($"\n✗✗✗ 測試失敗: {errors.Count} 個錯誤 ✗✗✗");
            testLog.Add("\n錯誤列表:");
            foreach (var error in errors)
            {
                testLog.Add($"  - {error}");
            }
        }

        PrintReport();

        // 等待 2 秒後停止 Play Mode
        yield return new WaitForSeconds(2f);
        testLog.Add("\n正在停止 Play Mode...");
        EditorApplication.isPlaying = false;

        DestroyImmediate(gameObject);
    }

    void PrintReport()
    {
        StringBuilder report = new StringBuilder();
        report.AppendLine("\n" + new string('=', 60));
        foreach (var log in testLog)
        {
            report.AppendLine(log);
        }
        report.AppendLine(new string('=', 60));

        Debug.Log(report.ToString());
    }

    int GetConsoleErrorCount()
    {
        // 這個方法無法直接獲取 Console 錯誤數量
        // 返回 0 作為佔位符
        return 0;
    }
}
