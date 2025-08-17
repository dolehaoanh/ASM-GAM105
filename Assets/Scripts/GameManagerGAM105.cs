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
        enemyKillCount++;
        OnScoreChanged?.Invoke(Score);

        HandlePlayerPowerUps();

        if (Score > HighScore)
        {
            HighScore = Score;
            OnHighScoreChanged?.Invoke(HighScore);
            SaveHighScore();
        }
    }

    private void HandlePlayerPowerUps()
    {
        // Logic tang tan cong
        if (enemyKillCount > 0 && enemyKillCount % killsForAtkUp == 0)
        {
            PlayerController.Instance?.IncreaseAttackByPercent(playerAtkIncreasePercent);
        }

        // Logic tang kich thuoc
        if (enemyKillCount > 0 && enemyKillCount % killsForSizeUp == 0 && !isPlayerDoubleSized)
        {
            StartCoroutine(PlayerSizeUpCoroutine());
        }
    }

    private IEnumerator PlayerSizeUpCoroutine()
    {
        isPlayerDoubleSized = true;
        PlayerController.Instance?.SetPlayerScale(2f);
        yield return new WaitForSeconds(playerSizeUpDuration);
        PlayerController.Instance?.SetPlayerScale(1f);
        isPlayerDoubleSized = false;
    }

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
//-------------------------------------------------------------------------------

// GAME MANAGER VANILLA

// using System.Collections;
// using UnityEngine;
// public class GameManagerGAM105 : MonoBehaviour
// {
//     public int GetScore() { return score; }
//     public static GameManagerGAM105 gm;
//     [Header("Audio")]
//     public AudioClip sadClip;
//     private AudioSource sfxAudioSource;
//     public AudioSource backgroundMusicSource;
//     [Header("Other fields")]
//     public UIManager ui;
//     public PlayerController player; // Reference den player controller
//     private int score;
//     private int highScore;
//     public int gameLevel = 1;



//     // CODE DANGER ZONE
//     [Header("DANGER ZONE - FIELDS")]
//     [SerializeField] private GameObject dangerWarningUIGameObject; // Keo tha tu Inspector
//     public AudioClip dangerWarningClip; // KEO AM THANH DANGER WARNING VAO DAY O INSPECTOR
//     private Coroutine warningRoutine; // De quan ly timer 


//     // Ham duoc goi tu DANGERZONE.cs
//     public void ShowDangerWarning()
//     {
//         //Neu warning dang hien thi --> dung no lai de reset timer ve 3sec
//         if (warningRoutine != null)
//         {
//             StopCoroutine(warningRoutine);
//         }
//         // Bat dau coroutine moi de hien thi warning trong 3 giay
//         warningRoutine = StartCoroutine(DangerWarningCoroutine());
//     }
//     private IEnumerator DangerWarningCoroutine()
//     {
//         // LOOP DANGER WARNING AUDIO FOR THE WHOLE COROUTINE DURATION:
//         // sfxAudioSource.PlayOneShot(dangerWarningClip); // Phat am thanh warning 1 lan duy nhat
//         sfxAudioSource.clip = dangerWarningClip;
//         sfxAudioSource.loop = true;
//         sfxAudioSource.Play();

//         float warningDuration = 3f;
//         float flashInterval = 0.2f; // Khoang thoi gian giua cac lan flash
//         float elapsedTime = 0f; // Thoi gian da troi qua

//         //dangerWarningUIGameObject.SetActive(true); // Hien thi warning UI (BACKUP CODE)

//         while (elapsedTime < warningDuration) // neu elapsedTime van chua >= warning Duration thi chay loop trong while
//         {
//             //CORE CODE: Lat trang thai active cua UI (neu dang an thi hien, dang hien thi an)
//             dangerWarningUIGameObject.SetActive(!dangerWarningUIGameObject.activeSelf);

//             //Doi het flash interval thi tiep tuc chay code
//             yield return new WaitForSeconds(flashInterval);
//             elapsedTime += flashInterval; // tang elapsedTime len cho den khi = warningDuration

//         }
//         dangerWarningUIGameObject.SetActive(false); // Dam bao tat warning UI khi ket thuc
//         sfxAudioSource.loop = false; // Tat loop am thanh khi ket thuoc Coroutine

