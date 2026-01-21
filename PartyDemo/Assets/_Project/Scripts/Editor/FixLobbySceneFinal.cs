using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class FixLobbySceneFinal : MonoBehaviour
{
    [MenuItem("Game/Fix Lobby Scene Final")]
    public static void Fix()
    {
        // 打開 Lobby 場景
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/Lobby.unity");

        var canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("找不到 Canvas!");
            return;
        }

        // 修正 Canvas 設置
        var canvasComponent = canvas.GetComponent<Canvas>();
        canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;

        var canvasScaler = canvas.GetComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referenceResolution = new Vector2(1920, 1080);
        canvasScaler.matchWidthOrHeight = 0.5f;

        // 刪除場景根層級的 PlayerEntry（如果存在）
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
                // 保留第一個被引用的，刪除其他的
                if (referencedCountdownPanel != null && child != referencedCountdownPanel)
                {
                    Debug.LogWarning($"刪除重複的 CountdownPanel: {child.gameObject.GetInstanceID()}");
                    DestroyImmediate(child.gameObject);
                }
                else if (referencedCountdownPanel == null && countdownCount > 1)
                {
                    Debug.LogWarning($"刪除重複的 CountdownPanel: {child.gameObject.GetInstanceID()}");
                    DestroyImmediate(child.gameObject);
                }
            }
        }

        // 標記為 Dirty 並保存
        EditorUtility.SetDirty(canvas);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());

        Debug.Log("===== Lobby 場景最終修復完成！=====");
        Debug.Log($"Canvas RenderMode: {canvasComponent.renderMode}");
        Debug.Log($"Canvas Scaler Mode: {canvasScaler.uiScaleMode}");
        Debug.Log($"Reference Resolution: {canvasScaler.referenceResolution}");
        Debug.Log($"Match Width/Height: {canvasScaler.matchWidthOrHeight}");
        Debug.Log("場景已保存！");
    }
}
