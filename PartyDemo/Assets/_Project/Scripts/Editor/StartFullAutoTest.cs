using UnityEditor;
using UnityEngine;

public class StartFullAutoTest
{
    [MenuItem("Game/Start Full Auto Test (讀取後執行)")]
    public static void StartTest()
    {
        // 啟用自動測試標誌
        PlayerPrefs.SetInt("FullAutoTest_Enabled", 1);
        PlayerPrefs.Save();

        Debug.Log("==============================================");
        Debug.Log("完全自動化測試準備就緒！");
        Debug.Log("==============================================");
        Debug.Log("");
        Debug.Log("📋 執行步驟：");
        Debug.Log("");
        Debug.Log("1. 在此視窗（原始 Editor）按 Play ► - 將作為 Host");
        Debug.Log("2. 打開 ParrelSync Clone Editor");
        Debug.Log("3. 在 Clone Editor 也按 Play ► - 將作為 Client");
        Debug.Log("");
        Debug.Log("🤖 自動化流程：");
        Debug.Log("  ✓ Host 自動點擊 'Host Game'");
        Debug.Log("  ✓ Client 自動連接到 127.0.0.1");
        Debug.Log("  ✓ Client 自動點擊 'Join Game'");
        Debug.Log("  ✓ 兩邊自動點擊 'Ready'");
        Debug.Log("  ✓ 自動倒數並切換到 QuizGame");
        Debug.Log("  ✓ 生成詳細測試報告");
        Debug.Log("");
        Debug.Log("📊 測試報告位置：");
        Debug.Log("  C:/git/Matt-game/PartyDemo/TestReports/");
        Debug.Log("");
        Debug.Log("⏱️ 預計測試時間：約 15-20 秒");
        Debug.Log("==============================================");

        // 詢問是否立即進入 Play Mode
        if (EditorUtility.DisplayDialog(
            "自動測試已準備",
            "自動測試已啟用！\n\n" +
            "步驟：\n" +
            "1. 按 'OK' 後，在此視窗按 Play（Host）\n" +
            "2. 打開 Clone Editor 並按 Play（Client）\n" +
            "3. 等待自動測試完成\n\n" +
            "測試報告將保存在 TestReports 資料夾",
            "OK", "取消"))
        {
            Debug.Log("✓ 請現在按 Play 按鈕開始測試！");
        }
    }

    [MenuItem("Game/Disable Auto Test (停用自動測試)")]
    public static void DisableTest()
    {
        PlayerPrefs.SetInt("FullAutoTest_Enabled", 0);
        PlayerPrefs.Save();
        Debug.Log("✓ 自動測試已停用");
    }
}
