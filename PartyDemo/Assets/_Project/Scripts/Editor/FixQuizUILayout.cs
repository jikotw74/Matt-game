using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 修復 QuizGame 場景的 UI 佈局問題
/// </summary>
public class FixQuizUILayout
{
    [MenuItem("Game/Fix Quiz UI Layout")]
    public static void FixLayout()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🔧 修復 QuizGame UI 佈局");
        Debug.Log("════════════════════════════════════════════");

        // 開啟 QuizGame 場景
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/QuizGame.unity");

        // 檢查 Canvas
        var canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("✗ 找不到 Canvas！");
            return;
        }

        Debug.Log("✓ 找到 Canvas");

        // 設置 Canvas 為 Screen Space - Overlay
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        Debug.Log($"  - RenderMode: {canvas.renderMode}");

        // 設置 CanvasScaler
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            Debug.Log("  + 添加 CanvasScaler");
        }

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        Debug.Log("  ✓ CanvasScaler 設置:");
        Debug.Log($"    - ScaleMode: ScaleWithScreenSize");
        Debug.Log($"    - ReferenceResolution: 1920x1080");
        Debug.Log($"    - MatchWidthOrHeight: 0.5");

        // 添加 GraphicRaycaster（如果沒有）
        var raycaster = canvas.GetComponent<GraphicRaycaster>();
        if (raycaster == null)
        {
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            Debug.Log("  + 添加 GraphicRaycaster");
        }

        // 檢查 Canvas 的 RectTransform
        var canvasRect = canvas.GetComponent<RectTransform>();
        canvasRect.anchorMin = Vector2.zero;
        canvasRect.anchorMax = Vector2.one;
        canvasRect.sizeDelta = Vector2.zero;
        canvasRect.anchoredPosition = Vector2.zero;

        Debug.Log("");
        Debug.Log("檢查 UI 元件佈局...");

        // 檢查並報告主要 UI 元件
        CheckUIElement("QuestionText");
        CheckUIElement("QuestionNumberText");
        CheckUIElement("TimerText");
        CheckUIElement("StatusText");
        CheckUIElement("BuzzInButton");
        CheckUIElement("OptionButton0");
        CheckUIElement("OptionButton1");
        CheckUIElement("OptionButton2");
        CheckUIElement("OptionButton3");

        // 儲存場景
        EditorSceneManager.SaveScene(scene);

        Debug.Log("");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("✓✓✓ UI 佈局修復完成！");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("請重新測試遊戲");
    }

    static void CheckUIElement(string objectName)
    {
        var obj = GameObject.Find(objectName);
        if (obj == null)
        {
            Debug.LogWarning($"  ⚠️ 找不到: {objectName}");
            return;
        }

        var rect = obj.GetComponent<RectTransform>();
        if (rect == null)
        {
            Debug.LogWarning($"  ⚠️ {objectName} 沒有 RectTransform");
            return;
        }

        Debug.Log($"  ✓ {objectName}");
        Debug.Log($"    Position: {rect.anchoredPosition}");
        Debug.Log($"    Size: {rect.sizeDelta}");
        Debug.Log($"    Anchors: Min{rect.anchorMin}, Max{rect.anchorMax}");
    }

    [MenuItem("Game/Create Proper Quiz UI Layout")]
    public static void CreateProperLayout()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🎨 創建正確的 Quiz UI 佈局");
        Debug.Log("════════════════════════════════════════════");

        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/QuizGame.unity");

        // 這個工具會讀取現有的 QuizUI 引用，並設置適當的佈局
        var quizUI = Object.FindObjectOfType<QuizUI>();
        if (quizUI == null)
        {
            Debug.LogError("✗ 找不到 QuizUI！");
            return;
        }

        Debug.Log("✓ 找到 QuizUI，設置佈局...");

        // 設置題目文字（上方中央）
        if (quizUI.questionText != null)
        {
            SetupRectTransform(quizUI.questionText.rectTransform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0, -100), new Vector2(1600, 200));
            Debug.Log("  ✓ questionText: 上方中央");
        }

        // 設置題號（左上角）
        if (quizUI.questionNumberText != null)
        {
            SetupRectTransform(quizUI.questionNumberText.rectTransform,
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(150, -50), new Vector2(300, 80));
            Debug.Log("  ✓ questionNumberText: 左上角");
        }

        // 設置計時器（右上角）
        if (quizUI.timerText != null)
        {
            SetupRectTransform(quizUI.timerText.rectTransform,
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-150, -50), new Vector2(200, 100));
            Debug.Log("  ✓ timerText: 右上角");
        }

        // 設置狀態文字（上方中央，題目下方）
        if (quizUI.statusText != null)
        {
            SetupRectTransform(quizUI.statusText.rectTransform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0, -320), new Vector2(800, 100));
            Debug.Log("  ✓ statusText: 題目下方");
        }

        // 設置搶答按鈕（中央偏上）
        if (quizUI.buzzInButton != null)
        {
            SetupRectTransform(quizUI.buzzInButton.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0.6f), new Vector2(0.5f, 0.6f),
                new Vector2(0, 0), new Vector2(400, 150));
            Debug.Log("  ✓ buzzInButton: 中央偏上");
        }

        // 設置選項按鈕（2x2 網格，中央偏下）
        if (quizUI.optionButtons != null && quizUI.optionButtons.Length == 4)
        {
            float buttonWidth = 700;
            float buttonHeight = 120;
            float horizontalSpacing = 50;
            float verticalSpacing = 30;

            Vector2[] positions = new Vector2[]
            {
                new Vector2(-buttonWidth/2 - horizontalSpacing/2, buttonHeight/2 + verticalSpacing/2),  // 左上
                new Vector2(buttonWidth/2 + horizontalSpacing/2, buttonHeight/2 + verticalSpacing/2),   // 右上
                new Vector2(-buttonWidth/2 - horizontalSpacing/2, -buttonHeight/2 - verticalSpacing/2), // 左下
                new Vector2(buttonWidth/2 + horizontalSpacing/2, -buttonHeight/2 - verticalSpacing/2)   // 右下
            };

            for (int i = 0; i < 4; i++)
            {
                if (quizUI.optionButtons[i] != null)
                {
                    SetupRectTransform(quizUI.optionButtons[i].GetComponent<RectTransform>(),
                        new Vector2(0.5f, 0.4f), new Vector2(0.5f, 0.4f),
                        positions[i], new Vector2(buttonWidth, buttonHeight));
                }
            }
            Debug.Log("  ✓ optionButtons: 2x2 網格佈局");
        }

        EditorSceneManager.SaveScene(scene);

        Debug.Log("");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("✓✓✓ UI 佈局創建完成！");
        Debug.Log("════════════════════════════════════════════");
    }

    static void SetupRectTransform(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;
    }
}
