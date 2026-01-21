using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class FixLobbyCanvas : MonoBehaviour
{
    [MenuItem("Game/Fix Lobby Canvas")]
    public static void Fix()
    {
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

        var canvasScaler = canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
        canvasScaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referenceResolution = new Vector2(1920, 1080);
        canvasScaler.matchWidthOrHeight = 0.5f;

        // 刪除重複的 CountdownPanel
        int deletedCount = 0;
        foreach (Transform child in canvas.transform)
        {
            if (child.name == "CountdownPanel")
            {
                deletedCount++;
                if (deletedCount > 1)
                {
                    Debug.LogWarning($"刪除重複的 CountdownPanel: {child.gameObject.GetInstanceID()}");
                    DestroyImmediate(child.gameObject);
                }
            }
        }

        EditorUtility.SetDirty(canvas);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());

        Debug.Log("Lobby Canvas 修復完成！");
        Debug.Log($"Canvas RenderMode: {canvasComponent.renderMode}");
        Debug.Log($"Canvas Scaler Mode: {canvasScaler.uiScaleMode}");
        Debug.Log($"Reference Resolution: {canvasScaler.referenceResolution}");
    }
}
