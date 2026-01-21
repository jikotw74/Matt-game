using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SetupAllUIReferences : MonoBehaviour
{
    [MenuItem("Game/Setup All UI References")]
    public static void SetupAll()
    {
        SetupLobbyUI();
        Debug.Log("所有 UI 引用設置完成！");
    }
    
    static void SetupLobbyUI()
    {
        // 載入 Lobby 場景
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Lobby.unity");
        
        // 找到 LobbyUI
        var lobbyUI = FindObjectOfType<LobbyUI>();
        if (lobbyUI == null)
        {
            Debug.LogError("找不到 LobbyUI 元件！");
            return;
        }
        
        // 設置引用
        lobbyUI.playerListContainer = GameObject.Find("PlayerListContainer")?.transform;
        lobbyUI.playerEntryPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/PlayerEntry.prefab");
        lobbyUI.readyButton = GameObject.Find("ReadyButton")?.GetComponent<Button>();
        lobbyUI.readyButtonText = GameObject.Find("ReadyButtonText")?.GetComponent<TextMeshProUGUI>();
        lobbyUI.leaveButton = GameObject.Find("LeaveButton")?.GetComponent<Button>();
        lobbyUI.statusText = GameObject.Find("StatusText")?.GetComponent<TextMeshProUGUI>();
        lobbyUI.countdownText = GameObject.Find("CountdownText")?.GetComponent<TextMeshProUGUI>();
        lobbyUI.countdownPanel = GameObject.Find("CountdownPanel");
        
        EditorUtility.SetDirty(lobbyUI);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Lobby UI 引用設置完成！");
    }
}