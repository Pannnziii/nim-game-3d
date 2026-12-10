using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Giao diện bổ sung dựng lúc chạy game bằng cách nhân bản nút / ô chọn / panel có sẵn (nên giữ đúng phong cách):
/// nút Thống kê và Tuỳ chọn ở menu, ô chọn người đi trước và số đá, nút Hoàn tác, hai panel phụ, hiệu ứng thắng.
/// </summary>
public class ExtraUi : MonoBehaviour
{
    /// <summary>Các lựa chọn số đá ban đầu; 0 = ngẫu nhiên.</summary>
    public static readonly int[] StoneChoices = { 0, 10, 15, 20, 25, 30, 40, 50 };

    public Button btnStats, btnOptions, btnUndo, btnBackStats, btnBackOptions;
    public TMP_Dropdown dropdownFirst, dropdownStones;
    public GameObject panelStats, panelOptions;
    public TextMeshProUGUI txtBtnStats, txtBtnOptions, txtBtnUndo, txtBtnBackStats, txtBtnBackOptions;
    public TextMeshProUGUI txtStatsBody, txtOptionsTitle, txtMusicLabel, txtSfxLabel;
    public Slider sliderMusic, sliderSfx;

    private UiAspectFit fit;
    private readonly List<GameObject> confetti = new List<GameObject>();

    public bool AnyOverlayOpen =>
        (panelStats != null && panelStats.activeSelf) || (panelOptions != null && panelOptions.activeSelf);

    public void CloseOverlays()
    {
        if (panelStats != null) panelStats.SetActive(false);
        if (panelOptions != null) panelOptions.SetActive(false);
    }

    // ---------------------------------------------------------------- dựng giao diện

    public void Build(GameManager gm)
    {
        var canvas = gm.panelMainMenu.GetComponentInParent<Canvas>();
        fit = canvas != null ? canvas.GetComponent<UiAspectFit>() : null;

        BuildMenu(gm);
        BuildSetup(gm);
        BuildInGame(gm);
        BuildInfoPanels(gm);
    }

