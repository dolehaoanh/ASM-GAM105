using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    #region UI References
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI health_Text;
    [SerializeField] private TextMeshProUGUI atk_Text;
    [SerializeField] private TextMeshProUGUI def_Text;
    [SerializeField] private TextMeshProUGUI score_Text;
    [SerializeField] private TextMeshProUGUI speed_Text;
    [SerializeField] private TextMeshProUGUI sessionCoinsText; // NEW: Text for coins
    [SerializeField] private Image energyBar;

    [Header("Settings Panel")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private TextMeshProUGUI settingsHighScoreText;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Toggle sfxToggle;


    [Header("High Score Board")]
    [SerializeField] private GameObject highScore_Board_Panel;
    [SerializeField] private TextMeshProUGUI highScore__Board_Title;
    [SerializeField] private TextMeshProUGUI highScore__Board_Score;
    [SerializeField] private GameObject nameEntryPanel; // NEW: Panel for name input
    [SerializeField] private TMP_InputField nameInputField; // NEW: Input field for name
    [SerializeField] private Button submitNameButton; // NEW: Button to submit name
    [SerializeField] private GameObject scoreListPanel; // NEW: Panel that shows the list
    [SerializeField] private Transform scoreListContainer; // NEW: Parent for score entries
    [SerializeField] private GameObject scoreEntryPrefab; // NEW: Prefab for a single score line


    [Header("Stat Icons")]
    [SerializeField] private Image healthIcon;
    [SerializeField] private Image attackIcon;
    [SerializeField] private Image defenseIcon;
    [SerializeField] private Image speedIcon;
    [SerializeField] private Image scoreIcon;
    [SerializeField] private Image bowIcon;
    #endregion

    #region Private State
    private readonly float flashDuration = 0.2f;
    private readonly float flashAlpha = 0.3f;
    private Coroutine healthFlashRoutine;
    private Coroutine attackFlashRoutine;
    private Coroutine defenseFlashRoutine;
    private Coroutine speedFlashRoutine;
    private Coroutine scoreFlashRoutine;
    private readonly Dictionary<Image, float> originalAlphas = new Dictionary<Image, float>();
    #endregion

    #region Event Subscriptions
    // --- Dang ky lang nghe Events khi UIManager duoc kich hoat ---
    private void OnEnable()
    {
        // Dang ky lang nghe cac event tu GameManager
        GameManagerGam105.OnScoreChanged += UpdateScoreUI;
        // GameManagerGam105.OnHighScoreChanged += UpdateHighScoreUI; // REMOVED
        GameManagerGam105.OnPlayerDeath += ShowHighScoreBoard;
        GameManagerGam105.OnSessionCoinsChanged += UpdateSessionCoinsUI; // NEW: Subscribe to coin event
        GameManagerGam105.OnMusicVolumeChanged += UpdateVolumeSliderUI;
        if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.AddListener(OnMusicSliderChanged);

        // --- Lang nghe PlayerController ---
        PlayerController.OnHealthChanged += UpdateHealthUI;
        PlayerController.OnEnergyChanged += UpdateEnergyUI; // THEM DANG KY LANG NGHE ENERGY
        PlayerController.OnAttackChanged += UpdateAttackUI;
        PlayerController.OnDefenseChanged += UpdateDefenseUI;
        PlayerController.OnSpeedChanged += UpdateSpeedUI;

        // --- THEM DONG MOI ---
        // Lang nghe su kien doi vu khi
        WeaponSwitcher.OnWeaponSwitched += UpdateWeaponIcon;
    }

    // --- Huy dang ky de tranh memory leak khi UIManager bi huy ---
    private void OnDisable()
    {
        // Huy dang ky de tranh loi
        GameManagerGam105.OnScoreChanged -= UpdateScoreUI;
        // GameManagerGam105.OnHighScoreChanged -= UpdateHighScoreUI; // REMOVED
        GameManagerGam105.OnPlayerDeath -= ShowHighScoreBoard;
        GameManagerGam105.OnSessionCoinsChanged -= UpdateSessionCoinsUI; // NEW: Unsubscribe from coin event
        GameManagerGam105.OnMusicVolumeChanged -= UpdateVolumeSliderUI;
        if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.RemoveListener(OnMusicSliderChanged);

        // --- Huy lang nghe PlayerController ---
        PlayerController.OnHealthChanged -= UpdateHealthUI;
        PlayerController.OnEnergyChanged -= UpdateEnergyUI; // THEM HUY DANG KY
        PlayerController.OnAttackChanged -= UpdateAttackUI;
        PlayerController.OnDefenseChanged -= UpdateDefenseUI;
        PlayerController.OnSpeedChanged -= UpdateSpeedUI;

        // --- THEM DONG MOI ---
        // Huy lang nghe su kien doi vu khi
        WeaponSwitcher.OnWeaponSwitched -= UpdateWeaponIcon;
    }

    private void Start()
    {
        // --- An cac panel khi bat dau game ---
        if (highScore_Board_Panel != null) highScore_Board_Panel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        // --- FIX: Thiet lap trang thai ban dau cho icon vu khi ---
        // Dam bao icon cua Cung duoc an khi game bat dau
        UpdateWeaponIcon(false);

        // NEW: Add listener for submit button
        if (submitNameButton != null) submitNameButton.onClick.AddListener(OnSubmitName);
    }

    #region Event Handlers
    // --- NEW: Method to update the coin counter UI ---
    private void UpdateSessionCoinsUI(int count)
    {
        if (sessionCoinsText != null)
        {
            sessionCoinsText.text = count.ToString();
        }
    }

    // --- Phuong thuc moi de cap nhat UI Energy ---
    private void UpdateEnergyUI(float currentEnergy, float maxEnergy)
    {
        if (energyBar != null && maxEnergy > 0)
        {
            energyBar.fillAmount = currentEnergy / maxEnergy;
        }
    }

    // --- Phuong thuc moi de cap nhat UI Health ---
    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (health_Text != null)
        {
            // Hien thi mau duoi dang "100 / 100"
            health_Text.text = $"{Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(maxHealth)}";
            FlashIcon(healthIcon, ref healthFlashRoutine);
        }
    }

    // --- Phuong thuc duoc goi tu dong khi event OnScoreChanged duoc kich hoat ---
    private void UpdateScoreUI(int newScore)
    {
        if (score_Text != null)
        {
            score_Text.text = newScore.ToString("n0");
            FlashIcon(scoreIcon, ref scoreFlashRoutine);
        }
    }

    // --- Cac phuong thuc moi de cap nhat UI cua Player ---
    private void UpdateAttackUI(float newAttack)
    {
        if (atk_Text != null)
        {
            atk_Text.text = newAttack.ToString("F2"); // "F1" de hien thi 1 chu so thap phan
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

    // --- Phuong thuc nay co the dung de hien thi high score tren man hinh choi chinh ---
    // THIS METHOD IS NO LONGER USED FOR THE HIGH SCORE BOARD, BUT CAN BE KEPT FOR OTHER UI
    private void UpdateHighScoreUI(int newHighScore)
    {
        //Cap nhat text high score trong settings panel
        if (settingsHighScoreText != null)
        {
            settingsHighScoreText.text = "Current High Score: " + newHighScore.ToString("n0");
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

    private void UpdateSfxToggleUI(bool isMuted)
    {
        if (sfxToggle != null)
        {
            // Neu bi mute, toggle se o trang thai khong tick
            sfxToggle.isOn = !isMuted;
        }
    }

    // --- PHUONG THUC MOI CHO BOW ICON TREN UI ---
    private void UpdateWeaponIcon(bool isBowActive)
    {

        if (bowIcon != null)
        {
            // Dieu khien toan bo GameObject thay vi chi component Image
            // se hoat dong ngay ca khi object nay bi tat trong Editor.
            bowIcon.gameObject.SetActive(isBowActive);
        }
    }

    // --- Phuong thuc duoc goi tu dong khi event OnPlayerDeath duoc kich hoat ---
    private void ShowHighScoreBoard()
    {
        if (highScore_Board_Panel == null) return;
        
        highScore_Board_Panel.SetActive(true);
        
        // Always show the name input panel first
        nameEntryPanel.SetActive(true);
        scoreListPanel.SetActive(false); // Hide the list for now

        // Update the title and score display
        highScore__Board_Title.text = "Game Over";
        highScore__Board_Score.text = GameManagerGam105.Instance.Score.ToString("n0");
    }

    // --- NEW: Called by the submit button's OnClick event ---
    private void OnSubmitName()
    {
        string playerName = nameInputField.text;
        // Use a default name if the input is empty
        if (string.IsNullOrWhiteSpace(playerName))
        {
            playerName = "Player";
        }

        // Add the score to the manager
        GameManagerGam105.Instance.AddHighScore(playerName);
        
        // Hide the name input and show the populated score list
        nameEntryPanel.SetActive(false);
        PopulateHighScoreList();
    }

    // --- NEW: Populates the UI list with scores from the GameManager ---
    private void PopulateHighScoreList()
    {
        scoreListPanel.SetActive(true);

        // Clear any previous entries to prevent duplicates
        foreach (Transform child in scoreListContainer)
        {
            Destroy(child.gameObject);
        }

        var highScores = GameManagerGam105.Instance.HighScores;
        for (int i = 0; i < highScores.entries.Count; i++)
        {
            GameObject entryGO = Instantiate(scoreEntryPrefab, scoreListContainer);
            // Find the Text components in the prefab instance
            TMP_Text[] texts = entryGO.GetComponentsInChildren<TMP_Text>();
            // Assuming order in prefab: 0=Rank, 1=Name, 2=Score
            texts[0].text = $"{i + 1}.";
            texts[1].text = highScores.entries[i].name;
            texts[2].text = highScores.entries[i].score.ToString("n0");
        }
    }
    #endregion

    #region Public Methods for UI Buttons
    // --- Cac ham nay duoc goi tu cac nut UI (gan trong Inspector) ---
    public void Home_Button()
    {
        SceneManager.LoadScene(0);
    }

    public void Replay_Button()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OpenSettingsPanel()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }
    public void CloseSettingsPanel()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
    #endregion

    #region Icon Flashing Logic
    // --- Logic de lam nhap nhay icon khi chi so thay doi ---
    // (Luu y: Cac ham SetUI... ben duoi da khong con can thiet va co the xoa di)
    /*
    public void SetUIHealthText(string health) ...
    public void SetUIAtkDmgText(string atk) ...
    public void SetUIDefText(string def) ...
    public void SetUISpeedText(string speed) ...
    */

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
    
    // --- PHAI CO DONG NAY DE DONG REGION "EVENT SUBSCRIPTIONS" ---
    #endregion
}
