using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public enum GameMode { PvP, PvE }
// Giữ Hard = 1 để khớp với dữ liệu đã lưu từ phiên bản cũ.
public enum AIDifficulty { Easy = 0, Hard = 1, Medium = 2 }

public class GameManager : MonoBehaviour
{
    enum Side { Player1, Player2, Bot }

    const string KeyMode = "Save_Mode", KeyDiff = "Save_Diff", KeyMaxRule = "Save_MaxRule",
                 KeyHintUsed = "Save_HintUsed", KeyTurn = "Save_Turn", KeyStones = "Save_RemainingStones",
                 KeyLang = "Lang";
    const int MaxUndoUses = 3;

    [Header("1. GAME SETTINGS")]
    public int maxHintUses = 3;
    public Color activeHintColor = Color.green;

    [Header("2. UI PANELS")]
    public GameObject panelMainMenu;
    public GameObject panelSettings;
    public GameObject panelInGame;
    public GameObject panelEndGame;
    public GameObject panelPause;
    public GameObject panelTutorial;

    [Header("3. LOCALIZATION TEXTS")]
    public TextMeshProUGUI txtBtnPlay;
    public TextMeshProUGUI txtBtnContinue;
    public TextMeshProUGUI txtBtnTutorial;
    public TextMeshProUGUI txtBtnExit;
    public TextMeshProUGUI txtHeaderSetting;
    public TextMeshProUGUI txtBtnNewGame;
    public TMP_Dropdown dropdownDifficulty;
    public TextMeshProUGUI txtBtnConfirm;
    public TextMeshProUGUI txtBtnHint;
    public TextMeshProUGUI txtBtnPause;
    public TextMeshProUGUI txtStatus;
    public TextMeshProUGUI txtStonesLeft;      // (tuỳ chọn) hiển thị số đá còn lại
    public TextMeshProUGUI txtPauseHeader;
    public TextMeshProUGUI txtPauseInfo;
    public TextMeshProUGUI txtBtnResume;
    public TextMeshProUGUI txtBtnReNew;
    public TextMeshProUGUI txtBtnHome;
    public TextMeshProUGUI txtTutorialHeader;
    public TextMeshProUGUI txtTutorialContent;
    public TextMeshProUGUI txtBtnAccept;
    public TextMeshProUGUI txtResultHeader;
    public TextMeshProUGUI txtWinnerResult;
    public TextMeshProUGUI txtBtnReplay;
    public TextMeshProUGUI txtBtnExitEnd;

    [Header("4. OTHER UI")]
    public TMP_Dropdown dropdownMode;
    public TMP_Dropdown dropdownMaxTake;
    public Button btnConfirm;
    public Button btnHint;
    public Button btnContinue;
    public GameObject[] hintIcons;

    [Header("5. LOGIC REFERENCES")]
    public PileManager pileManager;

    // --- Variables ---
    private GameMode currentMode;
    private AIDifficulty currentDifficulty;
    private int maxSelection = 3;
    private int stonesSelectedCount = 0;
    private int hintUsedCount = 0;
    private int undoLeft = MaxUndoUses;
    private bool isPlayerTurn = true;
    private bool isGameOver = false;
    private bool isPaused = false;
    private bool isExploring = false;   // đang tự do ngắm cảnh bằng camera (phím Space)
    private bool inGame = false;        // đang ở màn hình chơi
    private bool botThinking = false;
    private bool wasSpawning = false;
    private bool isEnglish = true;
    private Side lastWinner;
    private Camera mainCam;

    private AudioManager audioManager;
    private ExtraUi ui;
    private GameStats stats;

    private readonly List<RuneClicker> currentSelectedStones = new List<RuneClicker>();
    private readonly List<RuneClicker> stoneBuffer = new List<RuneClicker>();
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
    // Đá bị lấy trong lượt gần nhất (người + máy), giữ lại để hoàn tác.
    private readonly List<RuneClicker> exchangeTaken = new List<RuneClicker>();
    private bool exchangeHasHuman;

    /// <summary>Đang ở chế độ ngắm cảnh (camera tự do, giao diện ẩn).</summary>
    public bool IsExploring => isExploring;

    /// <summary>Chỉ cho ngắm cảnh khi đang trong ván; không áp dụng ở menu hay màn kết thúc.</summary>
    public bool CanExplore => isExploring || (inGame && !isGameOver && !isPaused);

    public AudioManager Audio => audioManager;
    public ExtraUi Ui => ui;

