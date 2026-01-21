using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Mirror;

/// <summary>
/// 檢查 NetworkManager 設置，確保只有 MainMenu 場景有 NetworkManager
/// </summary>
public class CheckNetworkManagerSetup
{
    [MenuItem("Game/Check NetworkManager Setup")]
    public static void CheckSetup()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🔍 檢查 NetworkManager 設置");
        Debug.Log("════════════════════════════════════════════");

        string[] scenePaths = new[]
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Lobby.unity",
            "Assets/_Project/Scenes/QuizGame.unity"
        };

        foreach (string scenePath in scenePaths)
        {
            var scene = EditorSceneManager.OpenScene(scenePath);
            Debug.Log($"\n檢查場景: {scene.name}");

            var networkManagers = Object.FindObjectsByType<NetworkManager>(FindObjectsSortMode.None);
            var gameNetworkManagers = Object.FindObjectsByType<GameNetworkManager>(FindObjectsSortMode.None);

            Debug.Log($"  NetworkManager 數量: {networkManagers.Length}");
            Debug.Log($"  GameNetworkManager 數量: {gameNetworkManagers.Length}");

            if (scene.name == "MainMenu")
            {
                // MainMenu 應該有 NetworkManager
                if (gameNetworkManagers.Length == 0)
                {
                    Debug.LogWarning($"  ⚠️ MainMenu 應該有 GameNetworkManager!");
                }
                else
                {
                    Debug.Log($"  ✓ 正確：MainMenu 有 GameNetworkManager");
                }
            }
            else
            {
                // Lobby 和 QuizGame 不應該有 NetworkManager
                if (networkManagers.Length > 0 || gameNetworkManagers.Length > 0)
                {
                    Debug.LogWarning($"  ⚠️ {scene.name} 不應該有 NetworkManager!");
                    Debug.LogWarning($"     NetworkManager 會從 MainMenu 保留到其他場景");

                    foreach (var nm in networkManagers)
                    {
                        Debug.LogWarning($"     找到: {nm.gameObject.name}");
                    }
                    foreach (var gnm in gameNetworkManagers)
                    {
                        Debug.LogWarning($"     找到: {gnm.gameObject.name}");
                    }
                }
                else
                {
                    Debug.Log($"  ✓ 正確：{scene.name} 沒有 NetworkManager");
                }
            }
        }

        Debug.Log("");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("✓ NetworkManager 檢查完成");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("");
        Debug.Log("💡 說明：");
        Debug.Log("- MainMenu 應該有 GameNetworkManager（DontDestroyOnLoad）");
        Debug.Log("- Lobby 和 QuizGame 不需要 NetworkManager");
        Debug.Log("- NetworkManager 會自動保留到其他場景");
        Debug.Log("- 如果有重複，請刪除 Lobby 和 QuizGame 中的 NetworkManager");
    }

    [MenuItem("Game/Remove NetworkManager from Lobby and Quiz")]
    public static void RemoveExtraNetworkManagers()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🗑️ 移除多餘的 NetworkManager");
        Debug.Log("════════════════════════════════════════════");

        string[] scenePaths = new[]
        {
            "Assets/_Project/Scenes/Lobby.unity",
            "Assets/_Project/Scenes/QuizGame.unity"
        };

        int removedCount = 0;

        foreach (string scenePath in scenePaths)
        {
            var scene = EditorSceneManager.OpenScene(scenePath);
            Debug.Log($"\n檢查場景: {scene.name}");

            var networkManagers = Object.FindObjectsByType<NetworkManager>(FindObjectsSortMode.None);

            foreach (var nm in networkManagers)
            {
                Debug.Log($"  移除: {nm.gameObject.name}");
                Object.DestroyImmediate(nm.gameObject);
                removedCount++;
            }

            if (networkManagers.Length == 0)
            {
                Debug.Log("  ✓ 沒有 NetworkManager");
            }
            else
            {
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"  ✓ 已移除 {networkManagers.Length} 個 NetworkManager");
            }
        }

        Debug.Log("");
        Debug.Log("════════════════════════════════════════════");
        if (removedCount > 0)
        {
            Debug.Log($"✓✓✓ 總共移除了 {removedCount} 個 NetworkManager");
        }
        else
        {
            Debug.Log("✓✓✓ 沒有多餘的 NetworkManager");
        }
        Debug.Log("════════════════════════════════════════════");
    }
}