    static void Place(RectTransform rt, float x0, float y0, float x1, float y1)
    {
        if (rt == null) return;
        rt.anchorMin = new Vector2(x0, y0);
        rt.anchorMax = new Vector2(x1, y1);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static RectTransform Child(Transform parent, string path)
    {
        var t = parent != null ? parent.Find(path) : null;
        return t != null ? (RectTransform)t : null;
    }

    static Button CloneButton(Button src, Transform parent, string name)
    {
        var go = Instantiate(src.gameObject, parent, false);
        go.name = name;
        var b = go.GetComponent<Button>();
        b.onClick = new Button.ButtonClickedEvent();   // bỏ các sự kiện gắn sẵn từ nút gốc
        return b;
    }

    static TMP_Dropdown CloneDropdown(TMP_Dropdown src, Transform parent, string name)
    {
        var go = Instantiate(src.gameObject, parent, false);
        go.name = name;
        go.SetActive(true);
        var d = go.GetComponent<TMP_Dropdown>();
        d.onValueChanged = new TMP_Dropdown.DropdownEvent();
        AutoSize(d.captionText, 0.8f);
        AutoSize(d.itemText, 0.8f);
        return d;
    }

    static void AutoSize(TMP_Text t, float scale = 1f)
    {
        if (t == null) return;
        t.enableAutoSizing = true;
        t.fontSizeMax = Mathf.Max(t.fontSize * scale, 24f);
        t.fontSizeMin = 14f;
    }

    void BuildMenu(GameManager gm)
    {
        var frame = gm.panelMainMenu.transform.Find("Frame_Image");
        var play = Child(frame, "Btn_Play");
        var cont = Child(frame, "Btn_Continue");
        var lang = Child(frame, "Btn_Language");
        var exit = Child(frame, "Btn_Exit");
        if (frame == null || lang == null) return;

        // Ba hàng, hai cột
        const float L0 = 0.23f, L1 = 0.48f, R0 = 0.50f, R1 = 0.75f;
        const float a0 = 0.575f, a1 = 0.675f, b0 = 0.455f, b1 = 0.555f, c0 = 0.335f, c1 = 0.435f;

        btnStats = CloneButton(lang.GetComponent<Button>(), frame, "Btn_Stats");
        btnOptions = CloneButton(lang.GetComponent<Button>(), frame, "Btn_Options");
        txtBtnStats = btnStats.GetComponentInChildren<TextMeshProUGUI>();
        txtBtnOptions = btnOptions.GetComponentInChildren<TextMeshProUGUI>();

        Place(cont, L0, a0, L1, a1);
        Place(play, R0, a0, R1, a1);
        Place((RectTransform)btnStats.transform, L0, b0, L1, b1);
        Place((RectTransform)btnOptions.transform, R0, b0, R1, b1);
        Place(lang, L0, c0, L1, c1);
        Place(exit, R0, c0, R1, c1);
    }

    void BuildSetup(GameManager gm)
    {
        var frame = gm.panelSettings.transform.Find("Frame_Image");
        if (frame == null) return;

        dropdownFirst = CloneDropdown(gm.dropdownMaxTake, frame, "Dropdown_First");
        dropdownStones = CloneDropdown(gm.dropdownMaxTake, frame, "Dropdown_Stones");

        const float L0 = 0.22f, L1 = 0.48f, R0 = 0.50f, R1 = 0.76f;
        Place((RectTransform)gm.dropdownMaxTake.transform, L0, 0.600f, L1, 0.690f);
        Place((RectTransform)gm.dropdownMode.transform, R0, 0.600f, R1, 0.690f);
        Place((RectTransform)dropdownFirst.transform, L0, 0.500f, L1, 0.590f);
        Place((RectTransform)gm.dropdownDifficulty.transform, R0, 0.500f, R1, 0.590f);
        Place((RectTransform)dropdownStones.transform, L0, 0.400f, L1, 0.490f);
        Place(Child(frame, "Btn_NewGame"), 0.37f, 0.295f, 0.62f, 0.390f);
    }

    void BuildInGame(GameManager gm)
    {
        var pause = Child(gm.panelInGame.transform, "Btn_Pause");
        if (pause == null) return;
        btnUndo = CloneButton(pause.GetComponent<Button>(), gm.panelInGame.transform, "Btn_Undo");
        txtBtnUndo = btnUndo.GetComponentInChildren<TextMeshProUGUI>();
        Place((RectTransform)btnUndo.transform, 0.09f, 0.26f, 0.30f, 0.36f);
    }

    GameObject ClonePanel(GameObject src, string name)
    {
        var p = Instantiate(src, src.transform.parent, false);
        p.name = name;
        p.SetActive(false);
        if (fit != null) fit.Register((RectTransform)p.transform);
        return p;
    }

    void BuildInfoPanels(GameManager gm)
    {
        // --- Thống kê
        panelStats = ClonePanel(gm.panelTutorial, "Panel_Stats");
        var statsInfo = Child(panelStats.transform, "Frame_Image/Txt_Info");
        txtStatsBody = statsInfo.GetComponent<TextMeshProUGUI>();
        AutoSize(txtStatsBody);
        Place(statsInfo, 0.27f, 0.38f, 0.73f, 0.70f);
        var acceptStats = Child(panelStats.transform, "Frame_Image/Btn_Accept");
        btnBackStats = acceptStats.GetComponent<Button>();
        btnBackStats.onClick = new Button.ButtonClickedEvent();
        txtBtnBackStats = acceptStats.GetComponentInChildren<TextMeshProUGUI>();

        // --- Tuỳ chọn (âm lượng)
        panelOptions = ClonePanel(gm.panelTutorial, "Panel_Options");
        var frame = panelOptions.transform.Find("Frame_Image");
        var title = Child(frame, "Txt_Info");
        txtOptionsTitle = title.GetComponent<TextMeshProUGUI>();
        AutoSize(txtOptionsTitle);
        Place(title, 0.27f, 0.60f, 0.73f, 0.69f);

        txtMusicLabel = MakeLabel(title, frame, "Lbl_Music", 0.27f, 0.49f, 0.44f, 0.57f);
        txtSfxLabel = MakeLabel(title, frame, "Lbl_Sfx", 0.27f, 0.39f, 0.44f, 0.47f);
        sliderMusic = MakeSlider(frame, "Slider_Music", 0.45f, 0.49f, 0.72f, 0.57f);
        sliderSfx = MakeSlider(frame, "Slider_Sfx", 0.45f, 0.39f, 0.72f, 0.47f);

        var acceptOpt = Child(frame, "Btn_Accept");
        btnBackOptions = acceptOpt.GetComponent<Button>();
        btnBackOptions.onClick = new Button.ButtonClickedEvent();
        txtBtnBackOptions = acceptOpt.GetComponentInChildren<TextMeshProUGUI>();
    }

    TextMeshProUGUI MakeLabel(RectTransform template, Transform parent, string name, float x0, float y0, float x1, float y1)
    {
        var go = Instantiate(template.gameObject, parent, false);
        go.name = name;
        var rt = (RectTransform)go.transform;
        Place(rt, x0, y0, x1, y1);
        var t = go.GetComponent<TextMeshProUGUI>();
        t.alignment = TextAlignmentOptions.MidlineRight;
        AutoSize(t);
        return t;
    }

    static Slider MakeSlider(Transform parent, string name, float x0, float y0, float x1, float y1)
    {
        var root = new GameObject(name, typeof(RectTransform));
        root.transform.SetParent(parent, false);
        Place((RectTransform)root.transform, x0, y0, x1, y1);

        var bg = NewImage(root.transform, "Background", new Color(0.10f, 0.06f, 0.03f, 0.95f));
        Place(bg.rectTransform, 0f, 0.38f, 1f, 0.62f);

        var fillArea = new GameObject("Fill Area", typeof(RectTransform)).GetComponent<RectTransform>();
        fillArea.SetParent(root.transform, false);
        Place(fillArea, 0f, 0.38f, 1f, 0.62f);
        var fill = NewImage(fillArea, "Fill", new Color(0.90f, 0.68f, 0.20f, 1f));
        fill.rectTransform.anchorMin = Vector2.zero;
        fill.rectTransform.anchorMax = Vector2.one;
        fill.rectTransform.offsetMin = Vector2.zero;
        fill.rectTransform.offsetMax = Vector2.zero;

        var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform)).GetComponent<RectTransform>();
        handleArea.SetParent(root.transform, false);
        Place(handleArea, 0f, 0f, 1f, 1f);
        handleArea.offsetMin = new Vector2(14f, 0f);
        handleArea.offsetMax = new Vector2(-14f, 0f);
        var handle = NewImage(handleArea, "Handle", new Color(0.97f, 0.92f, 0.78f, 1f));
        handle.rectTransform.anchorMin = new Vector2(0f, 0.12f);
        handle.rectTransform.anchorMax = new Vector2(0f, 0.88f);
        handle.rectTransform.sizeDelta = new Vector2(26f, 0f);

