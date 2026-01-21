using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RebuildLobbyUI : MonoBehaviour
{
    [MenuItem("Game/Rebuild Lobby UI")]
    public static void Rebuild()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/Lobby.unity");
        
        // 刪除所有 NetworkManager（Lobby 不應該有）
        var networkManagers = FindObjectsOfType<Mirror.NetworkManager>();
        foreach (var nm in networkManagers)
        {
            Debug.LogWarning($"刪除 NetworkManager: {nm.gameObject.name}");
            DestroyImmediate(nm.gameObject);
        }
        
        var canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("找不到 Canvas!");
            return;
        }
        
        // 設置 Canvas
        var canvasComponent = canvas.GetComponent<Canvas>();
        canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
        
        // 找到或創建 Panel
        var panelTransform = canvas.transform.Find("Panel");
        GameObject panel;
        if (panelTransform == null)
        {
            panel = new GameObject("Panel");
            panel.transform.SetParent(canvas.transform, false);
        }
        else
        {
            panel = panelTransform.gameObject;
        }
        
        // 刪除 Panel 的所有子物件
        for (int i = panel.transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(panel.transform.GetChild(i).gameObject);
        }
        
        // 設置 Panel
        var panelRT = panel.GetComponent<RectTransform>();
        if (panelRT == null)
        {
            panelRT = panel.AddComponent<RectTransform>();
        }
        panelRT.anchorMin = Vector2.zero;
        panelRT.anchorMax = Vector2.one;
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;
        
        var panelImage = panel.GetComponent<Image>();
        if (panelImage == null)
        {
            panelImage = panel.AddComponent<Image>();
        }
        panelImage.color = new Color(0.15f, 0.15f, 0.15f, 0.95f);
        
        // 創建標題
        CreateText(panel.transform, "TitleText", "Lobby", 48, new Vector2(0, 300), new Vector2(600, 80));
        
        // 創建玩家列表容器
        CreatePlayerList(panel.transform);
        
        // 創建按鈕
        CreateButton(panel.transform, "ReadyButton", "Ready", new Vector2(-100, -250));
        CreateButton(panel.transform, "LeaveButton", "Leave", new Vector2(100, -250));
        
        // 創建狀態文字
        CreateText(panel.transform, "StatusText", "Waiting for players...", 24, new Vector2(0, -320), new Vector2(600, 50));
        
        // 創建倒數計時面板
        CreateCountdownPanel(canvas.transform);
        
        Debug.Log("Lobby UI 重建完成！");
        
        // 保存並設置引用
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        
        // 重新設置 LobbyUI 引用
        EditorApplication.delayCall += () => {
            if (EditorApplication.isPlaying) return;
            FixLobbyScene.Fix();
        };
    }
    
    static void CreateText(Transform parent, string name, string text, int fontSize, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
    }
    
    static void CreatePlayerList(Transform parent)
    {
        var container = new GameObject("PlayerListContainer");
        container.transform.SetParent(parent, false);
        
        var rt = container.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0, 50);
        rt.sizeDelta = new Vector2(500, 400);
        
        var vlg = container.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 10;
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childControlHeight = false;
        vlg.childControlWidth = false;
        vlg.childForceExpandHeight = false;
        vlg.childForceExpandWidth = false;
    }
    
    static void CreateButton(Transform parent, string name, string text, Vector2 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(180, 50);
        
        var img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.6f, 1f, 1f);
        
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        
        // 創建文字
        var textGO = new GameObject(name + "Text");
        textGO.transform.SetParent(go.transform, false);
        var textRT = textGO.AddComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;
        var tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 24;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
    }
    
    static void CreateCountdownPanel(Transform parent)
    {
        var panel = new GameObject("CountdownPanel");
        panel.transform.SetParent(parent, false);
        
        var rt = panel.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        
        var img = panel.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0.8f);
        
        // 創建倒數計時文字
        var textGO = new GameObject("CountdownText");
        textGO.transform.SetParent(panel.transform, false);
        var textRT = textGO.AddComponent<RectTransform>();
        textRT.anchorMin = new Vector2(0.5f, 0.5f);
        textRT.anchorMax = new Vector2(0.5f, 0.5f);
        textRT.anchoredPosition = Vector2.zero;
        textRT.sizeDelta = new Vector2(400, 200);
        var tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.text = "Starting in...";
        tmp.fontSize = 72;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        
        // 預設關閉
        panel.SetActive(false);
    }
}