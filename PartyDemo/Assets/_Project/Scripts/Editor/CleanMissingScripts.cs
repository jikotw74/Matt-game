using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// 清理場景中缺失的腳本引用
/// </summary>
public class CleanMissingScripts
{
    [MenuItem("Game/Clean Missing Scripts in All Scenes")]
    public static void CleanAllScenes()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🧹 清理所有場景中的缺失腳本");
        Debug.Log("════════════════════════════════════════════");

        string[] scenePaths = new[]
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Lobby.unity",
            "Assets/_Project/Scenes/QuizGame.unity"
        };

        int totalRemoved = 0;

        foreach (string scenePath in scenePaths)
        {
            var scene = EditorSceneManager.OpenScene(scenePath);
            Debug.Log($"\n檢查場景: {scene.name}");

            var rootObjects = scene.GetRootGameObjects();
            int removedInScene = 0;

            foreach (var rootObj in rootObjects)
            {
                removedInScene += CleanMissingScriptsInHierarchy(rootObj);
            }

            if (removedInScene > 0)
            {
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"  ✓ 已移除 {removedInScene} 個缺失的腳本引用");
            }
            else
            {
                Debug.Log($"  ✓ 沒有缺失的腳本");
            }

            totalRemoved += removedInScene;
        }

        Debug.Log("");
        Debug.Log("════════════════════════════════════════════");
        if (totalRemoved > 0)
        {
            Debug.Log($"✓✓✓ 總共移除了 {totalRemoved} 個缺失的腳本引用");
        }
        else
        {
            Debug.Log("✓✓✓ 所有場景都很乾淨！");
        }
        Debug.Log("════════════════════════════════════════════");
    }

    static int CleanMissingScriptsInHierarchy(GameObject go)
    {
        int count = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);

        // 遞迴處理子物件
        foreach (Transform child in go.transform)
        {
            count += CleanMissingScriptsInHierarchy(child.gameObject);
        }

        return count;
    }

    [MenuItem("Game/Clean Missing Scripts in Current Scene")]
    public static void CleanCurrentScene()
    {
        var scene = EditorSceneManager.GetActiveScene();
        Debug.Log($"🧹 清理場景: {scene.name}");

        var rootObjects = scene.GetRootGameObjects();
        int totalRemoved = 0;

        foreach (var rootObj in rootObjects)
        {
            int removed = CleanMissingScriptsInHierarchy(rootObj);
            totalRemoved += removed;

            if (removed > 0)
            {
                Debug.Log($"  ✓ {rootObj.name}: 移除 {removed} 個缺失腳本");
            }
        }

        if (totalRemoved > 0)
        {
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"✓ 總共移除 {totalRemoved} 個缺失的腳本引用");
        }
        else
        {
            Debug.Log("✓ 場景中沒有缺失的腳本");
        }
    }
}
