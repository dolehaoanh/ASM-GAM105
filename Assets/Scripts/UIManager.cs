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

    [Header("Settings Panel")]
    [SerializeField] private GameObject settingsPanel;

    [Header("High Score Board")]
    [SerializeField] private GameObject highScore_Board_Panel;
    [SerializeField] private TextMeshProUGUI highScore__Board_Title;
    [SerializeField] private TextMeshProUGUI highScore__Board_Score;

    [Header("Stat Icons")]
    [SerializeField] private Image healthIcon;
    [SerializeField] private Image attackIcon;
    [SerializeField] private Image defenseIcon;
    [SerializeField] private Image speedIcon;
    [SerializeField] private Image scoreIcon;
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
        GameManagerGAM105.OnScoreChanged += UpdateScoreUI;
        GameManagerGAM105.OnHighScoreChanged += UpdateHighScoreUI; // Su dung de cap nhat high score real-time neu can
        GameManagerGAM105.OnPlayerDeath += ShowGameOverScreen;
    }

    // --- Huy dang ky de tranh memory leak khi UIManager bi huy ---
    private void OnDisable()
    {
        GameManagerGAM105.OnScoreChanged -= UpdateScoreUI;
        GameManagerGAM105.OnHighScoreChanged -= UpdateHighScoreUI;
        GameManagerGAM105.OnPlayerDeath -= ShowGameOverScreen;
    }
    #endregion

    private void Start()
    {
        // --- An cac panel khi bat dau game ---
        if (highScore_Board_Panel != null) highScore_Board_Panel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    #region Event Handlers
    // --- Phuong thuc duoc goi tu dong khi event OnScoreChanged duoc kich hoat ---
    private void UpdateScoreUI(int newScore)
    {
        if (score_Text != null)
        {
            score_Text.text = newScore.ToString("n0");
            FlashIcon(scoreIcon, ref scoreFlashRoutine);
        }
    }

    // --- Phuong thuc nay co the dung de hien thi high score tren man hinh choi chinh ---
    private void UpdateHighScoreUI(int newHighScore)
    {
        // Ban co the them mot Text element de hien thi high score o day neu muon
        // Vi du: if (mainHighScoreText != null) mainHighScoreText.text = "Best: " + newHighScore.ToString("n0");
    }

    // --- Phuong thuc duoc goi tu dong khi event OnPlayerDeath duoc kich hoat ---
    private void ShowGameOverScreen()
    {
        if (highScore_Board_Panel != null)
        {
            highScore_Board_Panel.SetActive(true);
        }

        int finalScore = GameManagerGAM105.Instance.Score;
        int highScore = GameManagerGAM105.Instance.HighScore;

        if (highScore__Board_Score != null)
        {
            highScore__Board_Score.text = finalScore.ToString("n0");
        }

        if (highScore__Board_Title != null)
        {
            if (finalScore >= highScore && finalScore > 0)
            {
                highScore__Board_Title.text = "New High Score!";
            }
            else
            {
                highScore__Board_Title.text = "Your Score";
            }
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
    #endregion

    #region Icon Flashing Logic
    // --- Logic de lam nhap nhay icon khi chi so thay doi ---
    // (Luu y: Cac ham SetUI... ben duoi can duoc goi tu PlayerController)
    public void SetUIHealthText(string health)
    {
        health_Text.text = health;
        FlashIcon(healthIcon, ref healthFlashRoutine);
    }
    public void SetUIAtkDmgText(string atk)
    {
        atk_Text.text = atk;
        FlashIcon(attackIcon, ref attackFlashRoutine);
    }
    public void SetUIDefText(string def)
    {
        def_Text.text = def;
        FlashIcon(defenseIcon, ref defenseFlashRoutine);
    }
    public void SetUISpeedText(string speed)
    {
        speed_Text.text = speed;
        FlashIcon(speedIcon, ref speedFlashRoutine);
    }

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
