using System.Collections;
using UnityEngine;

public class GameManagerGam105 : MonoBehaviour
{
    #region Singleton
    // --- Mau Singleton ben vung ---
    private static GameManagerGam105 _instance; // DOI TEN TU _gm THANH _instance
    public static GameManagerGam105 Instance    // DOI TEN TU gm THANH Instance
    {
        get
        {
            if (_instance == null) _instance = FindAnyObjectByType<GameManagerGam105>();
            return _instance;
        }
    }
    #endregion

    #region Events
    // --- He thong dieu khien bang event de giam su phu thuoc ---
    public static event System.Action<int> OnScoreChanged;
    // public static event System.Action<int> OnHighScoreChanged; // REMOVED: No longer needed
    public static event System.Action OnPlayerDeath;
    public static event System.Action<bool> OnDangerZoneStatusChanged;
    public static event System.Action<int> OnSessionCoinsChanged; // NEW: Event for coin UI
    // --- ADD THIS EVENT ---
    public static event System.Action<float> OnMusicVolumeChanged;
    #endregion

    #region Inspector Fields
    // --- Cac truong private duoc serialize de dong goi tot hon ---
    [Header("Audio Clips")]
    [SerializeField] private AudioClip sadClip;
    [SerializeField] private AudioClip dangerWarningClip;

    [Header("Component References")]
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioSource backgroundMusicSource;
    [SerializeField] private GameObject dangerWarningUIGameObject;

    [Header("Game Balance & Settings")]
    [SerializeField] private int killsForAtkUp = 2;
    [SerializeField] private float playerAtkIncreasePercent = 1f;
    [SerializeField] private int killsForSizeUp = 33;
    [SerializeField] private float playerSizeUpDuration = 5f;
    [SerializeField] private float dangerWarningDuration = 3f;
    [SerializeField] private float dangerFlashInterval = 0.2f;

    [Header("Debug & Cheats")]
    [Tooltip("If true, player bullets will instantly kill any enemy.")]
    public bool instantKillMode;
    #endregion

    #region Public Properties
    // --- Cac property public de kiem soat truy cap chi doc ---
    public int Score { get; private set; }
    public HighScores HighScores { get; private set; } // MODIFIED: Was int HighScore
    public int SessionCoins { get; private set; } // NEW: Coins collected in this run
    public int TotalCoins { get; private set; }   // NEW: Total coins saved across all runs
    public int GameLevel { get; private set; } = 1;
    #endregion

    #region Private State
    // --- Cac bien trang thai noi bo ---
    private const string HighScoreKey = "HighScores_JSON"; // MODIFIED: Key name for JSON data
    private const string TotalCoinsKey = "TotalCoins"; // NEW: Key for saving coins
    // --- ADD THIS CONSTANT ---
    private const string MusicVolumeKey = "MusicVolume";
    private int _enemyKillCount;
    private bool _isPlayerDoubleSized;
    private Coroutine _warningRoutine;
    #endregion

    private void Awake()
    {
        // --- Thuc thi Singleton ---
        if (_instance != null && _instance != this) // Su dung _instance
        {
            Destroy(gameObject);
            return;
        }
        _instance = this; // Su dung _instance

        // --- Khoi tao ---
        Time.timeScale = 1f;
        if (sfxAudioSource == null) sfxAudioSource = GetComponent<AudioSource>();
        LoadSavedData();
    }

    private void Start()
    {
        LoadSavedData();
        // Reset session-specific stats
        Score = 0;
        SessionCoins = 0;
        _enemyKillCount = 0;

        // Update UI for the start of the game
        OnScoreChanged?.Invoke(Score);
        OnSessionCoinsChanged?.Invoke(SessionCoins);

        if (backgroundMusicSource != null) OnMusicVolumeChanged?.Invoke(backgroundMusicSource.volume);
    }

    public void AddScore(int amount = 1)
    {
        Score += amount;
        OnScoreChanged?.Invoke(Score);
    }

    // --- NEW: Method to add a new high score entry ---
    public void AddHighScore(string playerName)
    {
        HighScores.entries.Add(new HighScoreEntry { name = playerName, score = Score });
        // Sort the list so the highest scores are first
        HighScores.entries.Sort((a, b) => b.score.CompareTo(a.score));

        // Optional: Keep only the top 10 scores
        if (HighScores.entries.Count > 10)
        {
            HighScores.entries.RemoveRange(10, HighScores.entries.Count - 10);
        }

        SaveData(); // Save after adding the new score
    }

    // --- NEW: Method to handle collecting a coin ---
    public void AddCoin(int amount = 1)
    {
        SessionCoins += amount;
        OnSessionCoinsChanged?.Invoke(SessionCoins);
    }

    // --- PHUONG THUC DE XU LY KHI ENEMY BI GIET ---
    public void RegisterEnemyKill()
    {
        // Chi tang kill count va kiem tra power-up o day
        _enemyKillCount++;
        HandlePlayerPowerUps();
    }

