using Mirror;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LobbyManager : NetworkBehaviour
{
    public static LobbyManager Instance { get; private set; }

    [Header("Settings")]
    public float countdownTime = 3f;
    [Tooltip("允許單人測試模式（開發用）")]
    public bool allowSinglePlayerTest = true;

    // === 同步變數 ===
    [SyncVar(hook = nameof(OnCountdownChanged))]
    public float countdown = -1f;

    [SyncVar(hook = nameof(OnStateChanged))]
    public LobbyState state = LobbyState.Waiting;

    // === 事件 ===
    public event System.Action<float> OnCountdownUpdated;
    public event System.Action<LobbyState> OnStateUpdated;
    public event System.Action OnAllPlayersReady;

    // 顏色池
    private readonly Color[] playerColors = new Color[]
    {
        new Color(0.9f, 0.3f, 0.3f), // 紅
        new Color(0.3f, 0.5f, 0.9f), // 藍
        new Color(0.3f, 0.9f, 0.4f), // 綠
        new Color(0.9f, 0.9f, 0.3f)  // 黃
    };

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // === SyncVar Hooks ===
    void OnCountdownChanged(float oldValue, float newValue)
    {
        OnCountdownUpdated?.Invoke(newValue);
    }

    void OnStateChanged(LobbyState oldState, LobbyState newState)
    {
        OnStateUpdated?.Invoke(newState);
    }

    // === Server Logic ===
    [Server]
    public void OnPlayerReadyChanged()
    {
        if (state != LobbyState.Waiting) return;

        var players = GetAllPlayers();
        int readyCount = players.Count(p => p.isReady);
        int totalCount = players.Count;

        Debug.Log($"[Lobby] Ready check: {readyCount}/{totalCount}");

        // 檢查是否可以啟動遊戲
        bool canStart = false;

        if (allowSinglePlayerTest && totalCount >= 1 && readyCount == totalCount)
        {
            // 單人測試模式：1 人就可以開始
            canStart = true;
            Debug.Log("[Lobby] 單人測試模式啟動");
        }
        else if (totalCount >= GameNetworkManager.MinPlayersToStart && readyCount == totalCount)
        {
            // 正常模式：需要至少 MinPlayersToStart 人
            canStart = true;
        }

        if (canStart)
        {
            StartCoroutine(StartCountdown());
        }
    }

    [Server]
    IEnumerator StartCountdown()
    {
        state = LobbyState.Countdown;
        countdown = countdownTime;

        while (countdown > 0)
        {
            yield return new WaitForSeconds(1f);
            countdown--;

            // 檢查是否有人取消準備
            var players = GetAllPlayers();
            if (!players.All(p => p.isReady))
            {
                CancelCountdown();
                yield break;
            }
        }

        // 開始遊戲
        StartGame();
    }

    [Server]
    void CancelCountdown()
    {
        StopAllCoroutines();
        state = LobbyState.Waiting;
        countdown = -1;
        Debug.Log("[Lobby] Countdown cancelled");
    }

    [Server]
    void StartGame()
    {
        state = LobbyState.Starting;

        // 為每個玩家分配 index 和顏色
        var players = GetAllPlayers();
        for (int i = 0; i < players.Count; i++)
        {
            players[i].SetPlayerIndex(i);
            players[i].SetPlayerColor(playerColors[i % playerColors.Length]);
            players[i].ResetScore();
        }

        Debug.Log("[Lobby] Starting game...");

        // 通知所有客戶端
        RpcOnGameStarting();

        // 切換場景
        GameNetworkManager.Instance?.StartGame();
    }

    [ClientRpc]
    void RpcOnGameStarting()
    {
        Debug.Log("[Client] Game is starting!");
        OnAllPlayersReady?.Invoke();
    }

    // === Helper ===
    public List<PlayerNetwork> GetAllPlayers()
    {
        return FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None).ToList();
    }

    public int GetPlayerCount()
    {
        return GetAllPlayers().Count;
    }

    public int GetReadyCount()
    {
        return GetAllPlayers().Count(p => p.isReady);
    }
}
