using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SetupMainMenuLayout : MonoBehaviour
{
    [MenuItem("Game/Setup MainMenu Layout")]
    public static void Setup()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        
        // 找到 Panel
        var canvas = GameObject.Find("Canvas");
        var panel = canvas.transform.Find("Panel");
        
        if (panel == null)
        {
            Debug.LogError("找不到 Panel!");
            return;
        }
        
        // 刪除所有重複和不需要的子物件
        for (int i = panel.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(panel.GetChild(i).gameObject);
        }
        
        // 創建標題
        CreateText(panel, "TitleText", "Quiz Party Game", 60, new Vector2(0, 250), new Vector2(600, 100));
        
        // 創建輸入框
        CreateInputField(panel, "PlayerNameInput", "Player Name", new Vector2(0, 150));
        CreateInputField(panel, "IPAddressInput", "localhost", new Vector2(0, 80));
        
        // 創建按鈕
        CreateButton(panel, "HostButton", "Host Game", new Vector2(0, 0));
        CreateButton(panel, "JoinButton", "Join Game", new Vector2(0, -70));
        CreateButton(panel, "QuitButton", "Quit", new Vector2(0, -140));
        
        // 創建狀態文字
        CreateText(panel, "StatusText", "", 24, new Vector2(0, -210), new Vector2(600, 50));
        
        Debug.Log("MainMenu UI 佈局設置完成！");
        
        // 保存場景
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        
        // 重新設置 MainMenuUI 引用
        EditorApplication.delayCall += () => {
            if (EditorApplication.isPlaying) return;
            var fixScript = FindObjectOfType<FixMainMenuUI>();
            FixMainMenuUI.Fix();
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
    
    static void CreateInputField(Transform parent, string name, string placeholder, Vector2 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(400, 50);
        
        var img = go.AddComponent<Image>();
        img.color = new Color(1, 1, 1, 0.1f);
        
        var inputField = go.AddComponent<TMP_InputField>();
        
        // 創建 TextArea
        var textArea = new GameObject("Text Area");
        textArea.transform.SetParent(go.transform, false);
        var textAreaRT = textArea.AddComponent<RectTransform>();
        textAreaRT.anchorMin = Vector2.zero;
        textAreaRT.anchorMax = Vector2.one;
        textAreaRT.offsetMin = new Vector2(10, 0);
        textAreaRT.offsetMax = new Vector2(-10, 0);
        textArea.AddComponent<RectMask2D>();
        
        // 創建 Placeholder
        var placeholderGO = new GameObject("Placeholder");
        placeholderGO.transform.SetParent(textArea.transform, false);
        var placeholderRT = placeholderGO.AddComponent<RectTransform>();
        placeholderRT.anchorMin = Vector2.zero;
        placeholderRT.anchorMax = Vector2.one;
        placeholderRT.offsetMin = Vector2.zero;
        placeholderRT.offsetMax = Vector2.zero;
        var placeholderText = placeholderGO.AddComponent<TextMeshProUGUI>();
        placeholderText.text = placeholder;
        placeholderText.fontSize = 20;
        placeholderText.color = new Color(1, 1, 1, 0.5f);
        placeholderText.alignment = TextAlignmentOptions.MidlineLeft;
        
        // 創建 Text
        var textGO = new GameObject("Text");
        textGO.transform.SetParent(textArea.transform, false);
        var textRT = textGO.AddComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;
        var text = textGO.AddComponent<TextMeshProUGUI>();
        text.text = "";
        text.fontSize = 20;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        
        inputField.textViewport = textAreaRT;
        inputField.textComponent = text;
        inputField.placeholder = placeholderText;
    }
    
    static void CreateButton(Transform parent, string name, string text, Vector2 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(300, 50);
        
        var img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.6f, 1f, 1f);
        
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        
        // 創建文字
        var textGO = new GameObject("Text");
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
}