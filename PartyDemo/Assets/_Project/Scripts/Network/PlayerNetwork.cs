using Mirror;
using UnityEngine;
using System;

public class PlayerNetwork : NetworkBehaviour
{
    // === 同步變數 ===
    [SyncVar(hook = nameof(OnPlayerNameChanged))]
    public string playerName = "Player";

    [SyncVar(hook = nameof(OnScoreChanged))]
    public int score = 0;

    [SyncVar(hook = nameof(OnReadyChanged))]
    public bool isReady = false;

    [SyncVar]
    public int playerIndex = -1;

    [SyncVar]
    public Color playerColor = Color.white;

    // === 靜態事件(全域)===
    public static event Action<PlayerNetwork> OnPlayerJoined;
    public static event Action<PlayerNetwork> OnPlayerLeft;

    // === 實例事件 ===
    public event Action<string> OnNameUpdated;
    public event Action<int> OnScoreUpdated;
    public event Action<bool> OnReadyUpdated;

    // === 本地玩家參考 ===
    public static PlayerNetwork LocalPlayer { get; private set; }

    // === 生命週期 ===
    public override void OnStartClient()
    {
        base.OnStartClient();

        if (isLocalPlayer)
        {
            LocalPlayer = this;
            string savedName = PlayerPrefs.GetString("PlayerName", $"Player{netId}");
            CmdSetPlayerName(savedName);
        }

        OnPlayerJoined?.Invoke(this);
        Debug.Log($"[Client] Player joined: {playerName} (isLocal: {isLocalPlayer})");
    }

    public override void OnStopClient()
    {
        base.OnStopClient();

        if (isLocalPlayer)
        {
            LocalPlayer = null;
        }

        OnPlayerLeft?.Invoke(this);
        Debug.Log($"[Client] Player left: {playerName}");
    }

    // === SyncVar Hooks ===
    void OnPlayerNameChanged(string oldName, string newName)
    {
        Debug.Log($"[SyncVar] Name changed: {oldName} → {newName}");
        OnNameUpdated?.Invoke(newName);
    }

    void OnScoreChanged(int oldScore, int newScore)
    {
        Debug.Log($"[SyncVar] Score changed: {oldScore} → {newScore}");
        OnScoreUpdated?.Invoke(newScore);
    }

    void OnReadyChanged(bool oldReady, bool newReady)
    {
        Debug.Log($"[SyncVar] Ready changed: {oldReady} → {newReady}");
        OnReadyUpdated?.Invoke(newReady);
    }

    // === Commands(Client → Server)===
    [Command]
    public void CmdSetPlayerName(string name)
    {
        playerName = name;
    }

    [Command]
    public void CmdSetReady(bool ready)
    {
        isReady = ready;

        // 通知 LobbyManager
        if (LobbyManager.Instance != null)
        {
            LobbyManager.Instance.OnPlayerReadyChanged();
        }
    }

    [Command]
    public void CmdBuzzIn()
    {
        if (QuizManager.Instance != null)
        {
            QuizManager.Instance.TryBuzzIn(this);
        }
    }

    [Command]
    public void CmdSubmitAnswer(int answerIndex)
    {
        if (QuizManager.Instance != null)
        {
            QuizManager.Instance.SubmitAnswer(this, answerIndex);
        }
    }

    // === Server 方法 ===
    [Server]
    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log($"[Server] {playerName} score: {score} (+{amount})");
    }

    [Server]
    public void ResetScore()
    {
        score = 0;
    }

    [Server]
    public void SetPlayerIndex(int index)
    {
        playerIndex = index;
    }

    [Server]
    public void SetPlayerColor(Color color)
    {
        playerColor = color;
    }

    // === ClientRpc(Server → All Clients)===
    [ClientRpc]
    public void RpcShowBuzzInEffect()
    {
        Debug.Log($"[Effect] {playerName} buzzed in!");
        // TODO: 播放音效和視覺特效
    }

    [ClientRpc]
    public void RpcShowCorrectEffect()
    {
        Debug.Log($"[Effect] {playerName} answered correctly!");
        // TODO: 播放正確答案特效
    }

    [ClientRpc]
    public void RpcShowWrongEffect()
    {
        Debug.Log($"[Effect] {playerName} answered wrong!");
        // TODO: 播放錯誤答案特效
    }
}
