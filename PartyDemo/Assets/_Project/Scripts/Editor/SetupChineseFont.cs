using UnityEditor;
using UnityEngine;
using TMPro;
using System.IO;

public class SetupChineseFont
{
    [MenuItem("Game/Setup Chinese Font")]
    public static void Setup()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🔧 設置中文字體");
        Debug.Log("════════════════════════════════════════════");

        // 嘗試使用系統字體
        string[] systemFontPaths = new string[]
        {
            "C:/Windows/Fonts/msyh.ttc",      // 微軟雅黑
            "C:/Windows/Fonts/simhei.ttf",    // 黑體
            "C:/Windows/Fonts/simsun.ttc",    // 宋體
            "C:/Windows/Fonts/Arial.ttf"      // Arial（部分中文支援）
        };

        string selectedFont = null;
        string fontName = null;

        foreach (var path in systemFontPaths)
        {
            if (File.Exists(path))
            {
                selectedFont = path;
                fontName = Path.GetFileNameWithoutExtension(path);
                Debug.Log($"✓ 找到系統字體: {fontName} ({path})");
                break;
            }
        }

        if (selectedFont == null)
        {
            Debug.LogError("✗ 找不到任何系統中文字體！");
            Debug.LogWarning("請手動執行以下步驟：");
            Debug.LogWarning("1. 下載支援中文的 .ttf 字體");
            Debug.LogWarning("2. 放到 Assets/_Project/Fonts/ 資料夾");
            Debug.LogWarning("3. Window → TextMeshPro → Font Asset Creator");
            Debug.LogWarning("4. 選擇字體，Character Set 選 \"Unicode Range (Hex)\"");
            Debug.LogWarning("5. 輸入範圍: 20-7E, 3000-303F, 4E00-9FFF");
            Debug.LogWarning("6. Generate Font Atlas");
            return;
        }

        // 複製字體到 Assets
        string targetFolder = "Assets/_Project/Fonts";
        if (!AssetDatabase.IsValidFolder(targetFolder))
        {
            AssetDatabase.CreateFolder("Assets/_Project", "Fonts");
        }

        string targetPath = $"{targetFolder}/{fontName}.ttf";

        try
        {
            File.Copy(selectedFont, targetPath.Replace("Assets/", Application.dataPath + "/"), true);
            AssetDatabase.Refresh();
            Debug.Log($"✓ 已複製字體到: {targetPath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"✗ 複製字體失敗: {e.Message}");
            return;
        }

        Debug.Log("");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("📋 接下來請手動執行：");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("1. Window → TextMeshPro → Font Asset Creator");
        Debug.Log($"2. Source Font File: {targetPath}");
        Debug.Log("3. Sampling Point Size: 32-48");
        Debug.Log("4. Character Set: Unicode Range (Hex)");
        Debug.Log("5. 輸入 Unicode 範圍:");
        Debug.Log("   20-7E (基本拉丁字母)");
        Debug.Log("   3000-303F (CJK 符號)");
        Debug.Log("   4E00-9FFF (常用漢字)");
        Debug.Log("6. 點擊 \"Generate Font Atlas\"");
        Debug.Log("7. 儲存到 Assets/_Project/Fonts/");
        Debug.Log("8. 執行 Game → Apply Chinese Font to UI");
        Debug.Log("════════════════════════════════════════════");

        // 開啟 Font Asset Creator 視窗
        EditorApplication.ExecuteMenuItem("Window/TextMeshPro/Font Asset Creator");
    }

    [MenuItem("Game/Apply Chinese Font to UI")]
    public static void ApplyFontToUI()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🎨 套用中文字體到 UI");
        Debug.Log("════════════════════════════════════════════");

        // 尋找所有 TMP Font Asset
        string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { "Assets/_Project/Fonts" });

        if (guids.Length == 0)
        {
            Debug.LogError("✗ 找不到任何 TMP_FontAsset！請先執行 Game → Setup Chinese Font");
            return;
        }

        string fontPath = AssetDatabase.GUIDToAssetPath(guids[0]);
        TMP_FontAsset chineseFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);

        if (chineseFont == null)
        {
            Debug.LogError($"✗ 無法載入字體: {fontPath}");
            return;
        }

        Debug.Log($"✓ 使用字體: {chineseFont.name}");

        // 更新所有 TMP 文字元件
        var tmpTexts = Object.FindObjectsByType<TMPro.TextMeshProUGUI>(FindObjectsSortMode.None);
        int count = 0;

        foreach (var text in tmpTexts)
        {
            text.font = chineseFont;
            EditorUtility.SetDirty(text);
            count++;
            Debug.Log($"  ✓ 更新: {text.gameObject.name}");
        }

        Debug.Log("");
        Debug.Log($"✓ 已更新 {count} 個 TextMeshPro 元件");
        Debug.Log("════════════════════════════════════════════");
    }
}