    private void HandlePlayerPowerUps()
    {
        // Logic tang tan cong
        if (_enemyKillCount > 0 && _enemyKillCount % killsForAtkUp == 0)
        {
            PlayerController.Instance?.IncreaseAttackByPercent(playerAtkIncreasePercent);
        }

        // Logic tang kich thuoc
        if (_enemyKillCount > 0 && _enemyKillCount % killsForSizeUp == 0 && !_isPlayerDoubleSized)
        {
             StartCoroutine(PlayerSizeUpCoroutine());
        }
        if (Input.GetKeyDown(KeyCode.Z) && !_isPlayerDoubleSized)
        {
            //StartCoroutine(PlayerSizeUpCoroutine());
            PlayerController.Instance?.SetPlayerScale(2f);
            Debug.Log("Player size up!");
        }
        if (Input.GetKeyDown(KeyCode.Z) && _isPlayerDoubleSized)
        {
            StartCoroutine(PlayerSizeDownCoroutine());
            PlayerController.Instance?.SetPlayerScale(1f);

        }
    }

    private IEnumerator PlayerSizeUpCoroutine()
    {
        _isPlayerDoubleSized = true;
        PlayerController.Instance?.SetPlayerScale(2f);
        yield return new WaitForSeconds(playerSizeUpDuration);
        PlayerController.Instance?.SetPlayerScale(1f);
        _isPlayerDoubleSized = false;
    }

    private IEnumerator PlayerSizeDownCoroutine()
    {
        _isPlayerDoubleSized = false;
        PlayerController.Instance?.SetPlayerScale(1f);
        yield return new WaitForSeconds(playerSizeUpDuration);
        PlayerController.Instance?.SetPlayerScale(2f);
        _isPlayerDoubleSized = true;
    }

    public void HandlePlayerDeath()
    {
        // Add session coins to total and save
        TotalCoins += SessionCoins;
        SaveData();

        if (backgroundMusicSource != null) backgroundMusicSource.Stop();
        if (sfxAudioSource != null && sadClip != null) sfxAudioSource.PlayOneShot(sadClip);

        OnPlayerDeath?.Invoke();
    }

    // --- ADD THIS NEW METHOD ---
    public void SetMusicVolume(float volume)
    {
        if (backgroundMusicSource != null)
        {
            // Dam bao gia tri volume luon nam trong khoang 0 va 1
            float clampedVolume = Mathf.Clamp(volume, 0f, 1f);
            backgroundMusicSource.volume = clampedVolume;
            PlayerPrefs.SetFloat(MusicVolumeKey, clampedVolume);
            PlayerPrefs.Save();
        }
    }

    #region Danger Zone
    public void ShowDangerWarning()
    {
        if (_warningRoutine != null) StopCoroutine(_warningRoutine);
        _warningRoutine = StartCoroutine(DangerWarningCoroutine());
    }

    private void HideDangerWarning()
    {
        if (_warningRoutine != null)
        {
            StopCoroutine(_warningRoutine);
            _warningRoutine = null;
        }
        if (dangerWarningUIGameObject != null) dangerWarningUIGameObject.SetActive(false);
        if (sfxAudioSource != null && sfxAudioSource.clip == dangerWarningClip) sfxAudioSource.Stop();
        OnDangerZoneStatusChanged?.Invoke(false);
    }

    private IEnumerator DangerWarningCoroutine()
    {
        OnDangerZoneStatusChanged?.Invoke(true);
        if (sfxAudioSource && dangerWarningClip)
        {
            sfxAudioSource.clip = dangerWarningClip;
            sfxAudioSource.loop = true;
            sfxAudioSource.Play();
        }

        float elapsedTime = 0f;
        while (elapsedTime < dangerWarningDuration)
        {
            dangerWarningUIGameObject.SetActive(!dangerWarningUIGameObject.activeSelf);
            yield return new WaitForSeconds(dangerFlashInterval);
            elapsedTime += dangerFlashInterval;
        }
        HideDangerWarning();
    }
    #endregion

    #region Data Persistence
    // REMOVED SaveHighScore()

    // --- MODIFIED: Centralized save method ---
    private void SaveData()
    {
        // Save High Scores as a JSON string
        string highScoreJson = JsonUtility.ToJson(HighScores);
        PlayerPrefs.SetString(HighScoreKey, highScoreJson);

        // Save Coins
        PlayerPrefs.SetInt(TotalCoinsKey, TotalCoins);
        PlayerPrefs.Save();
        Debug.Log($"Data Saved! High Scores and Coins updated.");
    }

    private void LoadSavedData()
    {
        // Load High Scores from JSON
        string highScoreJson = PlayerPrefs.GetString(HighScoreKey, "{}");
        HighScores = JsonUtility.FromJson<HighScores>(highScoreJson);
        // If loading fails or it's the first time, create a new empty list
        if (HighScores == null || HighScores.entries == null)
        {
            HighScores = new HighScores();
        }

        // Load Total Coins
        TotalCoins = PlayerPrefs.GetInt(TotalCoinsKey, 0);
        Debug.Log($"Data Loaded! Total Coins: {TotalCoins}");

        // --- ADD THIS LOGIC ---
        // Load Music Volume
        if (backgroundMusicSource != null)
        {
            // Load gia tri da luu, neu khong co thi mac dinh la 1 (max volume)
            backgroundMusicSource.volume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        }
    }

    private void OnApplicationQuit()
    {
        // Save on quit as a fallback
        TotalCoins += SessionCoins;
        SaveData();
    }
    #endregion
}