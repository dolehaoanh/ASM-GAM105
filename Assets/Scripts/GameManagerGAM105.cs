using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class GameManagerGAM105 : MonoBehaviour
{
    public int GetScore() { return score; }
    public static GameManagerGAM105 gm;
    [Header("Audio")]
    public AudioClip sadClip;
    public AudioSource sadAudioSource;
    public AudioSource backgroundMusicSource;
    public UIManager ui;
    public PlayerController player; // Reference den player controller
    private int score;
    private int highScore;
    public int gameLevel = 1;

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
        gameLevel = 1;
        Time.timeScale = 1f; // Dam bao time scale = normal (at start)
    }
    private void Start()
    {
        ui.SetUIScoreText(score.ToString());
        highScore = PlayerPrefs.GetInt("HighScoreKey"); // Load high score ra tu PlayerPrefs
        Debug.Log($"Highscore hien tai: {highScore}");

        // Neu can: neu chua assigned thi auto-find background music va sadAudioSource
        if (backgroundMusicSource == null)
        {
            backgroundMusicSource = GameObject.Find("BackgroundMusic")?.GetComponent<AudioSource>();
        }
        if (sadAudioSource == null)
        {
            sadAudioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void PlayDie()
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
        if (sadAudioSource != null && sadClip != null)
        {
            sadAudioSource.PlayOneShot(sadClip);
        }
    }

    private int killsForAtkUp = 2;
    public void AddScore()
    {
        score++;
        ui.SetUIScoreText(score.ToString("n0")); // Cap nhat UI voi score da format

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
