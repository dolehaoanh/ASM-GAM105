using System.Collections;
using UnityEngine;
public class GameManagerGAM105 : MonoBehaviour
{
    public int GetScore() { return score; }
    public static GameManagerGAM105 gm;
    [Header("Audio")]
    public AudioClip sadClip;
    private AudioSource sfxAudioSource;
    public AudioSource backgroundMusicSource;
    [Header("Other fields")]
    public UIManager ui;
    public PlayerController player; // Reference den player controller
    private int score;
    private int highScore;
    public int gameLevel = 1;



    // CODE DANGER ZONE
    [Header("DANGER ZONE - FIELDS")]
    [SerializeField] private GameObject dangerWarningUIGameObject; // Keo tha tu Inspector
    public AudioClip dangerWarningClip; // KEO AM THANH DANGER WARNING VAO DAY O INSPECTOR
    private Coroutine warningRoutine; // De quan ly timer 


    // Ham duoc goi tu DANGERZONE.cs
    public void ShowDangerWarning()
    {
        //Neu warning dang hien thi --> dung no lai de reset timer ve 3sec
        if (warningRoutine != null)
        {
            StopCoroutine(warningRoutine);
        }
        // Bat dau coroutine moi de hien thi warning trong 3 giay
        warningRoutine = StartCoroutine(DangerWarningCoroutine());
    }
    private IEnumerator DangerWarningCoroutine()
    {
        // LOOP DANGER WARNING AUDIO FOR THE WHOLE COROUTINE DURATION:
        // sfxAudioSource.PlayOneShot(dangerWarningClip); // Phat am thanh warning 1 lan duy nhat
        sfxAudioSource.clip = dangerWarningClip;
        sfxAudioSource.loop = true;
        sfxAudioSource.Play();

        float warningDuration = 3f;
        float flashInterval = 0.2f; // Khoang thoi gian giua cac lan flash
        float elapsedTime = 0f; // Thoi gian da troi qua

        //dangerWarningUIGameObject.SetActive(true); // Hien thi warning UI (BACKUP CODE)

        while (elapsedTime < warningDuration) // neu elapsedTime van chua >= warning Duration thi chay loop trong while
        {
            //CORE CODE: Lat trang thai active cua UI (neu dang an thi hien, dang hien thi an)
            dangerWarningUIGameObject.SetActive(!dangerWarningUIGameObject.activeSelf);

            //Doi het flash interval thi tiep tuc chay code
            yield return new WaitForSeconds(flashInterval);
            elapsedTime += flashInterval; // tang elapsedTime len cho den khi = warningDuration

        }
        dangerWarningUIGameObject.SetActive(false); // Dam bao tat warning UI khi ket thuc
        sfxAudioSource.loop = false; // Tat loop am thanh khi ket thuoc Coroutine

        /*
        // ==== LOGIC DE TAT WARNING NGAY LAP TUC KHI ROI DANGERZONE ===
        // 1. Uncomment:
        public void HideDangerWarning()
        {
            // Dung ngay lap tuc coroutine dang chay
            if (warningRoutine != null)
            {
                StopCoroutine(warningRoutine)}
                warningRoutine = null; // Reset warningRoutine ve null de tranh loi
            }
            // Dam bao UI warning luon duoc tat khi ham nay chay
            if (dangerWarningUIGameObject != null)
            {
                dangerWarningUIGameObject.SetActive(false);
            }
        } 
        // 2. Them ham nay. vao file DANGERZONE.cs de phat hien Player roi khoi Danger Zone
        // private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                gm.HideDangerWarning();
            }
        }
        */
    }


    //CODE PHONG TO NHAN VAT KHI GIET DUOC 3 ENEMIES
    bool isDoubleSized = false;

    private int enemyKillCount = 0; //bien de dem so luong enemy da giet
    private void PlayerScaler() // Goi ham nay tronh AddScore()
    {
        enemyKillCount++;
        if (enemyKillCount > 0 && enemyKillCount % 3 == 0 && isDoubleSized == false)
        {
            player.transform.localScale *= 2f;
            isDoubleSized = true;
            StartCoroutine(ResetPlayerSizeAfterDelay());
        }
    }

    IEnumerator ResetPlayerSizeAfterDelay()
    {
        yield return new WaitForSeconds(5f); // Sau 5 giay, tra ve kich thuoc ban dau
        player.transform.localScale = Vector3.one; // Reset ve kich thuoc goc (1,1,1)
        isDoubleSized = false; // Reset trang thai double sized
    }