    void Start()
    {
        audioManager = GetComponent<AudioManager>();
        if (audioManager == null) audioManager = gameObject.AddComponent<AudioManager>();
        stats = GameStats.Load();

        // Thêm mức Trung bình (scene gốc chỉ có Dễ và Khó)
        if (dropdownDifficulty != null && dropdownDifficulty.options.Count == 2)
            dropdownDifficulty.options.Insert(1, new TMP_Dropdown.OptionData("Medium"));

        ui = gameObject.AddComponent<ExtraUi>();
        ui.Build(this);
        WireExtraUi();

        isEnglish = PlayerPrefs.GetInt(KeyLang, 1) == 1;
        ShowPanel("Main");
        UpdateLanguageUI();
        CheckSavedGame();
        ui.AttachClickSounds(panelMainMenu.GetComponentInParent<Canvas>(), audioManager);
    }

    void WireExtraUi()
    {
        if (ui.btnStats != null) ui.btnStats.onClick.AddListener(OnClickStats);
        if (ui.btnOptions != null) ui.btnOptions.onClick.AddListener(OnClickOptions);
        if (ui.btnBackStats != null) ui.btnBackStats.onClick.AddListener(CloseOverlays);
        if (ui.btnBackOptions != null) ui.btnBackOptions.onClick.AddListener(CloseOverlays);
        if (ui.btnUndo != null) ui.btnUndo.onClick.AddListener(OnClickUndo);
        if (ui.sliderMusic != null)
        {
            ui.sliderMusic.SetValueWithoutNotify(audioManager.MusicVolume);
            ui.sliderMusic.onValueChanged.AddListener(audioManager.SetMusicVolume);
        }
        if (ui.sliderSfx != null)
        {
            ui.sliderSfx.SetValueWithoutNotify(audioManager.SfxVolume);
            ui.sliderSfx.onValueChanged.AddListener(audioManager.SetSfxVolume);
        }
    }

    void OnDisable()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (pileManager != null)
        {
            bool spawning = pileManager.IsSpawning;
            if (spawning) UpdateStonesLeftText();
            if (wasSpawning && !spawning) UpdateUI();   // sinh đá xong: mở lại nút Gợi ý
            wasSpawning = spawning;
        }

