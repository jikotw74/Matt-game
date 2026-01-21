using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Mirror;

public class LobbyUI : MonoBehaviour
{
    [Header("Player List")]
    public Transform playerListContainer;
    public GameObject playerEntryPrefab;

    [Header("Controls")]
    public Button readyButton;
    public TextMeshProUGUI readyButtonText;
    public Button leaveButton;

    [Header("Status")]
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI countdownText;
    public GameObject countdownPanel;

    private Dictionary<uint, GameObject> playerEntries = new Dictionary<uint, GameObject>();
    private bool isReady = false;

    void Start()
    {
        // 綁定按鈕
        readyButton.onClick.AddListener(OnReadyClicked);
        leaveButton.onClick.AddListener(OnLeaveClicked);

        // 訂閱事件
        PlayerNetwork.OnPlayerJoined += OnPlayerJoined;
        PlayerNetwork.OnPlayerLeft += OnPlayerLeft;

        if (LobbyManager.Instance != null)
        {
            LobbyManager.Instance.OnCountdownUpdated += OnCountdownUpdated;
            LobbyManager.Instance.OnStateUpdated += OnStateUpdated;
        }

        // 初始狀態
        countdownPanel.SetActive(false);
        UpdateReadyButton();
        UpdateStatus();
    }

    void OnDestroy()
    {
        PlayerNetwork.OnPlayerJoined -= OnPlayerJoined;
        PlayerNetwork.OnPlayerLeft -= OnPlayerLeft;

        if (LobbyManager.Instance != null)
        {
            LobbyManager.Instance.OnCountdownUpdated -= OnCountdownUpdated;
            LobbyManager.Instance.OnStateUpdated -= OnStateUpdated;
        }
    }

    void OnPlayerJoined(PlayerNetwork player)
    {
        // 建立玩家條目
        var entry = Instantiate(playerEntryPrefab, playerListContainer);
        playerEntries[player.netId] = entry;

        UpdatePlayerEntry(player);

        // 訂閱該玩家的事件
        player.OnNameUpdated += _ => UpdatePlayerEntry(player);
        player.OnReadyUpdated += _ => UpdatePlayerEntry(player);

        UpdateStatus();
    }

    void OnPlayerLeft(PlayerNetwork player)
    {
        if (playerEntries.TryGetValue(player.netId, out var entry))
        {
            Destroy(entry);
            playerEntries.Remove(player.netId);
        }

        UpdateStatus();
    }

    void UpdatePlayerEntry(PlayerNetwork player)
    {
        if (!playerEntries.TryGetValue(player.netId, out var entry)) return;

        var texts = entry.GetComponentsInChildren<TextMeshProUGUI>();
        if (texts.Length >= 2)
        {
            texts[0].text = player.playerName + (player.isLocalPlayer ? " (You)" : "");
            texts[1].text = player.isReady ? "Ready" : "Not Ready";
            texts[1].color = player.isReady ? Color.green : Color.gray;
        }

        // 顏色指示
        var image = entry.GetComponent<Image>();
        if (image != null)
        {
            image.color = player.isReady ? new Color(0.2f, 0.8f, 0.2f, 0.3f) : new Color(0.5f, 0.5f, 0.5f, 0.2f);
        }
    }

    void OnReadyClicked()
    {
        isReady = !isReady;

        if (PlayerNetwork.LocalPlayer != null)
        {
            PlayerNetwork.LocalPlayer.CmdSetReady(isReady);
        }

        UpdateReadyButton();
    }

    void OnLeaveClicked()
    {
        var networkManager = GameNetworkManager.Instance;
        if (networkManager != null)
        {
            if (NetworkServer.active && NetworkClient.isConnected)
            {
                networkManager.StopHost();
            }
            else if (NetworkClient.isConnected)
            {
                networkManager.StopClient();
            }
        }
    }

    void OnCountdownUpdated(float countdown)
    {
        if (countdown > 0)
        {
            countdownPanel.SetActive(true);
            countdownText.text = Mathf.CeilToInt(countdown).ToString();
        }
        else
        {
            countdownPanel.SetActive(false);
        }
    }

    void OnStateUpdated(LobbyState state)
    {
        switch (state)
        {
            case LobbyState.Waiting:
                statusText.text = "Waiting for players...";
                readyButton.interactable = true;
                break;
            case LobbyState.Countdown:
                statusText.text = "Game starting...";
                readyButton.interactable = true;
                break;
            case LobbyState.Starting:
                statusText.text = "Loading game...";
                readyButton.interactable = false;
                break;
        }
    }

    void UpdateReadyButton()
    {
        readyButtonText.text = isReady ? "Cancel" : "Ready";
        readyButton.GetComponent<Image>().color = isReady ? Color.yellow : Color.green;
    }

    void UpdateStatus()
    {
        if (LobbyManager.Instance != null)
        {
            int current = LobbyManager.Instance.GetPlayerCount();
            int ready = LobbyManager.Instance.GetReadyCount();
            statusText.text = $"Players: {current}/{GameNetworkManager.MaxPlayers} (Ready: {ready})";
        }
    }
}
