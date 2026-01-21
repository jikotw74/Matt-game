using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Input Fields")]
    public TMP_InputField playerNameInput;
    public TMP_InputField ipAddressInput;

    [Header("Buttons")]
    public Button hostButton;
    public Button joinButton;
    public Button quitButton;

    [Header("Status")]
    public TextMeshProUGUI statusText;
    public GameObject connectingPanel;

    private GameNetworkManager networkManager;

    void Start()
    {
        networkManager = FindObjectOfType<GameNetworkManager>();

        // 載入儲存的設定
        playerNameInput.text = PlayerPrefs.GetString("PlayerName", "Player");
        ipAddressInput.text = PlayerPrefs.GetString("LastIP", "localhost");

        // 綁定按鈕事件
        hostButton.onClick.AddListener(OnHostClicked);
        joinButton.onClick.AddListener(OnJoinClicked);
        quitButton.onClick.AddListener(OnQuitClicked);

        // 初始狀態
        connectingPanel.SetActive(false);
        statusText.text = "";
    }

    void OnHostClicked()
    {
        SaveSettings();
        SetStatus("Starting host...");
        ShowConnecting(true);

        networkManager.StartHost();
    }

    void OnJoinClicked()
    {
        SaveSettings();

        string address = ipAddressInput.text;
        if (string.IsNullOrEmpty(address))
        {
            address = "localhost";
        }

        networkManager.networkAddress = address;
        SetStatus($"Connecting to {address}...");
        ShowConnecting(true);

        networkManager.StartClient();
    }

    void OnQuitClicked()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    void SaveSettings()
    {
        PlayerPrefs.SetString("PlayerName", playerNameInput.text);
        PlayerPrefs.SetString("LastIP", ipAddressInput.text);
        PlayerPrefs.Save();
    }

    void SetStatus(string message)
    {
        statusText.text = message;
        Debug.Log($"[MainMenu] {message}");
    }

    void ShowConnecting(bool show)
    {
        connectingPanel.SetActive(show);
        hostButton.interactable = !show;
        joinButton.interactable = !show;
    }
}
