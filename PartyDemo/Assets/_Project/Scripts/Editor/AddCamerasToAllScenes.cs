using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class AddCamerasToAllScenes : MonoBehaviour
{
    [MenuItem("Game/Add Cameras To All Scenes")]
    public static void AddCameras()
    {
        AddCameraToScene("Assets/_Project/Scenes/Lobby.unity");
        AddCameraToScene("Assets/_Project/Scenes/QuizGame.unity");
        
        // 回到 MainMenu 場景
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        
        Debug.Log("所有場景都已添加相機！");
    }
    
    static void AddCameraToScene(string scenePath)
    {
        var scene = EditorSceneManager.OpenScene(scenePath);
        
        // 檢查是否已經有相機
        var camera = FindObjectOfType<Camera>();
        if (camera == null)
        {
            var cameraObj = new GameObject("Main Camera");
            cameraObj.tag = "MainCamera";
            cameraObj.AddComponent<Camera>();
            cameraObj.AddComponent<AudioListener>();
            cameraObj.transform.position = new Vector3(0, 0, -10);
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"{scene.name} 場景已添加相機");
        }
        else
        {
            Debug.Log($"{scene.name} 場景已經有相機");
        }
    }
}