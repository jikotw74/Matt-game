using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor.SceneManagement;

/// <summary>
/// 快速修復：將 QuizUI 的 TextMeshPro 轉換為標準 Text 以支援中文顯示
/// </summary>
public class QuickFixChineseText
{
    [MenuItem("Game/Quick Fix - Enable Chinese Display")]
    public static void FixChineseDisplay()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🔧 快速修復中文顯示");
        Debug.Log("════════════════════════════════════════════");

        // 開啟 QuizGame 場景
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/QuizGame.unity");

        var quizUI = Object.FindObjectOfType<QuizUI>();
        if (quizUI == null)
        {
            Debug.LogError("✗ 找不到 QuizUI！");
            return;
        }

        Debug.Log("✓ 找到 QuizUI");
        Debug.Log("");
        Debug.Log("修改 UI 元件以支援中文：");

        // 轉換 questionText
        if (quizUI.questionText != null)
        {
            ConvertToStandardText(quizUI.questionText.gameObject, "questionText", 32);
        }

        // 轉換 questionNumberText
        if (quizUI.questionNumberText != null)
        {
            ConvertToStandardText(quizUI.questionNumberText.gameObject, "questionNumberText", 24);
        }

        // 轉換 timerText
        if (quizUI.timerText != null)
        {
            ConvertToStandardText(quizUI.timerText.gameObject, "timerText", 36);
        }

        // 轉換 statusText
        if (quizUI.statusText != null)
        {
            ConvertToStandardText(quizUI.statusText.gameObject, "statusText", 28);
        }

        // 轉換 option buttons 的文字
        if (quizUI.optionTexts != null)
        {
            for (int i = 0; i < quizUI.optionTexts.Length; i++)
            {
                if (quizUI.optionTexts[i] != null)
                {
                    ConvertToStandardText(quizUI.optionTexts[i].gameObject, $"optionText{i}", 24);
                }
            }
        }

        // 儲存場景
        EditorSceneManager.SaveScene(scene);

        Debug.Log("");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("✓✓✓ 中文顯示修復完成！");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("現在可以正常顯示中文了。請重新測試遊戲。");
    }

    static void ConvertToStandardText(GameObject go, string name, int fontSize)
    {
        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (tmp == null)
        {
            Debug.LogWarning($"⚠️ {name} 沒有 TextMeshProUGUI 元件");
            return;
        }

        // 保存原始資料
        string originalText = tmp.text;
        Color originalColor = tmp.color;
        TextAlignmentOptions tmpAlignment = tmp.alignment;
        var rectTransform = go.GetComponent<RectTransform>();

        // 移除 TMP 元件
        Object.DestroyImmediate(tmp);

        // 添加標準 Text 元件
        var text = go.AddComponent<Text>();
        text.text = originalText;
        text.color = originalColor;
        text.fontSize = fontSize;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        // 轉換對齊方式
        text.alignment = ConvertAlignment(tmpAlignment);

        // 啟用 Best Fit 以適應不同文字長度
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 10;
        text.resizeTextMaxSize = fontSize;

        Debug.Log($"  ✓ {name}: TMP → Text (字體大小: {fontSize})");
    }

    static TextAnchor ConvertAlignment(TextAlignmentOptions tmpAlign)
    {
        switch (tmpAlign)
        {
            case TextAlignmentOptions.TopLeft: return TextAnchor.UpperLeft;
            case TextAlignmentOptions.Top: return TextAnchor.UpperCenter;
            case TextAlignmentOptions.TopRight: return TextAnchor.UpperRight;
            case TextAlignmentOptions.Left: return TextAnchor.MiddleLeft;
            case TextAlignmentOptions.Center: return TextAnchor.MiddleCenter;
            case TextAlignmentOptions.Right: return TextAnchor.MiddleRight;
            case TextAlignmentOptions.BottomLeft: return TextAnchor.LowerLeft;
            case TextAlignmentOptions.Bottom: return TextAnchor.LowerCenter;
            case TextAlignmentOptions.BottomRight: return TextAnchor.LowerRight;
            default: return TextAnchor.MiddleCenter;
        }
    }
}
