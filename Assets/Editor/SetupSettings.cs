using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class SetupSettings
{
    [MenuItem("Naan Rush/Setup Settings Module")]
    public static void Run()
    {
        var canvas = GameObject.Find("Canvas");
        var topBar = GameObject.Find("TopBar");
        var setBtnObj = GameObject.Find("SettingsBtn");

        if(canvas == null || setBtnObj == null) {
            Debug.LogError("Canvas or SettingsBtn not found!");
            return;
        }

        // Wipe old setup if exists
        var old = GameObject.Find("SettingsPanel");
        if(old) GameObject.DestroyImmediate(old);
        var oldSm = canvas.GetComponent<SettingsManager>();
        if(oldSm) GameObject.DestroyImmediate(oldSm);

        // Panel
        var panelObj = new GameObject("SettingsPanel");
        panelObj.transform.SetParent(canvas.transform, false);
        var pImg = panelObj.AddComponent<Image>();
        pImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        pImg.type = Image.Type.Sliced;
        pImg.color = new Color(0, 0, 0, 0.85f);

        var pRect = panelObj.GetComponent<RectTransform>();
        pRect.sizeDelta = new Vector2(800, 500);
        pRect.anchoredPosition = Vector2.zero;

        DefaultControls.Resources uiRec = new DefaultControls.Resources();
        uiRec.standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        uiRec.background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        uiRec.knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

        // Title
        var titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panelObj.transform, false);
        var txt = titleObj.AddComponent<Text>();
        txt.text = "MUSIC VOLUME";
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.color = Color.white;
        txt.fontSize = 50;
        txt.alignment = TextAnchor.MiddleCenter;
        var tRect = titleObj.GetComponent<RectTransform>();
        tRect.sizeDelta = new Vector2(600, 100);
        tRect.anchoredPosition = new Vector2(0, 150);

        // Slider
        var sliderObj = DefaultControls.CreateSlider(uiRec);
        sliderObj.transform.SetParent(panelObj.transform, false);
        var slRect = sliderObj.GetComponent<RectTransform>();
        slRect.sizeDelta = new Vector2(600, 50);
        slRect.anchoredPosition = new Vector2(0, 20);

        // Close Button
        var closeBtn = DefaultControls.CreateButton(uiRec);
        closeBtn.transform.SetParent(panelObj.transform, false);
        closeBtn.name = "CloseBtn";
        var cbRect = closeBtn.GetComponent<RectTransform>();
        cbRect.sizeDelta = new Vector2(300, 100);
        cbRect.anchoredPosition = new Vector2(0, -120);
        var cbTxt = closeBtn.GetComponentInChildren<Text>();
        cbTxt.text = "CLOSE";
        cbTxt.fontSize = 40;
        cbTxt.color = Color.black;
        
        closeBtn.AddComponent<ButtonAnimator>();

        // Link Script
        var sm = canvas.AddComponent<SettingsManager>();
        sm.settingsPanel = panelObj;
        sm.volumeSlider = sliderObj.GetComponent<Slider>();
        sm.closeButton = closeBtn.GetComponent<Button>();
        sm.openButton = setBtnObj.GetComponent<Button>();
        
        var bgm = GameObject.Find("BackgroundMusic");
        if(bgm) sm.bgmSource = bgm.GetComponent<AudioSource>();

        panelObj.SetActive(false);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        Debug.Log("Settings setup complete!");
    }
}
