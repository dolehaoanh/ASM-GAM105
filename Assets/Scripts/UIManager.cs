using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro; // De su dung TextMeshPro

public class UIManager : MonoBehaviour
{
    #region Khai bao cac bien UI
    [Header("Attack UI")]
    public TMP_Text atk_Text;
    public Image attackIcon;
    [Header("Timer UI")] public TMP_Text timerText;

    [Header("Defense UI")]
    public TMP_Text def_Text;
    public Image defenseIcon;

    [Header("Soeed UI")]
    public TMP_Text speed_Text;
    public Image speedIcon;

    [Header("Weapon UI")]
    public Image bowIcon; // Icon cung
    public Image swordIcon; // Icon kiem (Neu can)

    [Header("Volume Settings")]
    [Tooltip("Slider dieu chinh am luong nhac nen")]
    public Slider musicVolumeSlider;
    [Tooltip("Toggle de tat/bat am thanh SFX")]
    public Toggle sfxToggle;

    [Header("Settings Panel")]
    public GameObject settingsPanel;
    [Tooltip("Text hien thi High Score trong Settings Panel")]
    public TMP_Text settingsHighScoreText;

    [Header("Variables")]
    private Dictionary<Image, float> originalAlphas = new Dictionary<Image, float>();
    private float flashDuration = 0.5f; // Thoi gian cua moi lan nhap nhay
    private float flashAlpha = 0.3f;   // Do vu mo khi nhap nhay

    // Coroutine references de tranh conflict khi flash lien tuc
    private Coroutine attackFlashRoutine;
    private Coroutine defenseFlashRoutine;
    private Coroutine speedFlashRoutine;

    // --- NEW: High Score Board UI ---
    [Header("High Score Board UI")]
    [Tooltip("Panel chua toan bo bang xep hang")]
    public GameObject highScore_Board_Panel;
    
    [Tooltip("Panel nhap ten nguoi choi")]
    public GameObject nameEntryPanel;
    [Tooltip("Input Field de nhap ten")]
    public TMP_InputField nameInputField;
    [Tooltip("Button xac nhan ten")]
    public Button submitNameButton;

    [Tooltip("Panel hien thi danh sach diem")]
    public GameObject scoreListPanel;
    [Tooltip("Container (Content) de chua cac dong diem")]
    public Transform scoreListContainer;
    [Tooltip("Prefab cua mot dong diem (gom Rank, Name, Score texts)")]
    public GameObject scoreEntryPrefab;

    [Tooltip("Text tieu de cua bang (vi du: Game Over / High Score)")]
    public TMP_Text highScore__Board_Title;
    [Tooltip("Text hien thi diem so hien tai cua nguoi choi")]
    public TMP_Text highScore__Board_Score;

    #endregion

    #region Unity Callbacks: Start, OnEnable, OnDisable
    
    void Awake()
    {
        // Luu lai alpha ban dau cua cac icon neu can
        if (attackIcon != null) originalAlphas[attackIcon] = attackIcon.color.a;
        if (defenseIcon != null) originalAlphas[defenseIcon] = defenseIcon.color.a;
        if (speedIcon != null) originalAlphas[speedIcon] = speedIcon.color.a;
    }

    void Start()
    {
        // Setup listener cho Volume Slider
        if (musicVolumeSlider != null)
        {
            // Set gia tri ban dau tu GameManager
            if (GameManagerGam105.Instance != null)
            {
                musicVolumeSlider.value = GameManagerGam105.Instance.musicVolume;
            }

            musicVolumeSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }

        // Setup listener cho SFX Toggle
        if (sfxToggle != null)
        {
            // sfxToggle.onValueChanged.AddListener(OnSfxToggleChanged);
        }

        // --- NEW: Setup listeners cho High Score UI ---
        if (submitNameButton != null)
        {
            submitNameButton.onClick.AddListener(OnSubmitName);
            submitNameButton.interactable = false; // Disable cho den khi nhap ten
        }

        if (nameInputField != null)
        {
            nameInputField.onValueChanged.AddListener(OnNameInputValueChanged);
            nameInputField.onSubmit.AddListener(OnNameSubmit); // Cho phep an Enter de submit
        }
        
    }