        if (Input.GetMouseButtonDown(0)) HandleStoneClick();
        if (Input.GetKeyDown(KeyCode.Escape)) HandleEscape();
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) EndTurn();
    }

    /// <summary>Esc: đóng cửa sổ phụ, thoát ngắm cảnh, hoặc tạm dừng / tiếp tục ván.</summary>
    public void HandleEscape()
    {
        if (IsOverlayOpen()) { CloseOverlays(); return; }
        if (isExploring) { SetExplorationMode(false); return; }
        if (inGame && !isGameOver) TogglePauseState();
    }

    bool IsOverlayOpen()
    {
        return (panelTutorial != null && panelTutorial.activeSelf) || (ui != null && ui.AnyOverlayOpen);
    }

    void CloseOverlays()
    {
        if (panelTutorial != null) panelTutorial.SetActive(false);
        if (ui != null) ui.CloseOverlays();
    }

    // Một nơi duy nhất bắt click lên đá (trước đây mỗi viên đá tự bắn tia riêng).
    void HandleStoneClick()
    {
        if (!CanPlayerAct()) return;
        RuneClicker stone = PickStoneAt(Input.mousePosition);
        if (stone != null) CheckStone(stone);
    }

    /// <summary>Viên đá nằm dưới điểm màn hình này, hoặc null nếu trúng giao diện / không có đá.</summary>
    public RuneClicker PickStoneAt(Vector2 screenPos)
    {
        if (IsOverUI(screenPos)) return null;

        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return null;

        Ray ray = mainCam.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit))
            return hit.collider.GetComponentInParent<RuneClicker>();
        return null;
    }

    // Chỉ tính là "trúng giao diện" khi có phần tử UI (GraphicRaycaster) dưới con trỏ.
    // Không dùng EventSystem.IsPointerOverGameObject(): camera có PhysicsRaycaster nên hàm đó
    // cũng trả về true khi con trỏ đang ở trên chính viên đá.
    bool IsOverUI(Vector2 screenPos)
    {
        if (EventSystem.current == null) return false;
        uiHits.Clear();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = screenPos }, uiHits);
        foreach (var r in uiHits)
            if (r.module is GraphicRaycaster) return true;
        return false;
    }

    bool CanPlayerAct()
    {
        if (!inGame || isGameOver || isPaused || isExploring || botThinking) return false;
        if (pileManager != null && pileManager.IsSpawning) return false;
        if (currentMode == GameMode.PvE && !isPlayerTurn) return false;
        return true;
    }

    // --- SAVE / LOAD SYSTEM ---
    void CheckSavedGame()
    {
        if (btnContinue != null)
        {
            btnContinue.gameObject.SetActive(PlayerPrefs.HasKey(KeyStones));
        }
    }

    static void DeleteSave()
    {
        PlayerPrefs.DeleteKey(KeyMode);
        PlayerPrefs.DeleteKey(KeyDiff);
        PlayerPrefs.DeleteKey(KeyMaxRule);
        PlayerPrefs.DeleteKey(KeyHintUsed);
        PlayerPrefs.DeleteKey(KeyTurn);
        PlayerPrefs.DeleteKey(KeyStones);
        PlayerPrefs.Save();
    }

    void SaveGame()
    {
        if (isGameOver) { DeleteSave(); return; }
        int remaining = pileManager != null ? pileManager.RemainingCount : 0;

        // Chỉ lưu khi còn đá; hết đá là việc của CheckWinCondition.
        if (remaining > 0)
        {
            PlayerPrefs.SetInt(KeyMode, (int)currentMode);
            PlayerPrefs.SetInt(KeyDiff, (int)currentDifficulty);
            PlayerPrefs.SetInt(KeyMaxRule, maxSelection);
            PlayerPrefs.SetInt(KeyHintUsed, hintUsedCount);
            PlayerPrefs.SetInt(KeyTurn, isPlayerTurn ? 1 : 0);
            PlayerPrefs.SetInt(KeyStones, remaining);
            PlayerPrefs.Save();
        }
    }

    public void OnClickContinue()
    {
        StopAllCoroutines();
        botThinking = false;
        ResetExchange();

        currentMode = (GameMode)PlayerPrefs.GetInt(KeyMode, 1);
        currentDifficulty = (AIDifficulty)PlayerPrefs.GetInt(KeyDiff, 1);
        maxSelection = PlayerPrefs.GetInt(KeyMaxRule, 3);
        hintUsedCount = PlayerPrefs.GetInt(KeyHintUsed, 0);
        isPlayerTurn = PlayerPrefs.GetInt(KeyTurn, 1) == 1;
        int remainingStones = PlayerPrefs.GetInt(KeyStones, 20);

        isGameOver = false; isPaused = false; isExploring = false;
        undoLeft = MaxUndoUses;
        Time.timeScale = 1f;
        ClearSelection();

        // Reset Hints Visual
        if (hintIcons != null)
        {
            for (int i = 0; i < hintIcons.Length; i++)
            {
                if (hintIcons[i] != null)
                {
                    hintIcons[i].SetActive(i >= hintUsedCount);
                    var img = hintIcons[i].GetComponent<Image>();
                    if (img) img.color = activeHintColor;
                }
            }
        }

        ShowPanel("Game");
        UpdateStatusText();
        if (pileManager != null) pileManager.LoadSavedGame(remainingStones);
        UpdateUI();

        // Ván được lưu đúng lúc đến lượt máy thì máy phải đi tiếp.
        if (currentMode == GameMode.PvE && !isPlayerTurn) StartCoroutine(BotTurnRoutine());
    }

    // --- EVENTS ---
    static AIDifficulty DifficultyFromIndex(int index)
    {
        switch (index)
        {
            case 0: return AIDifficulty.Easy;
            case 1: return AIDifficulty.Medium;
            default: return AIDifficulty.Hard;
        }
    }

    static double OptimalChance(AIDifficulty d)
    {
        switch (d)
        {
            case AIDifficulty.Easy: return 0.0;
            case AIDifficulty.Medium: return 0.6;
            default: return 1.0;
        }
    }

    public void OnClickStartNewGame()
    {
        StopAllCoroutines();
        botThinking = false;
        ResetExchange();

        currentMode = (dropdownMode.value == 0) ? GameMode.PvP : GameMode.PvE;
        currentDifficulty = DifficultyFromIndex(dropdownDifficulty.value);
        int idx = dropdownMaxTake.value;
        maxSelection = (idx == dropdownMaxTake.options.Count - 1) ? Random.Range(3, 6) : 3 + idx;

        hintUsedCount = 0;
        undoLeft = MaxUndoUses;
        ClearSelection();
        isGameOver = false; isPaused = false; isExploring = false;
        Time.timeScale = 1f;

        // Ai đi trước: 0 = người chơi 1, 1 = người chơi 2 / máy, 2 = ngẫu nhiên
        int first = ui != null && ui.dropdownFirst != null ? ui.dropdownFirst.value : 0;
        isPlayerTurn = first == 0 || (first == 2 && Random.value < 0.5f);

        DeleteSave(); // Xóa file save cũ (không đụng tới các thiết lập khác)

        if (hintIcons != null)
        {
            foreach (var icon in hintIcons)
            {
                if (icon != null)
                {
                    icon.SetActive(true);
                    var img = icon.GetComponent<Image>();
                    if (img) img.color = activeHintColor;
                }
            }
        }
        ShowPanel("Game"); UpdateLanguageUI();

        if (pileManager != null)
        {
            pileManager.StartNewGame(ChooseStartingCount());
            if (currentMode == GameMode.PvE && !isPlayerTurn) StartCoroutine(BotTurnRoutine());
        }
        UpdateUI();
    }

    int ChooseStartingCount()
    {
        int choice = ui != null && ui.dropdownStones != null ? ui.dropdownStones.value : 0;
        if (choice > 0 && choice < ExtraUi.StoneChoices.Length) return ExtraUi.StoneChoices[choice];

        int min = pileManager.minStones, max = pileManager.maxStones;
        if (currentMode == GameMode.PvE)
        {
            // Công bằng: người chơi luôn có cách thắng nếu chơi đúng.
            // Nếu máy đi trước thì người chơi là người đi sau: đặt máy vào thế thua.
            return NimRules.PickStartingCount(min, max, maxSelection, SharedRandom, firstMoverShouldWin: isPlayerTurn);
        }
        return Random.Range(min, max + 1);
    }

    public void OnClickReNew() { isPaused = false; panelPause.SetActive(false); Time.timeScale = 1; OnClickStartNewGame(); }

    public void OnClickBackToMenu()
    {
        StopAllCoroutines();     // máy đang "suy nghĩ" không được chạy tiếp ngầm sau menu
        botThinking = false;
        ClearSelection();
        ShowPanel("Main");
        isPaused = false; isExploring = false;
        Time.timeScale = 1;
        CheckSavedGame();
    }

    // --- GAMEPLAY ---
    public void CheckStone(RuneClicker stone)
    {
        if (stone == null || !CanPlayerAct()) return;

        if (stone.isSelected)
        {
            stone.ToggleSelect(); currentSelectedStones.Remove(stone); stonesSelectedCount--;
            audioManager.Play(Sfx.Deselect);
        }
        else if (stonesSelectedCount < maxSelection)
        {
            stone.ToggleSelect(); currentSelectedStones.Add(stone); stonesSelectedCount++;
            audioManager.Play(Sfx.Select);
        }
        UpdateUI();
    }

    // Nút CHỐT LƯỢT (hoặc phím Enter): chỉ người chơi đang có lượt mới được bấm.
    public void EndTurn()
    {
        if (!CanPlayerAct()) return;
        CommitTurn();
    }

    void CommitTurn()
    {
        if (isGameOver || isPaused || stonesSelectedCount == 0) return;

        // 1. Xác định người vừa đi TRƯỚC khi đổi lượt
        Side mover = isPlayerTurn ? Side.Player1 : (currentMode == GameMode.PvP ? Side.Player2 : Side.Bot);
        bool keepForUndo = currentMode == GameMode.PvE;

        // Người chơi đi nước mới: những viên đá của lượt trước không còn hoàn tác được nữa
        if (keepForUndo && mover != Side.Bot) { DestroyExchange(); exchangeHasHuman = true; }

        // 2. Lấy các viên đá đã chọn ra khỏi bàn (tan biến); đếm lại ngay là không còn tính chúng
        if (mover != Side.Bot) audioManager.Play(Sfx.Confirm);
        audioManager.Play(Sfx.Take);
        foreach (var s in currentSelectedStones)
        {
            if (s == null) continue;
            s.Take(destroyWhenDone: !keepForUndo);
            if (keepForUndo) exchangeTaken.Add(s);
        }
        ClearSelection();

        // 3. Hết đá: người vừa đi (lấy viên cuối) thắng
        if (CheckWinCondition(mover)) return;

        // 4. Đổi lượt và lưu
        isPlayerTurn = !isPlayerTurn;
        SaveGame();

        if (currentMode == GameMode.PvE && !isPlayerTurn)
            StartCoroutine(BotTurnRoutine());
        else
            UpdateStatusText();
        UpdateUI();
    }

    void ClearSelection()
    {
        currentSelectedStones.Clear();
        stonesSelectedCount = 0;
    }

    // --- HOÀN TÁC ---
    void DestroyExchange()
    {
        foreach (var s in exchangeTaken) if (s != null) Destroy(s.gameObject);
        exchangeTaken.Clear();
        exchangeHasHuman = false;
    }

    void ResetExchange()
    {
        // Đá đã ẩn thì PileManager sẽ dọn khi sinh ván mới; ở đây chỉ quên danh sách.
        exchangeTaken.Clear();
        exchangeHasHuman = false;
    }

    public bool CanUndo =>
        currentMode == GameMode.PvE && inGame && !isGameOver && !isPaused && !isExploring && !botThinking
        && isPlayerTurn && undoLeft > 0 && exchangeHasHuman && exchangeTaken.Count > 0
        && (pileManager == null || !pileManager.IsSpawning);

    public void OnClickUndo()
    {
        if (!CanUndo) return;

        foreach (var s in currentSelectedStones) if (s != null && s.isSelected) s.ToggleSelect();
        ClearSelection();

        foreach (var s in exchangeTaken) if (s != null) s.Restore();
        exchangeTaken.Clear();
        exchangeHasHuman = false;
        undoLeft--;
        isPlayerTurn = true;

        SaveGame();
        UpdateStatusText();
        UpdateUI();
        audioManager.Play(Sfx.Hint);
    }

    IEnumerator BotTurnRoutine()
    {
        botThinking = true;
        UpdateStatusText();
        UpdateUI();

        // Đợi đá sinh xong (ví dụ vừa bấm Tiếp tục) rồi mới tính nước đi
        while (pileManager != null && pileManager.IsSpawning) yield return null;

        yield return new WaitForSeconds(1.5f);

        pileManager.GetActiveStones(stoneBuffer);
        int total = stoneBuffer.Count;
        if (total == 0) { botThinking = false; yield break; }

        int take = NimRules.BotMove(total, maxSelection, OptimalChance(currentDifficulty), SharedRandom);

        // Chọn ngẫu nhiên các viên đá để lấy
        for (int i = 0; i < take; i++)
        {
            int j = Random.Range(i, total);
            (stoneBuffer[i], stoneBuffer[j]) = (stoneBuffer[j], stoneBuffer[i]);
        }

        ClearSelection();
        for (int i = 0; i < take; i++)
        {
            var s = stoneBuffer[i];
            if (s == null) continue;
            s.ToggleSelect();
            audioManager.Play(Sfx.Select);
            currentSelectedStones.Add(s);
            stonesSelectedCount++;
            yield return new WaitForSeconds(0.2f);
        }

        yield return new WaitForSeconds(0.5f);

        botThinking = false;
        CommitTurn();
    }

    static readonly System.Random SharedRandom = new System.Random();

    public void UseHint()
    {
        if (!CanPlayerAct() || currentMode != GameMode.PvE || hintUsedCount >= maxHintUses) return;

        if (hintIcons != null && hintUsedCount < hintIcons.Length)
        {
            GameObject currentIcon = hintIcons[hintUsedCount];
            if (currentIcon != null) StartCoroutine(BlinkAndDisable(currentIcon));
        }

        hintUsedCount++;
        audioManager.Play(Sfx.Hint);

        foreach (var s in currentSelectedStones)
        {
            if (s != null && s.isSelected) s.ToggleSelect();
        }
        ClearSelection();

        pileManager.GetActiveStones(stoneBuffer);
        int suggestAmount = NimRules.OptimalMove(stoneBuffer.Count, maxSelection);

        foreach (var stone in stoneBuffer)
        {
            if (stonesSelectedCount >= suggestAmount) break;
            if (!stone.isSelected)
            {
                stone.ToggleSelect();
                currentSelectedStones.Add(stone);
                stonesSelectedCount++;
            }
        }
        UpdateUI();
    }

    IEnumerator BlinkAndDisable(GameObject iconObj)
    {
        Image iconImg = iconObj.GetComponent<Image>();
        if (iconImg != null)
        {
            Color originalColor = activeHintColor;
            Color fadedColor = activeHintColor;
            fadedColor.a = 0.2f;

            for (int i = 0; i < 3; i++)
            {
                iconImg.color = fadedColor;
                yield return new WaitForSeconds(0.3f);
                iconImg.color = originalColor;
                yield return new WaitForSeconds(0.3f);
            }
        }
        iconObj.SetActive(false);
    }

    bool CheckWinCondition(Side mover)
    {
        int activeCount = pileManager != null ? pileManager.RemainingCount : 0;

        if (activeCount == 0)
        {
            isGameOver = true;
            isExploring = false;     // nếu đang ngắm cảnh thì thoát ra để thấy màn kết quả
            botThinking = false;
            lastWinner = mover;
            DeleteSave();
            RecordResult(mover);
            ShowPanel("End");
            RefreshWinnerText();
            PlayVictoryEffects(mover);
            return true;
        }
        return false;
    }

    void RecordResult(Side winner)
    {
        if (currentMode == GameMode.PvE) stats.RecordPve(currentDifficulty, winner == Side.Player1);
        else stats.RecordPvp(winner == Side.Player1);
        stats.Save();
    }

    void PlayVictoryEffects(Side winner)
    {
        bool playerWon = currentMode == GameMode.PvP || winner == Side.Player1;
        audioManager.Play(playerWon ? Sfx.Win : Sfx.Lose);
        if (!playerWon) return;
        if (ui != null && panelEndGame != null) ui.PlayConfetti((RectTransform)panelEndGame.transform);
        if (txtWinnerResult != null) StartCoroutine(PulseWinnerText());
    }

    IEnumerator PulseWinnerText()
    {
        var t = txtWinnerResult.transform;
        for (float time = 0f; time < 3f; time += Time.unscaledDeltaTime)
        {
            float s = 1f + 0.08f * Mathf.Sin(time * 6f);
            t.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    void RefreshWinnerText()
    {
        if (txtWinnerResult == null || !isGameOver) return;
        string name = SideName(lastWinner);
        txtWinnerResult.text = isEnglish ? $"{name} WINS!" : $"{name} CHIẾN THẮNG!";
    }

    string SideName(Side side)
    {
        switch (side)
        {
            case Side.Player1: return isEnglish ? "Player 1" : "Người chơi 1";
            case Side.Player2: return isEnglish ? "Player 2" : "Người chơi 2";
            default: return isEnglish ? "Bot" : "Máy";
        }
    }

    void ShowPanel(string name)
    {
        inGame = name == "Game";
        if (ui != null) ui.StopConfetti();
        if (txtWinnerResult != null) txtWinnerResult.transform.localScale = Vector3.one;
        if (panelMainMenu) panelMainMenu.SetActive(name == "Main");
        if (panelSettings) panelSettings.SetActive(name == "Settings");
        if (panelInGame) panelInGame.SetActive(name == "Game");
        if (panelEndGame) panelEndGame.SetActive(name == "End");
        if (panelPause) panelPause.SetActive(false);
        if (panelTutorial) panelTutorial.SetActive(false);
        if (ui != null) ui.CloseOverlays();
    }

    void UpdateStatusText()
    {
        if (botThinking)
        {
            UpdateGameStateUI(isEnglish ? "Bot is thinking..." : $"Máy ({DifficultyName(currentDifficulty)}) đang suy nghĩ...");
            return;
        }
        Side current = isPlayerTurn ? Side.Player1 : (currentMode == GameMode.PvP ? Side.Player2 : Side.Bot);
        string currentName = SideName(current);
        UpdateGameStateUI(isEnglish ? $"{currentName}'s Turn" : $"Lượt của {currentName}");
    }

    string DifficultyName(AIDifficulty d)
    {
        switch (d)
        {
            case AIDifficulty.Easy: return isEnglish ? "Easy" : "Dễ";
            case AIDifficulty.Medium: return isEnglish ? "Medium" : "Trung bình";
            default: return isEnglish ? "Hard" : "Khó";
        }
    }

    void UpdateGameStateUI(string content)
    {
        if (txtStatus != null) txtStatus.text = content;
    }

    void UpdateStonesLeftText()
    {
        if (txtStonesLeft == null || pileManager == null) return;
        int n = pileManager.RemainingCount;
        txtStonesLeft.text = isEnglish ? $"Stones left: {n}" : $"Còn lại: {n} viên";
    }

    // --- UI & EVENTS ---
    public void ToggleLanguage()
    {
        isEnglish = !isEnglish;
        PlayerPrefs.SetInt(KeyLang, isEnglish ? 1 : 0);
        PlayerPrefs.Save();
        UpdateLanguageUI();
    }
    public void OnClickPlayFromMenu() { ShowPanel("Settings"); OnModeChanged(); }
    public void OnClickTutorial() { panelTutorial.SetActive(true); }
    public void CloseTutorial() { panelTutorial.SetActive(false); }

    public void OnClickStats()
    {
        if (ui == null || ui.panelStats == null) return;
        RefreshStatsText();
        ui.panelStats.SetActive(true);
    }

    public void OnClickOptions()
    {
        if (ui == null || ui.panelOptions == null) return;
        ui.panelOptions.SetActive(true);
    }

    void RefreshStatsText()
    {
        if (ui == null || ui.txtStatsBody == null) return;
        string Row(string label, int w, int l) => isEnglish ? $"{label}: {w} won, {l} lost" : $"{label}: thắng {w}, thua {l}";
        string text = isEnglish
            ? "STATISTICS\n\nVS BOT\n" : "THỐNG KÊ\n\nĐẤU VỚI MÁY\n";
        text += Row(DifficultyName(AIDifficulty.Easy), stats.easyWins, stats.easyLosses) + "\n"
              + Row(DifficultyName(AIDifficulty.Medium), stats.mediumWins, stats.mediumLosses) + "\n"
              + Row(DifficultyName(AIDifficulty.Hard), stats.hardWins, stats.hardLosses) + "\n\n";
        text += isEnglish
            ? $"PVP\nPlayer 1: {stats.pvpPlayer1Wins} won, Player 2: {stats.pvpPlayer2Wins} won\n\nTotal games: {stats.TotalGames}"
            : $"HAI NGƯỜI\nNgười chơi 1: thắng {stats.pvpPlayer1Wins}, Người chơi 2: thắng {stats.pvpPlayer2Wins}\n\nTổng số ván: {stats.TotalGames}";
        ui.txtStatsBody.text = text;
    }

    public void OnModeChanged()
    {
        bool isPvE = dropdownMode.value == 1;
        if (dropdownDifficulty)
        {
            dropdownDifficulty.gameObject.SetActive(isPvE);
        }
    }

    public void OnClickExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void TogglePauseState()
    {
        if (isGameOver || !inGame || isExploring) return;
        isPaused = !isPaused;
        panelPause.SetActive(isPaused);
        Time.timeScale = isPaused ? 0 : 1;
        RefreshPauseInfo();
    }

    void RefreshPauseInfo()
    {
        if (!isPaused || txtPauseInfo == null) return;
        string modeStr = (currentMode == GameMode.PvP) ? "PvP" : "PvE";
        string diffStr = (currentMode == GameMode.PvE) ? DifficultyName(currentDifficulty) : "N/A";
        txtPauseInfo.text = isEnglish
            ? $"MODE: {modeStr}\nRULE: Max {maxSelection}\nDIFF: {diffStr}"
            : $"CHẾ ĐỘ: {modeStr}\nLUẬT: Max {maxSelection}\nĐỘ KHÓ: {diffStr}";
    }

    // Ngắm cảnh chỉ khoá thao tác của người chơi và ẩn giao diện;
    // KHÔNG tạm dừng ván, nên máy vẫn đi nốt nước của nó.
    public void SetExplorationMode(bool exploring)
    {
        if (exploring && !CanExplore) return;
        isExploring = exploring;
        if (panelInGame != null && inGame) panelInGame.SetActive(!exploring);
    }

    void UpdateLanguageUI()
    {
        if (txtBtnPlay) txtBtnPlay.text = isEnglish ? "NEW GAME" : "CHƠI MỚI";
        if (txtBtnContinue) txtBtnContinue.text = isEnglish ? "CONTINUE" : "TIẾP TỤC";
        if (txtBtnTutorial) txtBtnTutorial.text = "?";
        if (txtBtnExit) txtBtnExit.text = isEnglish ? "EXIT" : "THOÁT";

        if (txtHeaderSetting) txtHeaderSetting.text = isEnglish ? "SETTING" : "CÀI ĐẶT";
        if (txtBtnNewGame) txtBtnNewGame.text = isEnglish ? "START" : "BẮT ĐẦU";

        if (dropdownDifficulty && dropdownDifficulty.options.Count >= 3)
        {
            dropdownDifficulty.options[0].text = DifficultyName(AIDifficulty.Easy);
            dropdownDifficulty.options[1].text = DifficultyName(AIDifficulty.Medium);
            dropdownDifficulty.options[2].text = DifficultyName(AIDifficulty.Hard);
            dropdownDifficulty.RefreshShownValue();
        }
        if (dropdownMaxTake && dropdownMaxTake.options.Count > 0)
        {
            var last = dropdownMaxTake.options[dropdownMaxTake.options.Count - 1];
            last.text = isEnglish ? "Random" : "Ngẫu nhiên";
            dropdownMaxTake.RefreshShownValue();
        }
        if (ui != null) ui.ApplyLanguage(isEnglish);

        if (txtBtnConfirm) txtBtnConfirm.text = isEnglish ? "CONFIRM" : "CHỐT LƯỢT";
        if (txtBtnHint) txtBtnHint.text = isEnglish ? "HINT" : "GỢI Ý";
        if (txtBtnPause) txtBtnPause.text = isEnglish ? "PAUSE" : "DỪNG";

        UpdateStatusText();
        UpdateStonesLeftText();

        if (txtPauseHeader) txtPauseHeader.text = isEnglish ? "PAUSED" : "TẠM DỪNG";
        if (txtBtnResume) txtBtnResume.text = isEnglish ? "RESUME" : "TIẾP TỤC";
        if (txtBtnReNew) txtBtnReNew.text = isEnglish ? "RESTART" : "CHƠI LẠI";
        if (txtBtnHome) txtBtnHome.text = isEnglish ? "MENU" : "VỀ MENU";

        if (txtTutorialHeader) txtTutorialHeader.text = isEnglish ? "RULES" : "LUẬT CHƠI";
        if (txtBtnAccept) txtBtnAccept.text = isEnglish ? "GOT IT" : "ĐÃ HIỂU";

        if (txtTutorialContent)
        {
            if (isEnglish)
            {
                txtTutorialContent.text = "1. GOAL:\n" +
                    "Take the last stone to WIN.\n" +
                    "2. HOW TO PLAY:\n" +
                    " Take 1 to [Max] stones per turn.\n" +
                    " Press CONFIRM (or Enter) to end turn.\n" +
                    "3. NOTE:\n" +
                    $" Use HINT ({maxHintUses} times) and UNDO ({MaxUndoUses} times) vs Bot.\n" +
                    " SPACE: look around. F11: fullscreen. ESC: pause.";
            }
            else
            {
                txtTutorialContent.text = "1. MỤC TIÊU:\n" +
                    "Lấy viên đá cuối cùng để THẮNG.\n" +
                    "2. CÁCH CHƠI:\n" +
                    " Bốc từ 1 đến [Max] viên mỗi lượt.\n" +
                    " Nhấn CHỐT LƯỢT (hoặc Enter) để xác nhận.\n" +
                    "3. LƯU Ý:\n" +
                    $" Dùng GỢI Ý ({maxHintUses} lần) và HOÀN TÁC ({MaxUndoUses} lần) khi chơi với Máy.\n" +
                    " SPACE: nhìn quanh. F11: toàn màn hình. ESC: tạm dừng.";
            }
        }

        if (txtResultHeader) txtResultHeader.text = isEnglish ? "RESULT" : "KẾT QUẢ";
        if (txtBtnReplay) txtBtnReplay.text = isEnglish ? "REPLAY" : "CHƠI LẠI";
        if (txtBtnExitEnd) txtBtnExitEnd.text = isEnglish ? "EXIT" : "THOÁT";

        RefreshWinnerText();
        RefreshPauseInfo();
        if (ui != null)
        {
            ui.SetUndoText(isEnglish, undoLeft);
            if (ui.panelStats != null && ui.panelStats.activeSelf) RefreshStatsText();
        }
    }

    void UpdateUI()
    {
        UpdateStonesLeftText();

        if (btnConfirm != null)
        {
            btnConfirm.interactable = stonesSelectedCount > 0 && CanPlayerAct();
        }

        if (btnHint != null)
        {
            bool canUse = currentMode == GameMode.PvE && hintUsedCount < maxHintUses && CanPlayerAct();
            btnHint.gameObject.SetActive(currentMode == GameMode.PvE);
            btnHint.interactable = canUse;
        }

        if (ui != null && ui.btnUndo != null)
        {
            ui.btnUndo.gameObject.SetActive(currentMode == GameMode.PvE);
            ui.btnUndo.interactable = CanUndo;
            ui.SetUndoText(isEnglish, undoLeft);
        }

        if (hintIcons != null)
        {
            bool isPvE = currentMode == GameMode.PvE;
            foreach (var icon in hintIcons)
            {
                if (icon) icon.SetActive(isPvE && icon.activeSelf);
            }
        }
    }
}
