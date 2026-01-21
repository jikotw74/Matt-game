using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class SetupBuildSettings : MonoBehaviour
{
    [MenuItem("Game/Setup Build Settings")]
    public static void Setup()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        
        // 按順序加入場景
        scenes.Add(new EditorBuildSettingsScene("Assets/_Project/Scenes/MainMenu.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/_Project/Scenes/Lobby.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/_Project/Scenes/QuizGame.unity", true));
        
        EditorBuildSettings.scenes = scenes.ToArray();
        
        Debug.Log("Build Settings 已設定完成！");
        Debug.Log("場景順序：");
        Debug.Log("0. MainMenu");
        Debug.Log("1. Lobby");
        Debug.Log("2. QuizGame");
    }
}