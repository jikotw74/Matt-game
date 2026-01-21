using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameNetworkManager : NetworkManager
{
    public static GameNetworkManager Instance { get; private set; }

    [Header("Game Settings")]
    public const int MaxPlayers = 4;
    public const int MinPlayersToStart = 2;

    [Header("Scenes")]
    public string lobbyScene = "Lobby";
    public string gameScene = "QuizGame";

    public override void Awake()
    {
        base.Awake();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        maxConnections = MaxPlayers;

        // 關閉自動創建 player，改為手動控制
        autoCreatePlayer = false;
    }

    public override void OnStartHost()
    {
        base.OnStartHost();
        Debug.Log("[Server] Host started");

        // Host 啟動後切換到 Lobby 場景
        ServerChangeScene(lobbyScene);
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        Debug.Log("[Client] Client started");
    }

    public override void OnClientConnect()
    {
        base.OnClientConnect();
        Debug.Log("[Client] Connected to server");
    }

    public override void OnClientSceneChanged()
    {
        base.OnClientSceneChanged();
        Debug.Log($"[Client] Scene changed to: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}");

        // 場景切換後，手動添加 player（只在沒有 player 時）
        if (NetworkClient.localPlayer == null)
        {
            NetworkClient.AddPlayer();
            Debug.Log("[Client] Requesting to add player...");
        }
        else
        {
            Debug.Log("[Client] Player already exists, skipping AddPlayer");
        }
    }

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        // 檢查連接是否已經有 player
        if (conn.identity != null)
        {
            Debug.Log("[Server] Connection already has a player, skipping...");
            return;
        }

        // 檢查是否已達上限
        if (numPlayers >= MaxPlayers)
        {
            Debug.LogWarning("[Server] Server is full!");
            conn.Disconnect();
            return;
        }

        base.OnServerAddPlayer(conn);
        Debug.Log($"[Server] Player added. Total: {numPlayers}/{MaxPlayers}");
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        Debug.Log("[Server] Player disconnected");
        base.OnServerDisconnect(conn);
    }

    public override void OnClientDisconnect()
    {
        base.OnClientDisconnect();
        Debug.Log("[Client] Disconnected from server");

        // 返回主選單
        SceneManager.LoadScene("MainMenu");
    }

    // 切換到遊戲場景
    [Server]
    public void StartGame()
    {
        ServerChangeScene(gameScene);
    }

    // 返回大廳
    [Server]
    public void ReturnToLobby()
    {
        ServerChangeScene(lobbyScene);
    }
}
