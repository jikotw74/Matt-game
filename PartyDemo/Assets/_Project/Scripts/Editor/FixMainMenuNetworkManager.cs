using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Mirror;
using System.Linq;

/// <summary>
/// 修復 MainMenu 場景中重複的 NetworkManager
/// </summary>
public class FixMainMenuNetworkManager
{
    [MenuItem("Game/Fix MainMenu NetworkManager Duplicates")]
    public static void FixDuplicates()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("🔧 修復 MainMenu NetworkManager 重複");
        Debug.Log("════════════════════════════════════════════");

        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");

        var allNetworkManagers = Object.FindObjectsByType<NetworkManager>(FindObjectsSortMode.None);
        var gameNetworkManagers = allNetworkManagers.OfType<GameNetworkManager>().ToArray();

        Debug.Log($"找到 {allNetworkManagers.Length} 個 NetworkManager");
        Debug.Log($"其中 {gameNetworkManagers.Length} 個是 GameNetworkManager");

        if (gameNetworkManagers.Length == 0)
        {
            Debug.LogError("✗ 找不到 GameNetworkManager！");
            return;
        }

        if (gameNetworkManagers.Length == 1)
        {
            Debug.Log("✓ 只有一個 GameNetworkManager，沒有重複");
            return;
        }

        // 保留第一個，刪除其他的
        Debug.Log($"\n保留第一個 GameNetworkManager: {gameNetworkManagers[0].gameObject.name}");

        for (int i = 1; i < gameNetworkManagers.Length; i++)
        {
            Debug.Log($"  移除重複: {gameNetworkManagers[i].gameObject.name}");
            Object.DestroyImmediate(gameNetworkManagers[i].gameObject);
        }

        // 檢查剩餘的 NetworkManager
        allNetworkManagers = Object.FindObjectsByType<NetworkManager>(FindObjectsSortMode.None);
        Debug.Log($"\n修復後的 NetworkManager 數量: {allNetworkManagers.Length}");

        EditorSceneManager.SaveScene(scene);

        Debug.Log("");
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("✓✓✓ MainMenu NetworkManager 修復完成！");
        Debug.Log("════════════════════════════════════════════");
    }

    [MenuItem("Game/List All NetworkManagers in MainMenu")]
    public static void ListNetworkManagers()
    {
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("📋 列出 MainMenu 中所有 NetworkManager");
        Debug.Log("════════════════════════════════════════════");

        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");

        var allObjects = scene.GetRootGameObjects();
        Debug.Log($"場景根物件數量: {allObjects.Length}\n");

        foreach (var rootObj in allObjects)
        {
            Debug.Log($"根物件: {rootObj.name}");
            ListNetworkManagersInHierarchy(rootObj, "  ");
        }

        var networkManagers = Object.FindObjectsByType<NetworkManager>(FindObjectsSortMode.None);
        Debug.Log($"\n總共找到 {networkManagers.Length} 個 NetworkManager:");
        foreach (var nm in networkManagers)
        {
            Debug.Log($"  - {nm.gameObject.name} (Type: {nm.GetType().Name})");
            Debug.Log($"    Scene: {nm.gameObject.scene.name}");
            Debug.Log($"    InstanceID: {nm.GetInstanceID()}");
        }

        Debug.Log("════════════════════════════════════════════");
    }

    static void ListNetworkManagersInHierarchy(GameObject obj, string indent)
    {
        var nm = obj.GetComponent<NetworkManager>();
        if (nm != null)
        {
            Debug.Log($"{indent}✓ 找到 NetworkManager: {obj.name} (Type: {nm.GetType().Name})");
        }

        foreach (Transform child in obj.transform)
        {
            ListNetworkManagersInHierarchy(child.gameObject, indent + "  ");
        }
    }
}