    // lastLevelScore la diem so cuoi cung de kich hoat nang cap level
    // dung trong demo code cua Thay Lap de minh hoa 
    // neu game level tang them 1 khi score dat 100
    // private int lastLevelScore = 0; // Track last score (last score da  trigger su kien level up)

    private void Awake()
    {

        gm = this; // Initialize ra mot singleton instance, 'this' ko phai la class GameManagerGAM105
                   //  ma la mot instance cua GameManagerGAM105
                   //  (tuc doi tuong GameManagerGAM105 trong Scene)
        score = 0; // Initialize score ban dau to zero

        // Get AudioSource cua chinh Object dang chua script GameManagerGAM105
        // VI AUDIO COMPONENT NAY CUA CHINH OBJECT NAY NEN PHAI GOI TRONG AWAKE() !
        sfxAudioSource = GetComponent<AudioSource>();

        gameLevel = 1;
        Time.timeScale = 1f; // Dam bao time scale = normal (at start)
    }
    private void Start()
    {
        ui.SetUIScoreText(score.ToString());
        highScore = PlayerPrefs.GetInt("HighScoreKey"); // Load high score ra tu PlayerPrefs
        Debug.Log($"Highscore hien tai: {highScore}");

        // Neu can: neu chua assigned thi auto-find background music
        backgroundMusicSource = GameObject.Find("BackgroundMusic")?.GetComponent<AudioSource>();
    }

    public void UpdateHighScoreBoard()  // Thay ten cho PlayDie() vi ten nay dung muc dich ham hon
    {
        if (score > highScore)
        {
            highScore = score; // Update high score neu current score cao hon highscore
            PlayerPrefs.SetInt("HighScoreKey", highScore); // Luu vao PlayerPrefs
            ui.highScore__Board_Title.text = "New High Score!";
        }
        else
        {
            ui.highScore__Board_Title.text = "Game Over";
        }
        ui.highScore__Board_Score.text = score.ToString("n0"); // Format score voi dau phay (dau phan nghin)
    }

    // Play am thanh sad sound va dung/mute background music (goi trong PlayDie(){})
    public void PlaySadSoundAndStopMusic()
    {
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.Stop();
        }
        if (sfxAudioSource != null && sadClip != null)
        {
            sfxAudioSource.PlayOneShot(sadClip);
        }
    }

    private int killsForAtkUp = 2;
    public void AddScore()
    {
        score++;
        ui.SetUIScoreText(score.ToString("n0")); // Cap nhat UI voi score da format


        //GOI HAM XU LY LOGIC TANG KICH THUOC PLAYER
        PlayerScaler();


        // Tang player attack them 1% voi moi 2 kills
        if (score % killsForAtkUp == 0)
        {
            if (player != null)
            {
                player.IncreaseAttackByPercent(1f);
                UpdateUIAtkDmg(player.atk);
            }
        }

        // CODE MINH HOA TANG LEVEL GAME THEO SCORE:
        // if (score % 100 == 0 && score != lastLevelScore)
        // {
        //     gameLevel++;
        //     lastLevelScore = score;
        //     Debug.Log("Game Level Up! Current Level: " + gameLevel);
        //     UpdateUI();
        // }
    }
    public void UpdateUI()
    {
        ui.SetUIScoreText(score.ToString());
    }
    public void UpdateUIHealth(float health, float maxHealth)
    {
        ui.SetUIHealthText(Mathf.CeilToInt(health).ToString() + "/" + Mathf.CeilToInt(maxHealth).ToString());
    }
    public void UpdateUIAtkDmg(float atk)
    {
        ui.SetUIAtkDmgText(atk.ToString("F1"));
    }

    // SAO LUU CODE - VI DU DE MAU KO BAO GIO AM:
    // public void TakeDamager(int damage)
    // {
    //     float health =100;
    //     if (health > damage)
    //     {
    //         health -= damage;
    //         if (health <= 0) health = 0;
    //     }
    //     else
    //     {
    //         health = 0; // Ensure health doesn't go below zero
    //     }
    //
    //     player.GameObject.GetComponent<PlayerController>().UpdateHealthUI(health); // <== goi nguoc tu transform ten la 'player' 
    //     // ra duoc GameObject roi lay component scrip (Player Controller)

}
