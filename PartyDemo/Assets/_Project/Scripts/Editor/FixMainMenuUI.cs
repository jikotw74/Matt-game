using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FixMainMenuUI : MonoBehaviour
{
    [MenuItem("Game/Fix MainMenu UI References")]
    public static void Fix()
    {
        // 確保在 MainMenu 場景
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        
        // 找到 Canvas 上的 MainMenuUI 元件
        var canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("找不到 Canvas！");
            return;
        }
        
        var mainMenuUI = canvas.GetComponent<MainMenuUI>();
        if (mainMenuUI == null)
        {
            Debug.LogError("找不到 MainMenuUI 元件！");
            return;
        }
        
        // 使用 SerializedObject 設置引用
        SerializedObject so = new SerializedObject(mainMenuUI);
        
        // 設置每個引用
        so.FindProperty("playerNameInput").objectReferenceValue = GameObject.Find("PlayerNameInput")?.GetComponent<TMP_InputField>();
        so.FindProperty("ipAddressInput").objectReferenceValue = GameObject.Find("IPAddressInput")?.GetComponent<TMP_InputField>();
        so.FindProperty("hostButton").objectReferenceValue = GameObject.Find("HostButton")?.GetComponent<Button>();
        so.FindProperty("joinButton").objectReferenceValue = GameObject.Find("JoinButton")?.GetComponent<Button>();
        so.FindProperty("quitButton").objectReferenceValue = GameObject.Find("QuitButton")?.GetComponent<Button>();
        so.FindProperty("statusText").objectReferenceValue = GameObject.Find("StatusText")?.GetComponent<TextMeshProUGUI>();
        so.FindProperty("connectingPanel").objectReferenceValue = canvas.transform.Find("ConnectingPanel")?.gameObject;
        
        // 應用修改
        so.ApplyModifiedProperties();
        
        // 標記為 Dirty 並保存
        EditorUtility.SetDirty(mainMenuUI);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        
        Debug.Log("MainMenuUI 引用已修復並保存！");
        
        // 驗證
        Debug.Log($"playerNameInput: {mainMenuUI.playerNameInput != null}");
        Debug.Log($"ipAddressInput: {mainMenuUI.ipAddressInput != null}");
        Debug.Log($"hostButton: {mainMenuUI.hostButton != null}");
        Debug.Log($"joinButton: {mainMenuUI.joinButton != null}");
        Debug.Log($"quitButton: {mainMenuUI.quitButton != null}");
        Debug.Log($"statusText: {mainMenuUI.statusText != null}");
        Debug.Log($"connectingPanel: {mainMenuUI.connectingPanel != null}");
    }
}