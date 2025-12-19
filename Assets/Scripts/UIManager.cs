using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    #region Cac Serialized Fields
    [Header("Cac thanh phan UI")]
    [SerializeField] private TextMeshProUGUI health_Text;
    [SerializeField] private TextMeshProUGUI atk_Text;
    [SerializeField] private TextMeshProUGUI def_Text;
    [SerializeField] private TextMeshProUGUI score_Text;
    [SerializeField] private TextMeshProUGUI speed_Text;
    [SerializeField] private TextMeshProUGUI sessionCoinsText; // Text để hiển thị số coin trong phiên chơi hiện tại
    [SerializeField] private TextMeshProUGUI countdownText; // Text cho dong ho dem nguoc
    [SerializeField] private Image energyBar;
    [SerializeField] private Image healthBar;

    [Header("Bang Tuy Chinh")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private TextMeshProUGUI settingsHighScoreText;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Toggle sfxToggle;


    [Header("Bang High Score")]
    [SerializeField] private GameObject highScore_Board_Panel;
    [SerializeField] private TextMeshProUGUI highScore__Board_Title;
    [SerializeField] private TextMeshProUGUI highScore__Board_Score;
    [SerializeField] private GameObject nameEntryPanel; // Panel để nhập tên
    [SerializeField] private TMP_InputField nameInputField; // Input field để nhập tên
    [SerializeField] private Button submitNameButton;
    [SerializeField] private GameObject scoreListPanel; // Panel hiển thị danh sách điểm
    [SerializeField] private Transform scoreListContainer; // Parent cho các mục điểm
    [SerializeField] private GameObject scoreEntryPrefab; // Prefab cho một dòng điểm


    [Header("Cac Icon cho Stats")]
    [SerializeField] private Image healthIcon;
    [SerializeField] private Image attackIcon;
    [SerializeField] private Image defenseIcon;
    [SerializeField] private Image speedIcon;
    [SerializeField] private Image scoreIcon;
    [SerializeField] private Image bowIcon;
    #endregion

    #region Cac Private State
    private readonly float flashDuration = 0.2f;
    private readonly float flashAlpha = 0.3f;
    private Coroutine healthFlashRoutine;
    private Coroutine attackFlashRoutine;
    private Coroutine defenseFlashRoutine;
    private Coroutine speedFlashRoutine;
    private Coroutine scoreFlashRoutine;
    private readonly Dictionary<Image, float> originalAlphas = new Dictionary<Image, float>();
    #endregion

    #region Cac Event Subscriptions
    // Dang ky lang nghe Events khi UIManager duoc kich hoat
    private void OnEnable()
    {
        // Dang ky de listen to cac event tu GameManager
        GameManagerGam105.OnScoreChanged += UpdateScoreUI;
        // GameManagerGam105.OnHighScoreChanged += UpdateHighScoreUI; // TẠM BỎ
        GameManagerGam105.OnPlayerDeath += ShowHighScoreBoard;
        GameManagerGam105.OnSessionCoinsChanged += UpdateSessionCoinsUI; // 'Subscribe' toi coin event
        GameManagerGam105.OnMusicVolumeChanged += UpdateVolumeSliderUI;
        GameManagerGam105.OnTimeChanged += UpdateCountdownUI; // Dang ky lang nghe su kien thoi gian
        if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        if (nameInputField != null)
        {
            nameInputField.onValueChanged.AddListener(OnNameInputValueChanged);
            nameInputField.onSubmit.AddListener(OnNameSubmit);
        }

        // Listen to PlayerController
        PlayerController.OnHealthChanged += UpdateHealthUI;
        PlayerController.OnEnergyChanged += UpdateEnergyUI; // THEM DANG KY LANG NGHE ENERGY
        PlayerController.OnAttackChanged += UpdateAttackUI;
        PlayerController.OnDefenseChanged += UpdateDefenseUI;
        PlayerController.OnSpeedChanged += UpdateSpeedUI;

        // Lang nghe su kien doi vu khi
        WeaponSwitcher.OnWeaponSwitched += UpdateWeaponIcon;
    }

    // Huy dang ky de tranh memory leak khi UIManager bi huy
    private void OnDisable()
    {
        // Huy dang ky de tranh loi
        GameManagerGam105.OnScoreChanged -= UpdateScoreUI;
        // GameManagerGam105.OnHighScoreChanged -= UpdateHighScoreUI; // TẠM BỎ
        GameManagerGam105.OnPlayerDeath -= ShowHighScoreBoard;
        GameManagerGam105.OnSessionCoinsChanged -= UpdateSessionCoinsUI; // 'Unsubscribe' khỏi coin event
        GameManagerGam105.OnMusicVolumeChanged -= UpdateVolumeSliderUI;
        GameManagerGam105.OnTimeChanged -= UpdateCountdownUI; // Huy dang ky
        if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.RemoveListener(OnMusicSliderChanged);
        if (nameInputField != null)
        {
            nameInputField.onValueChanged.RemoveListener(OnNameInputValueChanged);
            nameInputField.onSubmit.RemoveListener(OnNameSubmit);
        }

        // Huy lang nghe PlayerController
        PlayerController.OnHealthChanged -= UpdateHealthUI;
        PlayerController.OnEnergyChanged -= UpdateEnergyUI; // THEM HUY DANG KY
        PlayerController.OnAttackChanged -= UpdateAttackUI;
        PlayerController.OnDefenseChanged -= UpdateDefenseUI;
        PlayerController.OnSpeedChanged -= UpdateSpeedUI;

        // Huy lang nghe su kien doi vu khi
        WeaponSwitcher.OnWeaponSwitched -= UpdateWeaponIcon;
    }

    private void Start()
    {
        //An cac panel khi bat dau game
        if (highScore_Board_Panel != null) highScore_Board_Panel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        // FIX: Thiet lap trang thai ban dau cho icon vu khi
        // Dam bao icon cua Cung (Bow) duoc an khi game bat dau
        UpdateWeaponIcon(false);

        // Thêm listener cho nút submit
        if (submitNameButton != null)
        {
            submitNameButton.onClick.AddListener(OnSubmitName);
            // Ban dau tat nut
            submitNameButton.interactable = false;
        }
    }

    private void Update()
    {
        // Kiểm tra nếu phím Escape được nhấn
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Nếu settings panel tồn tại, đảo ngược trạng thái active của nó
            if (settingsPanel != null)
            {
                bool isPanelOpening = !settingsPanel.activeSelf; // Giải thích cách hoạt động của dòng code này: nó kiểm tra trạng thái hiện tại của settingsPanel và lưu trạng thái ngược lại vào biến isPanelOpening. Nếu settingsPanel đang đóng (activeSelf là false), thì isPanelOpening sẽ là true, nghĩa là panel sẽ được mở. Ngược lại, nếu settingsPanel đang mở (activeSelf là true), thì isPanelOpening sẽ là false, nghĩa là panel sẽ được đóng.
                settingsPanel.SetActive(isPanelOpening);
                Time.timeScale = isPanelOpening ? 0 : 1;
            }
        }
    }
    #endregion

    #region Cac Event Handlers
    // Phuong thuc moi de cap nhat dong ho
    private void UpdateCountdownUI(float timeRemaining)
    {
        if (countdownText != null)
        {
            if (timeRemaining < 0) timeRemaining = 0;

            // Dinh dang thoi gian thanh "phut:giay"
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            countdownText.text = $"{minutes:00}:{seconds:00}";
        }
    }

    // Method để update coin counter UI
    private void UpdateSessionCoinsUI(int count)
    {
        if (sessionCoinsText != null)
        {
            sessionCoinsText.text = count.ToString();
        }
    }

    // Phuong thuc de cap nhat UI Energy
    private void UpdateEnergyUI(float currentEnergy, float maxEnergy)
    {
        if (energyBar != null && maxEnergy > 0)
        {
            energyBar.fillAmount = currentEnergy / maxEnergy;
        }
    }
    // Phuong thuc de cap nhat UI Health
    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (health_Text != null)
        {
            // Hiển thị máu dưới dạng "100 / 100"
            // health_Text.text = $"{Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(maxHealth)}";
            FlashIcon(healthIcon, ref healthFlashRoutine);
            // Câp nhật thanh máu thay vì hiện số
            if (healthBar != null && maxHealth > 0)
            {
                healthBar.fillAmount = currentHealth / maxHealth;
            }
        }
    }

    // Phuong thuc duoc goi tu dong khi event OnScoreChanged duoc kich hoat
    private void UpdateScoreUI(int newScore)
    {
        if (score_Text != null)
        {
            score_Text.text = newScore.ToString("n0");
            FlashIcon(scoreIcon, ref scoreFlashRoutine);
        }
    }

    // Cac phuong thuc moi de cap nhat UI cua Player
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
}
