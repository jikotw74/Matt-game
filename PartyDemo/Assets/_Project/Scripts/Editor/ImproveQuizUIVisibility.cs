using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 改善 QuizGame UI 可視性
/// </summary>
public class ImproveQuizUIVisibility
{
    [MenuItem("Game/Improve Quiz UI Visibility")]
    public static void ImproveVisibility()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🎨 改善 QuizGame UI 可視性");
        Debug.Log("════════════════════════════════════════════");

        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/QuizGame.unity");
        var quizUI = Object.FindObjectOfType<QuizUI>();

        if (quizUI == null)
        {
            Debug.LogError("✗ 找不到 QuizUI！");
            return;
        }

        Debug.Log("✓ 找到 QuizUI，開始改善可視性...\n");

        // 1. 改善題目文字
        if (quizUI.questionText != null)
        {
            ImproveTextVisibility(quizUI.questionText, 48, Color.white, true, "題目文字");
            AddBackgroundPanel(quizUI.questionText.gameObject, new Color(0, 0, 0, 0.7f), 20);
        }

        // 2. 改善題號
        if (quizUI.questionNumberText != null)
        {
            ImproveTextVisibility(quizUI.questionNumberText, 36, Color.white, true, "題號");
            AddBackgroundPanel(quizUI.questionNumberText.gameObject, new Color(0.2f, 0.4f, 0.8f, 0.8f), 10);
        }

        // 3. 改善計時器
        if (quizUI.timerText != null)
        {
            ImproveTextVisibility(quizUI.timerText, 64, Color.yellow, true, "計時器");
            AddBackgroundPanel(quizUI.timerText.gameObject, new Color(0, 0, 0, 0.8f), 15);
        }

        // 4. 改善狀態文字
        if (quizUI.statusText != null)
        {
            ImproveTextVisibility(quizUI.statusText, 42, Color.cyan, true, "狀態文字");
            AddBackgroundPanel(quizUI.statusText.gameObject, new Color(0, 0, 0, 0.7f), 10);
        }

        // 5. 改善搶答按鈕
        if (quizUI.buzzInButton != null)
        {
            ImproveButton(quizUI.buzzInButton, new Color(1f, 0.5f, 0f, 1f), "搶答按鈕");
            var buzzText = quizUI.buzzInButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buzzText != null)
            {
                ImproveTextVisibility(buzzText, 48, Color.white, true, "搶答按鈕文字");
            }
        }

        // 6. 改善選項按鈕
        if (quizUI.optionButtons != null)
        {
            for (int i = 0; i < quizUI.optionButtons.Length; i++)
            {
                if (quizUI.optionButtons[i] != null)
                {
                    ImproveButton(quizUI.optionButtons[i], new Color(0.3f, 0.3f, 0.3f, 1f), $"選項按鈕 {i}");
                }
            }

            if (quizUI.optionTexts != null)
            {
                for (int i = 0; i < quizUI.optionTexts.Length; i++)
                {
                    if (quizUI.optionTexts[i] != null)
                    {
                        ImproveTextVisibility(quizUI.optionTexts[i], 32, Color.white, true, $"選項文字 {i}");
                    }
                }
            }
        }

        // 7. 改善 buzzedPlayerText
        if (quizUI.buzzedPlayerText != null)
        {
            ImproveTextVisibility(quizUI.buzzedPlayerText, 38, Color.yellow, true, "搶答玩家名稱");
            AddBackgroundPanel(quizUI.buzzedPlayerText.gameObject, new Color(0, 0, 0, 0.7f), 10);
        }

        // 8. 設置 Canvas 背景色（淺色背景）
        var canvas = Object.FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            // 添加背景 Image
            var canvasImage = canvas.GetComponent<Image>();
            if (canvasImage == null)
            {
                canvasImage = canvas.gameObject.AddComponent<Image>();
            }
            canvasImage.color = new Color(0.85f, 0.9f, 0.95f, 1f); // 淺藍灰色
            Debug.Log("  ✓ Canvas 背景: 淺藍灰色");
        }

        EditorSceneManager.SaveScene(scene);

        Debug.Log("");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("✓✓✓ UI 可視性改善完成！");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("\n改善內容：");
        Debug.Log("- 增加字體大小");
        Debug.Log("- 添加文字描邊（黑色）");
        Debug.Log("- 添加半透明背景面板");
        Debug.Log("- 改善按鈕顏色和對比度");
        Debug.Log("- 設置淺色 Canvas 背景");
    }

    static void ImproveTextVisibility(TextMeshProUGUI text, int fontSize, Color color, bool addOutline, string name)
    {
        // 設置字體大小
        text.fontSize = fontSize;
        text.color = color;

        // 設置對齊
        text.alignment = TextAlignmentOptions.Center;

        // 啟用自動大小調整
        text.enableAutoSizing = true;
        text.fontSizeMin = fontSize / 2;
        text.fontSizeMax = fontSize;

        // 添加描邊
        if (addOutline)
        {
            text.outlineWidth = 0.3f;
            text.outlineColor = Color.black;
        }

        // 設置字體樣式
        text.fontStyle = FontStyles.Bold;

        Debug.Log($"  ✓ {name}: 字體 {fontSize}, 顏色 {color}, 描邊已添加");
    }

    static void ImproveButton(Button button, Color backgroundColor, string name)
    {
        var image = button.GetComponent<Image>();
        if (image != null)
        {
            image.color = backgroundColor;
        }

        // 設置按鈕過渡效果
        var colors = button.colors;
        colors.normalColor = backgroundColor;
        colors.highlightedColor = backgroundColor * 1.2f;
        colors.pressedColor = backgroundColor * 0.8f;
        colors.selectedColor = backgroundColor * 1.1f;
        colors.disabledColor = backgroundColor * 0.5f;
        button.colors = colors;

        Debug.Log($"  ✓ {name}: 背景色 {backgroundColor}");
    }

    static void AddBackgroundPanel(GameObject textObject, Color backgroundColor, float padding)
    {
        // 檢查是否已有 Background
        Transform bgTransform = textObject.transform.Find("Background");
        GameObject bgObject;

        if (bgTransform != null)
        {
            bgObject = bgTransform.gameObject;
        }
        else
        {
            // 創建背景物件
            bgObject = new GameObject("Background");
            bgObject.transform.SetParent(textObject.transform, false);
            bgObject.transform.SetAsFirstSibling(); // 放到最後面
        }

        // 設置 RectTransform
        var bgRect = bgObject.GetComponent<RectTransform>();
        if (bgRect == null)
        {
            bgRect = bgObject.AddComponent<RectTransform>();
        }

        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = new Vector2(padding * 2, padding * 2);
        bgRect.anchoredPosition = Vector2.zero;

        // 添加 Image
        var bgImage = bgObject.GetComponent<Image>();
        if (bgImage == null)
        {
            bgImage = bgObject.AddComponent<Image>();
        }

        bgImage.color = backgroundColor;
        bgImage.raycastTarget = false; // 不阻擋點擊
    }
}
