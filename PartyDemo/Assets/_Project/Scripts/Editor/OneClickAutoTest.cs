using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;

public class OneClickAutoTest
{
    [MenuItem("Game/🚀 One-Click Auto Test")]
    public static void RunOneClickTest()
    {
        // 停止當前 Play Mode（如果正在運行）
        if (EditorApplication.isPlaying)
        {
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += () => StartTestWhenStopped();
            return;
        }

        StartTest();
    }

    private static void StartTestWhenStopped()
    {
        if (!EditorApplication.isPlaying)
        {
            StartTest();
        }
        else
        {
            EditorApplication.delayCall += () => StartTestWhenStopped();
        }
    }

    private static void StartTest()
    {
        // 確保在 MainMenu 場景
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");

        // 啟用自動測試
        PlayerPrefs.SetInt("FullAutoTest_Enabled", 1);
        PlayerPrefs.Save();

        Debug.Log("════════════════════════════════════════════════════════════");
        Debug.Log("🚀 一鍵自動測試已啟動！");
        Debug.Log("════════════════════════════════════════════════════════════");
        Debug.Log("");
        Debug.Log("📋 接下來會發生：");
        Debug.Log("  1. ✓ 此視窗進入 Play Mode（Host）");
        Debug.Log("  2. 🔶 請你打開 Clone Editor 並按 Play（Client）");
        Debug.Log("  3. ✓ 兩邊自動執行測試");
        Debug.Log("");
        Debug.Log("⏱️  預計時間：15-20 秒");
        Debug.Log("📊 報告位置：TestReports/");
        Debug.Log("════════════════════════════════════════════════════════════");

        // 註冊 Play Mode 狀態監聽
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;

        // 進入 Play Mode
        EditorApplication.delayCall += () =>
        {
            EditorApplication.isPlaying = true;
        };
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            Debug.Log("✓ Host Play Mode 已啟動");
            Debug.Log("🔶 現在請打開 Clone Editor 並按 Play！");
        }
        else if (state == PlayModeStateChange.ExitingPlayMode)
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            Debug.Log("✓ 測試完成，查看 TestReports 資料夾獲取詳細報告");
        }
    }
}
