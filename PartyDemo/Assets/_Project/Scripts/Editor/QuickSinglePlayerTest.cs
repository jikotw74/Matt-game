using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class QuickSinglePlayerTest
{
    [MenuItem("Game/Quick Test - Single Player Quiz")]
    public static void TestSinglePlayer()
    {
        // 停止 Play Mode（如果正在運行）
        if (EditorApplication.isPlaying)
        {
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += () => StartSinglePlayerTest();
            return;
        }

        StartSinglePlayerTest();
    }

    private static void StartSinglePlayerTest()
    {
        if (EditorApplication.isPlaying) return;

        // 打開 MainMenu 場景
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");

        // 停用自動測試（避免干擾）
        PlayerPrefs.SetInt("FullAutoTest_Enabled", 0);
        PlayerPrefs.Save();

        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🎮 單人測試模式啟動");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("");
        Debug.Log("測試流程：");
        Debug.Log("1. ✓ 打開 MainMenu 場景");
        Debug.Log("2. 🔶 按 Play 按鈕");
        Debug.Log("3. 🔶 點擊 'Host Game'");
        Debug.Log("4. 🔶 在 Lobby 點擊 'Ready'");
        Debug.Log("5. ✓ 自動倒數並進入 QuizGame");
        Debug.Log("6. 🎯 開始測試 Quiz 功能");
        Debug.Log("");
        Debug.Log("💡 提示：單人測試模式已啟用");
        Debug.Log("   （LobbyManager.allowSinglePlayerTest = true）");
        Debug.Log("════════════════════════════════════════════");

        // 詢問是否立即進入 Play Mode
        if (EditorUtility.DisplayDialog(
            "單人測試準備",
            "單人測試模式已準備好！\n\n" +
            "流程：\n" +
            "1. Host Game\n" +
            "2. 點擊 Ready\n" +
            "3. 等待倒數\n" +
            "4. 進入 Quiz 場景\n\n" +
            "現在要進入 Play Mode 嗎？",
            "是", "否"))
        {
            EditorApplication.isPlaying = true;
        }
    }
}