//         /*
//         // ==== LOGIC DE TAT WARNING NGAY LAP TUC KHI ROI DANGERZONE ===
//         // 1. Uncomment:
//         public void HideDangerWarning()
//         {
//             // Dung ngay lap tuc coroutine dang chay
//             if (warningRoutine != null)
//             {
//                 StopCoroutine(warningRoutine)}
//                 warningRoutine = null; // Reset warningRoutine ve null de tranh loi
//             }
//             // Dam bao UI warning luon duoc tat khi ham nay chay
//             if (dangerWarningUIGameObject != null)
//             {
//                 dangerWarningUIGameObject.SetActive(false);
//             }
//         } 
//         // 2. Them ham nay. vao file DANGERZONE.cs de phat hien Player roi khoi Danger Zone
//         // private void OnTriggerExit2D(Collider2D other)
//         {
//             if (other.CompareTag("Player"))
//             {
//                 gm.HideDangerWarning();
//             }
//         }
//         */
//     }


//     //CODE PHONG TO NHAN VAT KHI GIET DUOC 3 ENEMIES
//     bool isDoubleSized = false;

//     private int enemyKillCount = 0; //bien de dem so luong enemy da giet
//     private void PlayerScaler() // Goi ham nay tronh AddScore()
//     {
//         enemyKillCount++;
//         if (enemyKillCount > 0 && enemyKillCount % 3 == 0 && isDoubleSized == false)
//         {
//             player.transform.localScale *= 2f;
//             isDoubleSized = true;
//             StartCoroutine(ResetPlayerSizeAfterDelay());
//         }
//     }

//     IEnumerator ResetPlayerSizeAfterDelay()
//     {
//         yield return new WaitForSeconds(5f); // Sau 5 giay, tra ve kich thuoc ban dau
//         player.transform.localScale = Vector3.one; // Reset ve kich thuoc goc (1,1,1)
//         isDoubleSized = false; // Reset trang thai double sized
//     }


//     // lastLevelScore la diem so cuoi cùng de kich hoat nang cap level
//     // dung trong demo code cua Thay Lap de minh hoa 
//     // neu game level tang them 1 khi score dat 100
//     // private int lastLevelScore = 0; // Track last score (last score da  trigger su kien level up)

//     private void Awake()
//     {

//         gm = this; // Initialize ra mot singleton instance, 'this' ko phai la class GameManagerGAM105
//                    //  ma la mot instance cua GameManagerGAM105
//                    //  (tuc doi tuong GameManagerGAM105 trong Scene)
//         score = 0; // Initialize score ban dau to zero

//         // Get AudioSource cua chinh Object dang chua script GameManagerGAM105
//         // VI AUDIO COMPONENT NAY CUA CHINH OBJECT NAY NEN PHAI GOI TRONG AWAKE() !
//         sfxAudioSource = GetComponent<AudioSource>();

//         gameLevel = 1;
//         Time.timeScale = 1f; // Dam bao time scale = normal (at start)
//     }
//     private void Start()
//     {
//         ui.SetUIScoreText(score.ToString());
//         highScore = PlayerPrefs.GetInt("HighScoreKey"); // Load high score ra tu PlayerPrefs
//         Debug.Log($"Highscore hien tai: {highScore}");

//         // Neu can: neu chua assigned thi auto-find background music
//         backgroundMusicSource = GameObject.Find("BackgroundMusic")?.GetComponent<AudioSource>();
//     }

//     public void UpdateHighScoreBoard()  // Thay ten cho PlayDie() vi ten nay dung muc dich ham hon
//     {
//         if (score > highScore)
//         {
//             highScore = score; // Update high score neu current score cao hon highscore
//             PlayerPrefs.SetInt("HighScoreKey", highScore); // Luu vao PlayerPrefs
//             ui.highScore__Board_Title.text = "New High Score!";
//         }
//         else
//         {
//             ui.highScore__Board_Title.text = "Game Over";
//         }
//         ui.highScore__Board_Score.text = score.ToString("n0"); // Format score voi dau phay (dau phan nghin)
//     }

//     // Play am thanh sad sound va dung/mute background music (goi trong PlayDie(){})
//     public void PlaySadSoundAndStopMusic()
//     {
//         if (backgroundMusicSource != null)
//         {
//             backgroundMusicSource.Stop();
//         }
//         if (sfxAudioSource != null && sadClip != null)
//         {
//             sfxAudioSource.PlayOneShot(sadClip);
//         }
//     }

//     private int killsForAtkUp = 2;
//     public void AddScore()
//     {
//         score++;
//         ui.SetUIScoreText(score.ToString("n0")); // Cap nhat UI voi score da format


//         //GOI HAM XU LY LOGIC TANG KICH THUOC PLAYER
//         PlayerScaler();