        var slider = root.AddComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        return slider;
    }

    static Image NewImage(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.color = color;
        return img;
    }

    // ---------------------------------------------------------------- ngôn ngữ

    static void SetOptions(TMP_Dropdown dd, List<string> texts)
    {
        if (dd == null) return;
        int v = Mathf.Clamp(dd.value, 0, texts.Count - 1);
        dd.ClearOptions();
        dd.AddOptions(texts);
        dd.SetValueWithoutNotify(v);
        dd.RefreshShownValue();
    }

    public void ApplyLanguage(bool en)
    {
        if (txtBtnStats) txtBtnStats.text = en ? "STATS" : "THỐNG KÊ";
        if (txtBtnOptions) txtBtnOptions.text = en ? "OPTIONS" : "TUỲ CHỌN";
        if (txtBtnBackStats) txtBtnBackStats.text = en ? "BACK" : "QUAY LẠI";
        if (txtBtnBackOptions) txtBtnBackOptions.text = en ? "BACK" : "QUAY LẠI";
        if (txtOptionsTitle) txtOptionsTitle.text = en ? "OPTIONS" : "TUỲ CHỌN";
        if (txtMusicLabel) txtMusicLabel.text = en ? "Music" : "Nhạc nền";
        if (txtSfxLabel) txtSfxLabel.text = en ? "Sound" : "Âm thanh";

        SetOptions(dropdownFirst, en
            ? new List<string> { "Player 1 starts", "Player 2 / Bot starts", "Random start" }
            : new List<string> { "Người chơi 1 đi trước", "Người chơi 2 / Máy đi trước", "Ngẫu nhiên" });

        var stones = new List<string>();
        foreach (int n in StoneChoices)
            stones.Add(n == 0 ? (en ? "Random stones" : "Số đá ngẫu nhiên") : (en ? $"{n} stones" : $"{n} viên đá"));
        SetOptions(dropdownStones, stones);
    }

    public void SetUndoText(bool en, int left)
    {
        if (txtBtnUndo) txtBtnUndo.text = (en ? "UNDO" : "HOÀN TÁC") + $" ({left})";
    }

    // ---------------------------------------------------------------- hiệu ứng thắng

    public void PlayConfetti(RectTransform area)
    {
        StopConfetti();
        if (area == null) return;
        StartCoroutine(ConfettiRoutine(area));
    }

    public void StopConfetti()
    {
        StopAllCoroutines();
        foreach (var c in confetti) if (c != null) Destroy(c);
        confetti.Clear();
    }

    IEnumerator ConfettiRoutine(RectTransform area)
    {
        Color[] palette =
        {
            new Color(0.95f, 0.78f, 0.25f), new Color(0.35f, 0.70f, 0.95f),
            new Color(0.70f, 0.40f, 0.90f), new Color(0.40f, 0.85f, 0.65f), new Color(0.95f, 0.55f, 0.30f)
        };
        const int count = 40;
        const float life = 4f;
        Rect r = area.rect;
        var pieces = new List<(RectTransform rt, float vy, float spin, float sway, float phase)>();

        for (int i = 0; i < count; i++)
        {
            var img = NewImage(area, "Confetti", palette[Random.Range(0, palette.Length)]);
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = Vector2.one * Random.Range(14f, 30f);
            rt.anchoredPosition = new Vector2(Random.Range(r.xMin, r.xMax), r.yMax + Random.Range(0f, r.height * 0.5f));
            confetti.Add(img.gameObject);
            pieces.Add((rt, Random.Range(260f, 520f), Random.Range(-240f, 240f), Random.Range(20f, 70f), Random.Range(0f, 6.28f)));
        }

        for (float t = 0f; t < life; t += Time.unscaledDeltaTime)
        {
            foreach (var p in pieces)
            {
                if (p.rt == null) continue;
                var pos = p.rt.anchoredPosition;
                pos.y -= p.vy * Time.unscaledDeltaTime;
                pos.x += Mathf.Sin(t * 3f + p.phase) * p.sway * Time.unscaledDeltaTime;
                p.rt.anchoredPosition = pos;
                p.rt.Rotate(0f, 0f, p.spin * Time.unscaledDeltaTime);
            }
            yield return null;
        }
        StopConfetti();
    }

    // ---------------------------------------------------------------- âm thanh bấm nút

    public void AttachClickSounds(Canvas canvas, AudioManager audio)
    {
        if (canvas == null || audio == null) return;
        foreach (var b in canvas.GetComponentsInChildren<Button>(true))
            b.onClick.AddListener(() => audio.Play(Sfx.Click));
        foreach (var d in canvas.GetComponentsInChildren<TMP_Dropdown>(true))
            d.onValueChanged.AddListener(_ => audio.Play(Sfx.Click));
    }
}
