using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public class QuickBuild
{
    [MenuItem("Game/Quick Build for Testing")]
    public static void BuildGame()
    {
        string buildPath = "C:/git/Matt-game/Builds/QuizPartyTest/QuizParty.exe";

        // 確保目錄存在
        string directory = Path.GetDirectoryName(buildPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // 設置場景
        string[] scenes = {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Lobby.unity",
            "Assets/_Project/Scenes/QuizGame.unity"
        };

        // Build 選項
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = buildPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.Development // 開發版本，可以看 Console
        };

        Debug.Log("[Build] 開始建立測試版本...");
        Debug.Log($"[Build] 輸出路徑: {buildPath}");

        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[Build] ✓ Build 成功！大小: {summary.totalSize / 1024 / 1024} MB");
            Debug.Log($"[Build] 路徑: {buildPath}");

            // 詢問是否要打開資料夾
            if (EditorUtility.DisplayDialog("Build 成功",
                $"Build 完成！\n路徑: {buildPath}\n\n是否要打開 Build 資料夾？",
                "是", "否"))
            {
                EditorUtility.RevealInFinder(buildPath);
            }
        }
        else
        {
            Debug.LogError($"[Build] ✗ Build 失敗: {summary.result}");
        }
    }
}
