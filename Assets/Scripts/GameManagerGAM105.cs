using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro; // Them de tham chieu den TextMeshPro

public class GameManagerGam105 : MonoBehaviour
{
    #region Singleton
    public static GameManagerGam105 Instance { get; private set; }
    #endregion

    #region Events
    // HỆ THỐNG EVENTS ĐỂ GIẢM SỰ PHỤ THUỘC GIỮA CÁC CLASS
    public static event System.Action<int> OnScoreChanged;
    // public static event System.Action<int> OnHighScoreChanged; // BỎ, tạm thời ko cần
    public static event System.Action OnPlayerDeath;
    public static event System.Action<bool> OnDangerZoneStatusChanged;
    public static event System.Action<int> OnSessionCoinsChanged; // Event cho coin UI
    public static event System.Action<float> OnMusicVolumeChanged;
    public static event System.Action<float> OnTimeChanged; // Event cho dong ho dem nguoc
    #endregion

    #region Inspector Fields
    // Serialize các trường private de dong goi tot hon
    [Header("Audio Clips")]
    [SerializeField] private AudioClip sadClip;
    [SerializeField] private AudioClip dangerWarningClip;

    [Header("Component References")]
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioSource backgroundMusicSource;
    [SerializeField] private GameObject dangerWarningUIGameObject;
    [SerializeField] private TextMeshProUGUI dangerWarningText; // Tham chieu den TextMeshPro

    [Header("Game Timer")]
    [SerializeField] private float gameDuration = 180f; // 3 phut

    [Header("Game Balance & Settings")]
    [SerializeField] private int killsForAtkUp = 2;
    [SerializeField] private float playerAtkIncreasePercent = 1f;
    [Tooltip("Moi khi giet quai, fire rate se duoc nhan voi gia tri nay (vi du: 0.999). Gia tri cang nho, toc do ban tang cang nhanh.")]
    [SerializeField] private float fireRateMultiplierPerKill = 0.98f;
    // [SerializeField] private int killsForSizeUp = 33;
    [SerializeField] private float playerSizeUpDuration = 5f;
    // [SerializeField] private int killsForHealZone = 6;
    [SerializeField] private GameObject healZonePrefab;
    [SerializeField] private float dangerWarningDuration = 3f;
    [SerializeField] private float dangerFlashInterval = 0.2f;

    [Header("Debug & Cheats")]
    [Tooltip("If true, player bullets sẽ kill enemy ngay lập tức")]
    public bool instantKillMode;
    #endregion

    #region Public Properties
    // Các property chỉ đọc từ bên ngoài 
    public int Score { get; private set; }
    public HighScores HighScores { get; private set; }
    public int SessionCoins { get; private set; }
    public int TotalCoins { get; private set; }
    public int GameLevel { get; private set; } = 1;
    public float TimeRemaining { get; private set; }
    #endregion

