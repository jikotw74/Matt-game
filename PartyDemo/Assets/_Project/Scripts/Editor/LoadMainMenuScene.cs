using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class LoadMainMenuScene : MonoBehaviour
{
    [MenuItem("Game/Load MainMenu Scene")]
    public static void LoadMainMenu()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("MainMenu 場景已載入");
    }
}