    void OnEnable()
    {
        // Dang ky lang nghe cac su kien tu Game Manager hoac PlayerController
        // (Gia su ban co EventManager hoac Action delegates trong PlayerController)
        // Vi du: PlayerController.OnAttackChanged += UpdateAttackUI;
        PlayerController.OnAttackChanged += UpdateAttackUI;
        // Gia su ban them OnDefenseChanged va OnSpeedChanged vao PlayerController/Stats
        PlayerController.OnDefenseChanged += UpdateDefenseUI; // Can implement event nay
        PlayerController.OnSpeedChanged += UpdateSpeedUI;     // Can implement event nay
        
        GameManagerGam105.OnMusicVolumeChanged += UpdateVolumeSliderUI;
        // GameManagerGam105.OnSfxMutedChanged += UpdateSfxToggleUI;

        // --- DANG KY EVENT SWITCH VU KHI ---
        // FIX: Find WeaponSwitcher instance dynamically
        WeaponSwitcher ws = FindObjectOfType<WeaponSwitcher>();
        if (ws != null)
        {
            ws.OnWeaponSwitched += UpdateWeaponIcon;
        }

        // --- DANG KY EVENT CHET DE HIEN BANG DIEM ---
        GameManagerGam105.OnPlayerDeath += ShowHighScoreBoard;
        GameManagerGam105.OnTimeChanged += UpdateTimerUI;
    }

    void OnDisable()
    {
        PlayerController.OnAttackChanged -= UpdateAttackUI;
        PlayerController.OnDefenseChanged -= UpdateDefenseUI;
        PlayerController.OnSpeedChanged -= UpdateSpeedUI;
        
        GameManagerGam105.OnMusicVolumeChanged -= UpdateVolumeSliderUI;
        // GameManagerGam105.OnSfxMutedChanged -= UpdateSfxToggleUI;

        // --- HUY DANG KY EVENT SWITCH VU KHI ---
        WeaponSwitcher ws = FindObjectOfType<WeaponSwitcher>();
        if (ws != null)
        {
            ws.OnWeaponSwitched -= UpdateWeaponIcon;
        }
        
        GameManagerGam105.OnPlayerDeath -= ShowHighScoreBoard;
        GameManagerGam105.OnTimeChanged -= UpdateTimerUI;
    }
    #endregion

    #region Private Methods xu ly UI updates
    private void UpdateAttackUI(float newAttack)
    {
        if (atk_Text != null)
        {
            atk_Text.text = newAttack.ToString("F2"); // "F2" de hien thi 2 chu so thap phan
            FlashIcon(attackIcon, ref attackFlashRoutine);
        }
    }

    private void UpdateDefenseUI(float newDefense)
    {
        if (def_Text != null)
        {
            def_Text.text = newDefense.ToString("F2");
            FlashIcon(defenseIcon, ref defenseFlashRoutine);
        }
    }

    private void UpdateSpeedUI(float newSpeed)
    {
        if (speed_Text != null)
        {
            speed_Text.text = newSpeed.ToString("F2");
            FlashIcon(speedIcon, ref speedFlashRoutine);
        }
    }

    // Duoc goi khi slider thay doi gia tri
    private void OnMusicSliderChanged(float value)
    {
        GameManagerGam105.Instance?.SetMusicVolume(value);
    }

    // Duoc goi khi game manager phat tin hieu volume da thay doi (de dong bo UI)
    private void UpdateVolumeSliderUI(float volume)
    {
        if (musicVolumeSlider != null)
        {
            // Gan gia tri cho slider ma khong kich hoat lai event onValueChanged
            musicVolumeSlider.SetValueWithoutNotify(volume);
        }
    }

    private void UpdateSfxToggleUI(bool isMuted) // Tạm thời chưa dùng vì khi kích hoạt thì Unity sập (crash)
    {
        if (sfxToggle != null)
        {
            // Neu bi mute, toggle se o trang thai khong tick
            sfxToggle.isOn = !isMuted;
        }
    }

    // PHUONG THUC CHO BOW ICON TREN UI
    private void UpdateWeaponIcon(bool isBowActive)
    {

        if (bowIcon != null)
        {
            // Dieu khien toan bo GameObject thay vi chi component Image
            // se hoat dong ngay ca khi object nay bi tat trong Editor.
            bowIcon.gameObject.SetActive(isBowActive);
        }
    }

    // Phuong thuc duoc goi tu dong khi event OnPlayerDeath duoc kich hoat
    private void ShowHighScoreBoard()
    {
        if (highScore_Board_Panel == null) return;

        // An Minimap
        GameObject minimapBorder = GameObject.Find("MinimapBorder");
        if (minimapBorder != null)
        {
            minimapBorder.SetActive(false);
        }
        
        highScore_Board_Panel.SetActive(true);

        // Luôn hiển thị bảng nhập tên trước
        nameEntryPanel.SetActive(true);
        scoreListPanel.SetActive(false); // Tạm ẩn danh sách điểm ban đầu

        // Cập nhật tiêu đề và hiển thị điểm số
        highScore__Board_Title.text = "Game Over";
        highScore__Board_Score.text = GameManagerGam105.Instance.Score.ToString("n0");

        // Reset va disable nut submit
        if (submitNameButton != null)
        {
            submitNameButton.interactable = false;
        }
        if (nameInputField != null)
        {
            nameInputField.text = "";
        }
    }

