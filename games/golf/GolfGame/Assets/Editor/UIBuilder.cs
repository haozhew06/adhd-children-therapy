#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

/// <summary>
/// 菜单：Tools ▶ ⛳ Build Golf UI
/// 一键在场景中创建完整的 Canvas UI，并自动绑定 UIManager 的所有字段。
/// </summary>
public static class UIBuilder
{
    [MenuItem("Tools/⛳ Build Golf UI")]
    public static void Build()
    {
        // ── 若已有 Canvas，先删掉重建 ───────────────────────────
        var existCanvas = Object.FindAnyObjectByType<Canvas>();
        if (existCanvas != null)
        {
            Undo.DestroyObjectImmediate(existCanvas.gameObject);
            Debug.Log("[UIBuilder] 已删除旧 Canvas，重新创建。");
        }

        // ── Canvas ──────────────────────────────────────────────
        var cv = new GameObject("Canvas");
        var canvas = cv.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = cv.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        cv.AddComponent<GraphicRaycaster>();

        // ── EventSystem ─────────────────────────────────────────
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        // ── HUD 顶部横栏 ─────────────────────────────────────────
        var hud = MakePanel(cv.transform, "HUD_Panel",
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(0, -30), new Vector2(0, 60));
        hud.AddComponent<Image>().color = new Color(0, 0, 0, 0.5f);

        var tHole    = MakeLabel(hud.transform, "Lbl_Hole",    "Hole 1",  22, new Vector2(-420, 0));
        var tStrokes = MakeLabel(hud.transform, "Lbl_Strokes", "Hits: 0", 22, new Vector2(-210, 0));
        var tPar     = MakeLabel(hud.transform, "Lbl_Par",     "Par: 3",  22, new Vector2(   0, 0));
        var tScore   = MakeLabel(hud.transform, "Lbl_Score",   "E",       22, new Vector2( 210, 0));

        // ── 阶段标签（顶部居中）─────────────────────────────────
        var tPhase = MakeLabel(cv.transform, "Text_Phase", "", 34, Vector2.zero);
        SetAnchor(tPhase, new Vector2(0.5f, 1f), new Vector2(0, -90));
        tPhase.GetComponent<TMP_Text>().color = Color.yellow;

        // ── 提示文字（底部居中）─────────────────────────────────
        var tMsg = MakeLabel(cv.transform, "Text_Message", "Press SPACE to start aiming", 26, Vector2.zero);
        SetAnchor(tMsg, new Vector2(0.5f, 0f), new Vector2(0, 120));
        tMsg.GetComponent<RectTransform>().sizeDelta = new Vector2(720, 50);

        // ── 力度条（横向，底部）─────────────────────────────────
        var ppGO = MakePanel(cv.transform, "Power_Panel",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0, 200), new Vector2(420, 44));
        ppGO.AddComponent<Image>().color = new Color(0, 0, 0, 0.5f);
        MakeLabel(ppGO.transform, "Lbl_Power", "Power", 20, new Vector2(-170, 0));
        var sPow = MakeHorizontalSlider(ppGO.transform, "Slider_Power", new Color(1f, 0.6f, 0.1f));
        ppGO.SetActive(false);

        // ── 弧度条（竖向，右侧）─────────────────────────────────
        var apGO = MakePanel(cv.transform, "Arc_Panel",
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(-60, 0), new Vector2(52, 220));
        apGO.AddComponent<Image>().color = new Color(0, 0, 0, 0.5f);
        MakeLabel(apGO.transform, "Lbl_High", "High", 16, new Vector2(0,  118));
        MakeLabel(apGO.transform, "Lbl_Arc",  "Arc",  18, new Vector2(0, -118));
        var sArc = MakeVerticalSlider(apGO.transform, "Slider_Arc", new Color(0.3f, 0.85f, 1f));
        apGO.SetActive(false);

        // ── 结算面板（居中遮罩）─────────────────────────────────
        var rpGO = MakePanel(cv.transform, "Result_Panel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(500, 320));
        rpGO.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.88f);
        var tTitle  = MakeLabel(rpGO.transform, "Text_Result_Title",  "", 42, new Vector2(0,  100));
        var tDetail = MakeLabel(rpGO.transform, "Text_Result_Detail", "", 22, new Vector2(0,   36));
        tDetail.GetComponent<RectTransform>().sizeDelta = new Vector2(420, 54);

        // Next Hole 按钮（左）
        var btnGO   = new GameObject("Btn_Next");
        btnGO.transform.SetParent(rpGO.transform, false);
        btnGO.AddComponent<Image>().color = new Color(0.15f, 0.6f, 0.15f);
        var btn   = btnGO.AddComponent<Button>();
        var btnRT = btnGO.GetComponent<RectTransform>();
        btnRT.anchorMin = btnRT.anchorMax = new Vector2(0.5f, 0f);
        btnRT.anchoredPosition = new Vector2(-120, 44);
        btnRT.sizeDelta = new Vector2(200, 52);
        MakeLabel(btnGO.transform, "BtnLabel", "Next Hole ->", 20, Vector2.zero);

        // Back to House 按钮（右）
        var btnHouseGO  = new GameObject("Btn_BackToHouse");
        btnHouseGO.transform.SetParent(rpGO.transform, false);
        btnHouseGO.AddComponent<Image>().color = new Color(0.2f, 0.4f, 0.7f);
        var btnHouse    = btnHouseGO.AddComponent<Button>();
        var btnHouseRT  = btnHouseGO.GetComponent<RectTransform>();
        btnHouseRT.anchorMin = btnHouseRT.anchorMax = new Vector2(0.5f, 0f);
        btnHouseRT.anchoredPosition = new Vector2(100, 44);
        btnHouseRT.sizeDelta = new Vector2(200, 52);
        MakeLabel(btnHouseGO.transform, "BtnLabel", "Back to House", 20, Vector2.zero);

