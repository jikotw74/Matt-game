using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class CleanupLobbyScene : MonoBehaviour
{
    [MenuItem("Game/Cleanup Lobby Scene")]
    public static void Cleanup()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/Lobby.unity");

        var canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("找不到 Canvas!");
            return;
        }

        // 刪除場景根層級的 PlayerEntry（應該只在 Prefab 中）
        var playerEntry = GameObject.Find("PlayerEntry");
        if (playerEntry != null && playerEntry.transform.parent == null)
        {
            Debug.LogWarning("刪除場景根層級的 PlayerEntry");
            DestroyImmediate(playerEntry);
        }

        // 確保只有一個 CountdownPanel
        var lobbyUI = canvas.GetComponent<LobbyUI>();
        Transform referencedCountdownPanel = null;

        if (lobbyUI != null && lobbyUI.countdownPanel != null)
        {
            referencedCountdownPanel = lobbyUI.countdownPanel.transform;
        }

        int countdownCount = 0;
        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
        {
            var child = canvas.transform.GetChild(i);
            if (child.name == "CountdownPanel")
            {
                countdownCount++;
                // 如果這不是被引用的 CountdownPanel，刪除它
                if (referencedCountdownPanel != null && child != referencedCountdownPanel)
                {
                    Debug.LogWarning($"刪除重複的 CountdownPanel: {child.gameObject.GetInstanceID()}");
                    DestroyImmediate(child.gameObject);
                }
                // 如果沒有引用，保留第一個，刪除其他
                else if (referencedCountdownPanel == null && countdownCount > 1)
                {
                    Debug.LogWarning($"刪除重複的 CountdownPanel: {child.gameObject.GetInstanceID()}");
                    DestroyImmediate(child.gameObject);
                }
            }
        }

        EditorUtility.SetDirty(canvas);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());

        Debug.Log("Lobby 場景清理完成！");
    }
}
