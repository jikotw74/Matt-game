using UnityEditor;
using UnityEngine;
using System.IO;

/// <summary>
/// 創建英文版題目用於測試（TextMeshPro 預設字體支援英文）
/// </summary>
public class CreateEnglishQuestions
{
    [MenuItem("Game/Create English Test Questions")]
    public static void CreateQuestions()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("📝 創建英文測試題目");
        Debug.Log("════════════════════════════════════════════");

        // 確保資料夾存在
        if (!AssetDatabase.IsValidFolder("Assets/_Project/Data"))
        {
            AssetDatabase.CreateFolder("Assets/_Project", "Data");
        }
        string folder = "Assets/_Project/Data/Questions";
        if (!AssetDatabase.IsValidFolder(folder))
        {
            AssetDatabase.CreateFolder("Assets/_Project/Data", "Questions");
            Debug.Log("✓ 創建資料夾: " + folder);
        }

        // 清除舊的中文題目
        string[] oldQuestions = AssetDatabase.FindAssets("t:QuestionSO", new[] { folder });
        foreach (string guid in oldQuestions)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AssetDatabase.DeleteAsset(path);
            Debug.Log($"  ✗ 刪除舊題目: {Path.GetFileName(path)}");
        }

        // 創建新的英文題目
        CreateQuestion(folder, "Question1_English",
            "What is the capital of France?",
            new[] { "Paris", "London", "Berlin", "Madrid" },
            0);

        CreateQuestion(folder, "Question2_English",
            "Which planet is closest to the Sun?",
            new[] { "Venus", "Mercury", "Earth", "Mars" },
            1);

        CreateQuestion(folder, "Question3_English",
            "Who painted the Mona Lisa?",
            new[] { "Michelangelo", "Leonardo da Vinci", "Raphael", "Donatello" },
            1);

        CreateQuestion(folder, "Question4_English",
            "What is 7 x 8?",
            new[] { "54", "56", "63", "49" },
            1);

        CreateQuestion(folder, "Question5_English",
            "Which ocean is the largest?",
            new[] { "Atlantic", "Indian", "Pacific", "Arctic" },
            2);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("✓✓✓ 已創建 5 個英文測試題目");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("現在執行 Game → Verify QuizGame Scene Setup");
        Debug.Log("然後重新測試遊戲！");
    }

    static void CreateQuestion(string folder, string name, string question, string[] optionsArray, int correctIndex)
    {
        QuestionSO asset = ScriptableObject.CreateInstance<QuestionSO>();
        asset.questionText = question;
        asset.correctAnswerIndex = correctIndex;
        asset.options = new string[4];

        for (int i = 0; i < optionsArray.Length && i < 4; i++)
        {
            asset.options[i] = optionsArray[i];
        }

        string path = $"{folder}/{name}.asset";
        AssetDatabase.CreateAsset(asset, path);
        Debug.Log($"  ✓ 創建: {name}");
    }

    [MenuItem("Game/Restore Chinese Questions")]
    public static void RestoreChineseQuestions()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("📝 恢復中文題目");
        Debug.Log("════════════════════════════════════════════");

        string folder = "Assets/_Project/Data/Questions";

        // 刪除英文題目
        string[] oldQuestions = AssetDatabase.FindAssets("t:QuestionSO", new[] { folder });
        foreach (string guid in oldQuestions)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AssetDatabase.DeleteAsset(path);
        }

        // 創建原本的中文題目
        CreateQuestion(folder, "Question1",
            "下列哪個不是遊戲引擎？",
            new[] { "遊戲引擎", "作業系統", "遊戲開發工具", "3D 引擎" },
            1);

        CreateQuestion(folder, "Question2",
            "是什麼類型的軟體？",
            new[] { "遊戲引擎", "作業系統", "文字編輯器", "瀏覽器" },
            0);

        CreateQuestion(folder, "Question3",
            "Unity 是用什麼程式語言開發的？",
            new[] { "Java", "C#", "Python", "C++" },
            1);

        CreateQuestion(folder, "Question4",
            "下列哪個是 3D 建模軟體？",
            new[] { "Photoshop", "Blender", "Unity", "Visual Studio" },
            1);

        CreateQuestion(folder, "Question5",
            "VR 代表什麼？",
            new[] { "虛擬實境", "增強實境", "混合實境", "擴增實境" },
            0);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("✓ 已恢復中文題目（需要中文字體才能正常顯示）");
        Debug.Log("════════════════════════════════════════════");
    }
}
