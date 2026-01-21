using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;

public class VerifyQuizGameScene
{
    [MenuItem("Game/Verify QuizGame Scene Setup")]
    public static void Verify()
    {
        // 打開 QuizGame 場景
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/QuizGame.unity");

        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🔍 檢查 QuizGame 場景設置");
        Debug.Log("════════════════════════════════════════════");

        bool hasErrors = false;

        // 檢查 QuizManager
        var quizManager = Object.FindObjectOfType<QuizManager>();
        if (quizManager == null)
        {
            Debug.LogError("✗ 找不到 QuizManager!");
            hasErrors = true;
        }
        else
        {
            Debug.Log("✓ QuizManager 存在");

            // 檢查 Question Pool
            if (quizManager.questionPool == null || quizManager.questionPool.Count == 0)
            {
                Debug.LogWarning("⚠️ QuizManager.questionPool 是空的！");
                Debug.Log("  → 正在查找 QuestionSO 資源...");

                // 自動尋找並添加 Question assets
                string[] guids = AssetDatabase.FindAssets("t:QuestionSO");
                if (guids.Length > 0)
                {
                    quizManager.questionPool = new System.Collections.Generic.List<QuestionSO>();
                    foreach (string guid in guids)
                    {
                        string path = AssetDatabase.GUIDToAssetPath(guid);
                        QuestionSO question = AssetDatabase.LoadAssetAtPath<QuestionSO>(path);
                        quizManager.questionPool.Add(question);
                    }

                    EditorUtility.SetDirty(quizManager);
                    Debug.Log($"  ✓ 已自動添加 {guids.Length} 個題目到 questionPool");
                }
                else
                {
                    Debug.LogWarning("  ✗ 沒有找到任何 QuestionSO 資源！");
                }
            }
            else
            {
                Debug.Log($"✓ QuizManager.questionPool 有 {quizManager.questionPool.Count} 個題目");
            }
        }

        // 檢查 QuizUI
        var quizUI = Object.FindObjectOfType<QuizUI>();
        if (quizUI == null)
        {
            Debug.LogError("✗ 找不到 QuizUI!");
            hasErrors = true;
        }
        else
        {
            Debug.Log("✓ QuizUI 存在");

            // 檢查 UI 引用
            CheckUIReference(quizUI, "questionText", quizUI.questionText);
            CheckUIReference(quizUI, "timerText", quizUI.timerText);
            CheckUIReference(quizUI, "questionNumberText", quizUI.questionNumberText);
            CheckUIReference(quizUI, "statusText", quizUI.statusText);
            CheckUIReference(quizUI, "buzzInButton", quizUI.buzzInButton);

            if (quizUI.optionButtons == null || quizUI.optionButtons.Length != 4)
            {
                Debug.LogWarning("⚠️ QuizUI.optionButtons 數量不正確（應該是 4 個）");
            }
            else
            {
                int nullCount = quizUI.optionButtons.Count(b => b == null);
                if (nullCount > 0)
                {
                    Debug.LogWarning($"⚠️ QuizUI.optionButtons 有 {nullCount} 個按鈕為空");
                }
                else
                {
                    Debug.Log("✓ QuizUI.optionButtons 有 4 個按鈕");
                }
            }
        }

        // 檢查 Camera
        var camera = Object.FindObjectOfType<Camera>();
        if (camera == null)
        {
            Debug.LogWarning("⚠️ 場景中沒有 Camera！");
            hasErrors = true;
        }
        else
        {
            Debug.Log("✓ Camera 存在");
        }

        // 檢查 Canvas
        var canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("⚠️ 場景中沒有 Canvas！");
            hasErrors = true;
        }
        else
        {
            Debug.Log("✓ Canvas 存在");
            Debug.Log($"  - RenderMode: {canvas.renderMode}");

            var canvasScaler = canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
            if (canvasScaler != null)
            {
                Debug.Log($"  - ScaleMode: {canvasScaler.uiScaleMode}");
                Debug.Log($"  - ReferenceResolution: {canvasScaler.referenceResolution}");
            }
        }

        // 保存場景
        if (!hasErrors)
        {
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("");
            Debug.Log("════════════════════════════════════════════");
            Debug.Log("✓✓✓ QuizGame 場景檢查完成！");
            Debug.Log("════════════════════════════════════════════");
        }
        else
        {
            Debug.Log("");
            Debug.Log("════════════════════════════════════════════");
            Debug.LogWarning("⚠️ 發現一些問題，請手動檢查");
            Debug.Log("════════════════════════════════════════════");
        }
    }

    private static void CheckUIReference(Object obj, string fieldName, Object reference)
    {
        if (reference == null)
        {
            Debug.LogWarning($"⚠️ QuizUI.{fieldName} 為空");
        }
        else
        {
            Debug.Log($"✓ QuizUI.{fieldName} 已設置");
        }
    }
}
