using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FixAllScenes : MonoBehaviour
{
    [MenuItem("Game/Fix All Scenes Setup")]
    public static void FixAll()
    {
        FixMainMenuScene();
        FixLobbyScene();
        FixQuizGameScene();
        
        Debug.Log("所有場景修復完成！");
    }
    
    static void FixMainMenuScene()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        
        // 設置 Canvas
        var canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            var canvasComponent = canvas.GetComponent<Canvas>();
            canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
            
            // 設置 MainMenuUI 引用
            var mainMenuUI = canvas.GetComponent<MainMenuUI>();
            if (mainMenuUI != null)
            {
                SerializedObject so = new SerializedObject(mainMenuUI);
                so.FindProperty("playerNameInput").objectReferenceValue = GameObject.Find("PlayerNameInput")?.GetComponent<TMP_InputField>();
                so.FindProperty("ipAddressInput").objectReferenceValue = GameObject.Find("IPAddressInput")?.GetComponent<TMP_InputField>();
                so.FindProperty("hostButton").objectReferenceValue = GameObject.Find("HostButton")?.GetComponent<Button>();
                so.FindProperty("joinButton").objectReferenceValue = GameObject.Find("JoinButton")?.GetComponent<Button>();
                so.FindProperty("quitButton").objectReferenceValue = GameObject.Find("QuitButton")?.GetComponent<Button>();
                so.FindProperty("statusText").objectReferenceValue = GameObject.Find("StatusText")?.GetComponent<TextMeshProUGUI>();
                so.FindProperty("connectingPanel").objectReferenceValue = canvas.transform.Find("ConnectingPanel")?.gameObject;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(mainMenuUI);
            }
        }
        
        // 設置相機
        var camera = FindObjectOfType<Camera>();
        if (camera != null)
        {
            camera.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            camera.clearFlags = CameraClearFlags.SolidColor;
        }
        
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("MainMenu 場景修復完成");
    }
    
    static void FixLobbyScene()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/Lobby.unity");
        
        var canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            var canvasComponent = canvas.GetComponent<Canvas>();
            canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
        }
        
        var camera = FindObjectOfType<Camera>();
        if (camera != null)
        {
            camera.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            camera.clearFlags = CameraClearFlags.SolidColor;
        }
        
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("Lobby 場景修復完成");
    }
    
    static void FixQuizGameScene()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/QuizGame.unity");
        
        var canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            var canvasComponent = canvas.GetComponent<Canvas>();
            canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
        }
        
        var camera = FindObjectOfType<Camera>();
        if (camera != null)
        {
            camera.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            camera.clearFlags = CameraClearFlags.SolidColor;
        }
        
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("QuizGame 場景修復完成");
    }
}