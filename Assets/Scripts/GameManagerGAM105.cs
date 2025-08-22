using System.Collections;
using UnityEngine;

public class GameManagerGAM105 : MonoBehaviour
{
    #region Singleton
    // --- Mau Singleton ben vung ---
    private static GameManagerGAM105 _instance; // DOI TEN TU _gm THANH _instance
    public static GameManagerGAM105 Instance    // DOI TEN TU gm THANH Instance
    {
        get
        {
            if (_instance == null) _instance = FindAnyObjectByType<GameManagerGAM105>();
            return _instance;
        }
    }
    #endregion

    #region Events
    // --- He thong dieu khien bang event de giam su phu thuoc ---
    public static event System.Action<int> OnScoreChanged;
    public static event System.Action<int> OnHighScoreChanged;
    public static event System.Action OnPlayerDeath;
    public static event System.Action<bool> OnDangerZoneStatusChanged;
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
    [SerializeField] private int killsForSizeUp = 3;
    [SerializeField] private float playerSizeUpDuration = 5f;
    [SerializeField] private float dangerWarningDuration = 3f;
    [SerializeField] private float dangerFlashInterval = 0.2f;

    [Header("Debug & Cheats")]
    [Tooltip("If true, player bullets will instantly kill any enemy.")]
    public bool instantKillMode = false;
    #endregion

    #region Properties
    // --- Cac property public de kiem soat truy cap chi doc ---
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int GameLevel { get; private set; } = 1;
    #endregion

    #region Private State
    // --- Cac bien trang thai noi bo ---
    private const string HIGH_SCORE_KEY = "HighScore";
    // --- ADD THIS CONSTANT ---
    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private int enemyKillCount = 0;
    private bool isPlayerDoubleSized = false;
    private Coroutine warningRoutine;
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
        // --- Kich hoat event ban dau de dong bo UI ---
        OnScoreChanged?.Invoke(Score);
        OnHighScoreChanged?.Invoke(HighScore);
        // --- ADD THIS LINE ---
        // Phat tin hieu de slider cap nhat gia tri volume khi moi mo game
        if (backgroundMusicSource != null) OnMusicVolumeChanged?.Invoke(backgroundMusicSource.volume);
    }

    public void AddScore(int amount = 1)
    {
        Score += amount;
        OnScoreChanged?.Invoke(Score);

        if (Score > HighScore)
        {
            HighScore = Score;
            OnHighScoreChanged?.Invoke(HighScore);
            SaveHighScore();
        }
    }

    // --- PHUONG THUC DE XU LY KHI ENEMY BI GIET ---
    public void RegisterEnemyKill()
    {
        // Chi tang kill count va kiem tra power-up o day
        enemyKillCount++;
        HandlePlayerPowerUps();
    }

    private void HandlePlayerPowerUps()
    {
        // Logic tang tan cong
        if (enemyKillCount > 0 && enemyKillCount % killsForAtkUp == 0)
        {
            PlayerController.Instance?.IncreaseAttackByPercent(playerAtkIncreasePercent);
        }

        // Logic tang kich thuoc
        // if (enemyKillCount > 0 && enemyKillCount % killsForSizeUp == 0 && !isPlayerDoubleSized)
        // {
        //     StartCoroutine(PlayerSizeUpCoroutine());
        // }
        if (Input.GetKeyDown(KeyCode.Z) && !isPlayerDoubleSized)
        {
            //StartCoroutine(PlayerSizeUpCoroutine());
            PlayerController.Instance?.SetPlayerScale(2f);
            Debug.Log("Player size up!");
        }
        if (Input.GetKeyDown(KeyCode.Z) && isPlayerDoubleSized)
        {
            //StartCoroutine(PlayerSizeDownCoroutine());
            PlayerController.Instance?.SetPlayerScale(1f);

        }
    }

    // private IEnumerator PlayerSizeUpCoroutine()
    // {
    //     isPlayerDoubleSized = true;
    //     PlayerController.Instance?.SetPlayerScale(2f);
    //     // yield return new WaitForSeconds(playerSizeUpDuration);
    //     // PlayerController.Instance?.SetPlayerScale(1f);
    //     // isPlayerDoubleSized = false;
    // }

    // private IEnumerator PlayerSizeDownCoroutine()
    // {
    //     isPlayerDoubleSized = false;
    //     PlayerController.Instance?.SetPlayerScale(1f);
    //     // yield return new WaitForSeconds(playerSizeUpDuration);
    //     // PlayerController.Instance?.SetPlayerScale(2f);
    //     // isPlayerDoubleSized = true;
    // }

    public void HandlePlayerDeath()
    {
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
            PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, clampedVolume);
            PlayerPrefs.Save();
        }
    }

    #region Danger Zone
    public void ShowDangerWarning()
    {
        if (warningRoutine != null) StopCoroutine(warningRoutine);
        warningRoutine = StartCoroutine(DangerWarningCoroutine());
    }

    public void HideDangerWarning()
    {
        if (warningRoutine != null)
        {
            StopCoroutine(warningRoutine);
            warningRoutine = null;
        }
        if (dangerWarningUIGameObject != null) dangerWarningUIGameObject.SetActive(false);
        if (sfxAudioSource != null && sfxAudioSource.clip == dangerWarningClip) sfxAudioSource.Stop();
        OnDangerZoneStatusChanged?.Invoke(false);
    }

    private IEnumerator DangerWarningCoroutine()
    {
        OnDangerZoneStatusChanged?.Invoke(true);
        if (sfxAudioSource != null && dangerWarningClip != null)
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
    private void SaveHighScore()
    {
        PlayerPrefs.SetInt(HIGH_SCORE_KEY, HighScore);
        PlayerPrefs.Save();
    }

    private void LoadSavedData()
    {
        // Load High Score
        HighScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
        OnHighScoreChanged?.Invoke(HighScore);

        // --- ADD THIS LOGIC ---
        // Load Music Volume
        if (backgroundMusicSource != null)
        {
            // Load gia tri da luu, neu khong co thi mac dinh la 1 (max volume)
            backgroundMusicSource.volume = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 1f);
        }
    }

    private void OnApplicationQuit()
    {
        SaveHighScore();
    }
    #endregion
}