    // Được gọi bởi nút "Submit" trong bảng nhập tên
    private void OnSubmitName()
    {
        string playerName = nameInputField.text;
        // Ngăn không cho gửi nếu tên trống hoặc chỉ là khoảng trắng
        if (string.IsNullOrWhiteSpace(playerName))
        {
            return;
        }

        // Thêm điểm số vào phần quản lý điểm
        GameManagerGam105.Instance.AddHighScore(playerName);

        // Ẩn bảng nhập tên và hiển thị danh sách điểm đã được điền
        nameEntryPanel.SetActive(false);
        PopulateHighScoreList();
    }

    // Điền nội dung cho danh sách điểm từ GameManager
    private void PopulateHighScoreList()
    {
        scoreListPanel.SetActive(true);

        // Can chinh lai VerticalLayoutGroup neu can
        VerticalLayoutGroup vlg = scoreListContainer.GetComponent<VerticalLayoutGroup>();
        if (vlg != null)
        {
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.spacing = 10f;
        }

        // Dọn dẹp mục nhập nào trước đó (nếu có) để tránh trùng lặp
        foreach (Transform child in scoreListContainer)
        {
            Destroy(child.gameObject);
        }

        var highScores = GameManagerGam105.Instance.HighScores;
        for (int i = 0; i < highScores.entries.Count; i++)
        {
            GameObject entryGO = Instantiate(scoreEntryPrefab, scoreListContainer);
            // Tìm thành phần Text trong prefab
            TMP_Text[] texts = entryGO.GetComponentsInChildren<TMP_Text>();
            // Thứ tự mặc nhiên của prefab: 0=Rank, 1=Name, 2=Score
            texts[0].text = $"{i + 1}.";
            texts[1].text = highScores.entries[i].name;
            texts[2].text = highScores.entries[i].score.ToString("n0");
        }
    }

    // Duoc goi khi gia tri cua name input field thay doi
    private void OnNameInputValueChanged(string newName)
    {
        if (submitNameButton != null)
        {
            submitNameButton.interactable = !string.IsNullOrWhiteSpace(newName);
        }
    }

    private void OnNameSubmit(string name)
    {
        if (submitNameButton != null && submitNameButton.interactable)
        {
            OnSubmitName();
        }
    }
    #endregion

    #region Cac Public Methods cho UI Buttons
    // --- Cac ham nay duoc goi tu cac nut UI (gan trong Inspector) ---
    public void Home_Button()
    {
        SceneManager.LoadScene(0);
    }

    public void Replay_Button()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void HideScoreListPanel() // Ham de an panel danh sach diem khi ấn nút 'OK'
{
    if (scoreListPanel != null)
    {
        scoreListPanel.SetActive(false);
    }
}

    public void OpenSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);

            // --- NEW: Cập nhật high score khi mở panel ---
            UpdateSettingsHighScore();
            Time.timeScale = 0;
        }
    }
    
    public void CloseSettingsPanel()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        Time.timeScale = 1;
    }

    // --- Phương thức riêng để cập nhật high score trong Settings ---
    private void UpdateSettingsHighScore()
    {
        if (settingsHighScoreText != null && GameManagerGam105.Instance != null)
        {
            // Lấy điểm cao nhất từ danh sách high scores
            var highScores = GameManagerGam105.Instance.HighScores;

            if (highScores != null && highScores.entries.Count > 0)
            {
                // Điểm cao nhất sẽ là entry đầu tiên (vì đã được sắp xếp)
                int highestScore = highScores.entries[0].score;
                settingsHighScoreText.text = $"{highestScore:n0}";
            }
            else
            {
                // Nếu chưa có điểm nào
                settingsHighScoreText.text = "0";
            }
        }
    }
    
    public void QuitToHomeMenu_Button()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Home");
    }
    #endregion

    #region Logic lam nhap nhay icon
    // Logic de lam nhap nhay icon khi chi so thay doi
    private void FlashIcon(Image icon, ref Coroutine routine)
    {
        if (icon == null) return;
        if (!originalAlphas.ContainsKey(icon)) originalAlphas[icon] = icon.color.a;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FlashCoroutine(icon));
    }

    private IEnumerator FlashCoroutine(Image icon)
    {
        float originalAlpha = originalAlphas.ContainsKey(icon) ? originalAlphas[icon] : 1f;
        Color c = icon.color;
        for (int i = 0; i < 2; i++)
        {
            icon.color = new Color(c.r, c.g, c.b, flashAlpha);
            yield return new WaitForSeconds(flashDuration);
            icon.color = new Color(c.r, c.g, c.b, originalAlpha);
            yield return new WaitForSeconds(flashDuration);
        }
    }
    #endregion

    private void UpdateTimerUI(float timeRemaining)
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60F);
            int seconds = Mathf.FloorToInt(timeRemaining % 60F);
            timerText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
        }
    }
}
