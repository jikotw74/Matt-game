using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 自動化測試輔助腳本 - 在 Play Mode 中自動點擊 Host Game 按鈕
/// </summary>
public class AutoClickHelper : MonoBehaviour
{
    public static bool AutoClickEnabled = false;
    private static AutoClickHelper instance;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!AutoClickEnabled) return;

        if (scene.name == "MainMenu")
        {
            // 在 MainMenu 場景自動點擊 Host Button
            Invoke(nameof(ClickHostButton), 1f);
        }
    }

    void ClickHostButton()
    {
        var mainMenuUI = FindObjectOfType<MainMenuUI>();
        if (mainMenuUI != null && mainMenuUI.hostButton != null)
        {
            Debug.Log("[AutoClickHelper] 自動點擊 Host Button");
            mainMenuUI.hostButton.onClick.Invoke();
            AutoClickEnabled = false; // 只點擊一次
        }
        else
        {
            Debug.LogWarning("[AutoClickHelper] 找不到 Host Button");
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void OnRuntimeMethodLoad()
    {
        // 檢查是否需要自動點擊（通過 PlayerPrefs 控制）
        if (PlayerPrefs.GetInt("AutoTest_Enabled", 0) == 1)
        {
            AutoClickEnabled = true;
            var helper = new GameObject("AutoClickHelper");
            helper.AddComponent<AutoClickHelper>();
            Debug.Log("[AutoClickHelper] 自動測試已啟用");

            // 重置標誌
            PlayerPrefs.SetInt("AutoTest_Enabled", 0);
            PlayerPrefs.Save();
        }
    }
}
