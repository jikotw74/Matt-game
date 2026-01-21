using UnityEditor;
using UnityEngine;

public class SimpleAutoTestMenu
{
    [MenuItem("Game/Enable Auto Test")]
    public static void EnableAutoTest()
    {
        PlayerPrefs.SetInt("FullAutoTest_Enabled", 1);
        PlayerPrefs.Save();

        Debug.Log("════════════════════════════════════");
        Debug.Log("✓ 自動測試已啟用！");
        Debug.Log("════════════════════════════════════");
        Debug.Log("現在請：");
        Debug.Log("1. 在此視窗按 Play ▶️（Host）");
        Debug.Log("2. 打開 Clone Editor 並按 Play ▶️（Client）");
        Debug.Log("3. 等待 15-20 秒");
        Debug.Log("════════════════════════════════════");
    }

    [MenuItem("Game/Disable Auto Test")]
    public static void DisableAutoTest()
    {
        PlayerPrefs.SetInt("FullAutoTest_Enabled", 0);
        PlayerPrefs.Save();
        Debug.Log("✓ 自動測試已停用");
    }
}