    #region Private State
    private const string MusicVolumeKey = "MusicVolume"; // Giữ lại cho cài đặt âm lượng
    private int _enemyKillCount;
    private bool _isPlayerDoubleSized;
    private Coroutine _warningRoutine;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Time.timeScale = 1f;
        if (sfxAudioSource == null) sfxAudioSource = GetComponent<AudioSource>();
        LoadSavedData();
    }

    private void Start()
    {
        LoadSavedData(); // Tải dữ liệu khi game bắt đầu
        // Reset các chỉ số của màn chơi hiện tại
        Score = 0;
        SessionCoins = 0;
        _enemyKillCount = 0;
        TimeRemaining = gameDuration;

        // Cập nhật UI cho đầu game
        OnScoreChanged?.Invoke(Score);
        OnSessionCoinsChanged?.Invoke(SessionCoins);
        OnTimeChanged?.Invoke(TimeRemaining);

        if (backgroundMusicSource != null) OnMusicVolumeChanged?.Invoke(backgroundMusicSource.volume);
    }

    private void Update()
    {
        if (TimeRemaining > 0)
        {
            TimeRemaining -= Time.deltaTime;
            OnTimeChanged?.Invoke(TimeRemaining);
        }
        else
        {
            TimeRemaining = 0;
            // Them logic khi het gio o day (vi du: ket thuc game)
        }
    }

    private void OnApplicationQuit()
    {
        // Lưu game khi thoát
        TotalCoins += SessionCoins; // Cộng nốt số xu của màn chơi hiện tại
        SaveData();
    }
    #endregion

    #region Game Logic
    public void AddScore(int amount = 1)
    {
        Score += amount;
        OnScoreChanged?.Invoke(Score);
    }

    // --- Method de them entry moi vao highscore ---
    public void AddHighScore(string playerName)
    {
        HighScores.entries.Add(new HighScoreEntry { name = playerName, score = Score });
        // Sap xep danh sach de danh sach diem cao nhat o tren dau
        HighScores.entries.Sort((a, b) => b.score.CompareTo(a.score));

        // Chi giu lai top 10 diem cao nhat
        if (HighScores.entries.Count > 10)
        {
            HighScores.entries.RemoveRange(10, HighScores.entries.Count - 10);
        }

        SaveData(); // Luu data sau khi them highscore moi
    }

    public void AddCoin(int amount = 1)
    {
        SessionCoins += amount;
        OnSessionCoinsChanged?.Invoke(SessionCoins);
    }

    public void RegisterEnemyKill() // Gọi khi kẻ thù bị tiêu diệt
    {
        // Chi tang kill count va kiem tra power-up o day
        _enemyKillCount++;
        HandlePlayerPowerUps();
    }

    private void HandlePlayerPowerUps()
    {
        // Logic tang toc do ban (moi khi giet quai)
        PlayerController.Instance?.ApplyFireRateMultiplier(fireRateMultiplierPerKill);

        // Logic tang tan cong
        if (_enemyKillCount > 0 && _enemyKillCount % killsForAtkUp == 0)
        {
            PlayerController.Instance?.IncreaseAttackByPercent(playerAtkIncreasePercent);
        }

        // Logic spawn Heal Zone
        /* TAT TAM THOI
        if (_enemyKillCount > 0 && _enemyKillCount % killsForHealZone == 0)
        {
            if (healZonePrefab != null && PlayerController.Instance != null)
            {
                Instantiate(healZonePrefab, PlayerController.Instance.transform.position, Quaternion.identity);
            }
        }
        */

        // Logic tang kich thuoc
        /* TAT TAM THOI
        if (_enemyKillCount > 0 && _enemyKillCount % killsForSizeUp == 0 && !_isPlayerDoubleSized)
        {
             StartCoroutine(PlayerSizeUpCoroutine());
        }
        */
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
        // Cộng xu của màn chơi vào tổng và lưu game
        TotalCoins += SessionCoins;
        SaveData();

        if (backgroundMusicSource != null) backgroundMusicSource.Stop();
        if (sfxAudioSource != null && sadClip != null) sfxAudioSource.PlayOneShot(sadClip);

        OnPlayerDeath?.Invoke();
    }

    public float musicVolume { get { return backgroundMusicSource != null ? backgroundMusicSource.volume : 1f; } } public void SetMusicVolume(float volume)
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

    // Phuong thuc de hien thi thoi gian con lai trong vung nguy hiem
    public void ShowDangerTimer(float timeRemaining)
    {
        // 1. flash text va chay am thanh warning neu chua chay, de dam bao hieu ung flash text va am thanh tiep tuc trong khi dem nguoc
        if (_warningRoutine == null)
        {
            _warningRoutine = StartCoroutine(DangerFlashLoop());
        }

        // 2. Cap nhat text voi format $"! DANGER {timeRemaining:F2} !"
        if (dangerWarningUIGameObject != null) 
        {
            // Dam bao co text component
            if (dangerWarningText == null)
                dangerWarningText = dangerWarningUIGameObject.GetComponentInChildren<TextMeshProUGUI>();

            if (dangerWarningText != null)
            {
                // Kiem tra xem font da duoc gan chuwa de tranh warning "Can't Generate Mesh"
                if (dangerWarningText.font == null)
                {
                    // Thu load font mang dinh neu chua co font nao dc gan
                    TMP_FontAsset defaultFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
                    if (defaultFont != null)
                    {
                        dangerWarningText.font = defaultFont;
                    }
                }

                // Format: ! DANGER 3.00 !
                dangerWarningText.text = $"! DANGER {timeRemaining:F2} !";
            }
        }
    }

    // Coroutine moi de nhap nhay lien tuc (vong lap vo han cho den khi bi dung boi HideDangerWarning)
    private IEnumerator DangerFlashLoop()
    {
        OnDangerZoneStatusChanged?.Invoke(true);

        // Phat am thanh (Lap vo han)
        if (sfxAudioSource && dangerWarningClip)
        {
            // Chi chay neu chua phat am thanh hoac clip hien tai khong phai la dangerWarningClip
            if (!sfxAudioSource.isPlaying || sfxAudioSource.clip != dangerWarningClip)
            {
                sfxAudioSource.clip = dangerWarningClip;
                sfxAudioSource.loop = true;
                sfxAudioSource.Play();
            }
        }

        // Vong lap hieu ung nhap nhay
        while (true)
        {
            if (dangerWarningUIGameObject != null)
                dangerWarningUIGameObject.SetActive(!dangerWarningUIGameObject.activeSelf);
            
            yield return new WaitForSeconds(dangerFlashInterval);
        }
    }

    public void HideDangerWarning()
    {
        if (_warningRoutine != null)
        {
            StopCoroutine(_warningRoutine);
            _warningRoutine = null;
        }
        if (dangerWarningUIGameObject != null) dangerWarningUIGameObject.SetActive(false);
        if (sfxAudioSource != null && sfxAudioSource.clip == dangerWarningClip) sfxAudioSource.Stop();
        
        // Reset text
        if (dangerWarningText != null) dangerWarningText.text = "!!! DANGER !!!";
        
        OnDangerZoneStatusChanged?.Invoke(false);
    }

    private IEnumerator DangerWarningCoroutine()
    {
        OnDangerZoneStatusChanged?.Invoke(true);
        // Reset text ve mac dinh de phong truong hop flashing con dang hoat dong
        if (dangerWarningText != null) dangerWarningText.text = "!!! DANGER !!!";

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

    #region Data Persistence (MODIFIED)

    private void SaveData()
    {
        if (StoreManager.Instance != null)
        {
            // Yêu cầu StoreManager lưu trạng thái game hiện tại vào file
            StoreManager.Instance.SaveToFile();
        }
        else
        {
            Debug.LogError("Không tìm thấy StoreManager để lưu game!");
        }
    }

    private void LoadSavedData()
    {
        if (StoreManager.Instance != null)
        {
            // Lấy dữ liệu đã được StoreManager tải sẵn
            GameData data = StoreManager.Instance.gameData;
            TotalCoins = data.totalCoins;
            HighScores = data.highScores;

            Debug.Log($"Dữ liệu được tải từ StoreManager. Tổng xu: {TotalCoins}");
        }
        else
        {
            Debug.LogError("Không tìm thấy StoreManager để tải game! Dữ liệu sẽ không được tải.");
            // Khởi tạo giá trị mặc định nếu không có StoreManager
            TotalCoins = 0;
            HighScores = new HighScores();
        }

        // Logic tải âm lượng vẫn lưu vào PlayerPrefs vì là cài đặt của người dùng, không phải dữ liệu game
        if (backgroundMusicSource != null)
        {
            if (PlayerPrefs.HasKey(MusicVolumeKey))
            {
                backgroundMusicSource.volume = PlayerPrefs.GetFloat(MusicVolumeKey);
            }
        }
    }
    #endregion
    #endregion
}