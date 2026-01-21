using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FixLobbyScene : MonoBehaviour
{
    [MenuItem("Game/Fix Lobby Scene")]
    public static void Fix()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/Lobby.unity");
        
        // 找到 Canvas 和 LobbyUI
        var canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("找不到 Canvas!");
            return;
        }
        
        var lobbyUI = canvas.GetComponent<LobbyUI>();
        if (lobbyUI == null)
        {
            Debug.LogError("找不到 LobbyUI!");
            return;
        }
        
        // 設置 Canvas
        var canvasComponent = canvas.GetComponent<Canvas>();
        canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
        
        // 使用 SerializedObject 設置引用
        SerializedObject so = new SerializedObject(lobbyUI);
        
        so.FindProperty("playerListContainer").objectReferenceValue = GameObject.Find("PlayerListContainer")?.transform;
        so.FindProperty("playerEntryPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/PlayerEntry.prefab");
        so.FindProperty("readyButton").objectReferenceValue = GameObject.Find("ReadyButton")?.GetComponent<Button>();
        so.FindProperty("readyButtonText").objectReferenceValue = GameObject.Find("ReadyButtonText")?.GetComponent<TextMeshProUGUI>();
        so.FindProperty("leaveButton").objectReferenceValue = GameObject.Find("LeaveButton")?.GetComponent<Button>();
        so.FindProperty("statusText").objectReferenceValue = GameObject.Find("StatusText")?.GetComponent<TextMeshProUGUI>();
        so.FindProperty("countdownText").objectReferenceValue = canvas.transform.Find("CountdownPanel/CountdownText")?.GetComponent<TextMeshProUGUI>();
        so.FindProperty("countdownPanel").objectReferenceValue = canvas.transform.Find("CountdownPanel")?.gameObject;
        
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(lobbyUI);
        
        // 確保 CountdownPanel 初始是關閉的
        var countdownPanel = canvas.transform.Find("CountdownPanel")?.gameObject;
        if (countdownPanel != null)
        {
            countdownPanel.SetActive(false);
        }
        
        // 刪除任何重複的 NetworkManager (Lobby 場景不應該有 NetworkManager)
        var networkManagers = FindObjectsOfType<Mirror.NetworkManager>();
        foreach (var nm in networkManagers)
        {
            Debug.LogWarning($"在 Lobby 場景發現 NetworkManager，將刪除: {nm.gameObject.name}");
            DestroyImmediate(nm.gameObject);
        }
        
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        
        Debug.Log("Lobby 場景修復完成！");
        Debug.Log($"playerListContainer: {lobbyUI.playerListContainer != null}");
        Debug.Log($"playerEntryPrefab: {lobbyUI.playerEntryPrefab != null}");
        Debug.Log($"readyButton: {lobbyUI.readyButton != null}");
        Debug.Log($"countdownPanel: {lobbyUI.countdownPanel != null}");
    }
}