        rpGO.SetActive(false);

        // ── 自动绑定 UIManager ───────────────────────────────────
        var ui = Object.FindAnyObjectByType<UIManager>();
        if (ui != null)
        {
            ui.textHole         = tHole.GetComponent<TMP_Text>();
            ui.textStrokes      = tStrokes.GetComponent<TMP_Text>();
            ui.textPar          = tPar.GetComponent<TMP_Text>();
            ui.textScore        = tScore.GetComponent<TMP_Text>();
            ui.textMessage      = tMsg.GetComponent<TMP_Text>();
            ui.textPhaseLabel   = tPhase.GetComponent<TMP_Text>();
            ui.powerPanel       = ppGO;
            ui.sliderPower      = sPow;
            ui.arcPanel         = apGO;
            ui.sliderArc        = sArc;
            ui.resultPanel      = rpGO;
            ui.textResultTitle  = tTitle.GetComponent<TMP_Text>();
            ui.textResultDetail = tDetail.GetComponent<TMP_Text>();
            ui.btnNextHole      = btn;
            ui.btnBackToHouse   = btnHouse;
            EditorUtility.SetDirty(ui);
            Debug.Log("✅ UIManager 所有字段已自动绑定！");
        }
        else
        {
            Debug.LogWarning("⚠️ 场景中找不到 UIManager 组件，请手动绑定字段。");
        }

        Undo.RegisterCreatedObjectUndo(cv, "Build Golf UI");
        Selection.activeGameObject = cv;
        Debug.Log("⛳ Golf UI 搭建完成！按 Play 即可看到所有 UI 元素。");
    }

    // ── 辅助方法 ─────────────────────────────────────────────────

    static GameObject MakePanel(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return go;
    }

    static GameObject MakeLabel(Transform parent, string name, string text, float fontSize, Vector2 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(230, 44);
        return go;
    }

    static Slider MakeHorizontalSlider(Transform parent, string name, Color fillColor)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(1f, 0.5f);
        rt.offsetMin = new Vector2(28, -14);
        rt.offsetMax = new Vector2(-10, 14);

        var bgGO  = new GameObject("BG"); bgGO.transform.SetParent(go.transform, false);
        var bgImg = bgGO.AddComponent<Image>(); bgImg.color = new Color(0.22f, 0.22f, 0.22f);
        var bgRT  = bgGO.GetComponent<RectTransform>();
        bgRT.anchorMin = Vector2.zero; bgRT.anchorMax = Vector2.one; bgRT.sizeDelta = Vector2.zero;

        var faGO = new GameObject("Fill Area"); faGO.transform.SetParent(go.transform, false);
        var faRT = faGO.AddComponent<RectTransform>();
        faRT.anchorMin = new Vector2(0f, 0.2f); faRT.anchorMax = new Vector2(1f, 0.8f);
        faRT.offsetMin = new Vector2(5, 0); faRT.offsetMax = new Vector2(-5, 0);

        var fGO  = new GameObject("Fill"); fGO.transform.SetParent(faGO.transform, false);
        var fImg = fGO.AddComponent<Image>(); fImg.color = fillColor;
        var fRT  = fGO.GetComponent<RectTransform>();
        fRT.anchorMin = Vector2.zero; fRT.anchorMax = new Vector2(0f, 1f); fRT.sizeDelta = Vector2.zero;

        var slider = go.AddComponent<Slider>();
        slider.direction     = Slider.Direction.LeftToRight;
        slider.fillRect      = fRT;
        slider.targetGraphic = bgImg;
        slider.minValue      = 0f; slider.maxValue = 1f; slider.value = 0f;
        slider.interactable  = false;
        return slider;
    }

    static Slider MakeVerticalSlider(Transform parent, string name, Color fillColor)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(-14, 24);
        rt.offsetMax = new Vector2( 14, -24);

        var bgGO  = new GameObject("BG"); bgGO.transform.SetParent(go.transform, false);
        var bgImg = bgGO.AddComponent<Image>(); bgImg.color = new Color(0.22f, 0.22f, 0.22f);
        var bgRT  = bgGO.GetComponent<RectTransform>();
        bgRT.anchorMin = Vector2.zero; bgRT.anchorMax = Vector2.one; bgRT.sizeDelta = Vector2.zero;

        var faGO = new GameObject("Fill Area"); faGO.transform.SetParent(go.transform, false);
        var faRT = faGO.AddComponent<RectTransform>();
        faRT.anchorMin = new Vector2(0.2f, 0f); faRT.anchorMax = new Vector2(0.8f, 1f);
        faRT.offsetMin = new Vector2(0, 5); faRT.offsetMax = new Vector2(0, -5);

        var fGO  = new GameObject("Fill"); fGO.transform.SetParent(faGO.transform, false);
        var fImg = fGO.AddComponent<Image>(); fImg.color = fillColor;
        var fRT  = fGO.GetComponent<RectTransform>();
        fRT.anchorMin = Vector2.zero; fRT.anchorMax = new Vector2(1f, 0f); fRT.sizeDelta = Vector2.zero;

        var slider = go.AddComponent<Slider>();
        slider.direction     = Slider.Direction.BottomToTop;
        slider.fillRect      = fRT;
        slider.targetGraphic = bgImg;
        slider.minValue      = 0f; slider.maxValue = 1f; slider.value = 0f;
        slider.interactable  = false;
        return slider;
    }

    static void SetAnchor(GameObject go, Vector2 anchor, Vector2 pos)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
    }
}
#endif
