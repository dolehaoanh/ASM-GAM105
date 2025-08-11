using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    // Optimization cho cac Animator parameters (Blend Tree) - theo JetBrain Rider hướng dẫn
    private static readonly int Run = Animator.StringToHash("run");
    private static readonly int X = Animator.StringToHash("x");
    private static readonly int Y = Animator.StringToHash("y");
    public Animator animata;

    public Rigidbody2D rg;

    public float inputH;
    public float inputV;
    public Vector2 direction;

    public float moveSpeed = 5f;

    // Quan ly Health
    [SerializeField] public Image hpBar;
    [SerializeField] float health;

    // Quan ly Player Stats
    public TMP_Text healthText; // Assign trong Inspector!

    public float atk;
    public TMP_Text attackPowerText; // Assign trong Inspector!

    public float defense;
    public TMP_Text defenseText; // Assign trong Inspector!

    public float speed;
    public TMP_Text speedText; // Assign trong Inspector!

    public bool dead;
    public PlayerGunGAM105 gun1;
    public PlayerGunGAM105 gun2;

    public PlayerStatsSO statsSO; // Assign trong Inspector

    [Header("Audio")]
    public AudioClip sadClip;
    private AudioSource audioSource;

    void Start()
    {
        if (statsSO != null)
        {
            health = statsSO.maxHealth;
            atk = statsSO.attackPower;
            defense = statsSO.defense;
            speed = statsSO.speed;
        }
        else
        {
            Debug.LogWarning("PlayerStatsSO chưa được assigned vào Player object trong inspector!");
        }

        rg = GetComponent<Rigidbody2D>();
        animata = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

    GameManagerGAM105.gm.UpdateUIHealth(health, statsSO != null ? statsSO.maxHealth : 0f);
    GameManagerGAM105.gm.UpdateUIAtkDmg(atk);

        UpdateHealthUI();
        UpdateAttackPowerUI();
        UpdateDefenseUI();
        UpdateSpeedUI();
        UpdateHpBar();
    }

    void Update()
    {
        inputH = Input.GetAxisRaw("Horizontal");
        inputV = Input.GetAxisRaw("Vertical");
        direction = new Vector2(inputH, inputV);
        direction.Normalize(); //Normalize method nay -> magnitude

        if (direction.magnitude > 0)
        {
            animata.SetBool(Run, true);
            animata.SetFloat(X, inputH);
            animata.SetFloat(Y, inputV);

            // CODE TRUOC KHI AP DUNG CACH CUA JETBRAINS RIDER:
            // animata.SetBool("run", true);
            // animata.SetFloat("x", inputH);
            // animata.SetFloat("y", inputV);
        }
        else
        {
            animata.SetBool(Run, false);
        }
    }
    private void FixedUpdate()
    {
        if (!dead)
            rg.linearVelocity = direction * moveSpeed; // linearVelocity thay the velocity trong Unity 6
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // Chuyen kiem tra va cham sang script cua cac loai enemy
    }
    void UpdateHealthUI()
    {
        if (healthText != null)
            healthText.text = Mathf.CeilToInt(health).ToString();
    }
    void UpdateAttackPowerUI()
    {
        if (attackPowerText != null)
            attackPowerText.text = ((int)atk).ToString();
    }

    public void IncreaseAttackByPercent(float percent)
    {
        atk *= 1f + percent / 100f;
        UpdateAttackPowerUI();
        if (GameManagerGAM105.gm != null)
        {
            GameManagerGAM105.gm.UpdateUIAtkDmg(atk);
        }
        Debug.Log($"Attack Damage cua Player da tang len thanh {atk}");
    }
    void UpdateDefenseUI()
    {
        if (defenseText != null)
            defenseText.text = defense.ToString("F2");
    }
    void UpdateSpeedUI()
    {
        if (speedText != null)
            speedText.text = speed.ToString();
    }
    private void UpdateHpBar()
    {
        if (hpBar != null && statsSO != null)
            hpBar.fillAmount = health / statsSO.maxHealth;
    }

    public void TakeDamage(float damage)
    {
    Debug.Log($"Player nhan {damage} tu enemy");
        // Tang defense cua player them 1% moi lan player bi hit
        defense *= 1.01f;
        UpdateDefenseUI();
        if (GameManagerGAM105.gm != null)
        {
            GameManagerGAM105.gm.ui.SetUIDefText(defense.ToString("F2"));
        }

        float finalDamage = Mathf.Max(1f, damage - defense);
        health -= finalDamage;
        Debug.Log($"Player nhan {finalDamage} damage (goc: {damage}, def: {defense:F2})");
        if (health <= 0f)
        {
            health = 0f;
            PlayerDie();
        }
        if (statsSO != null)
            GameManagerGAM105.gm.UpdateUIHealth(health, statsSO.maxHealth);
        UpdateHpBar();
    }

    private void PlayerDie()
    {
        dead = true;
        animata.Play("Player_Dead");
        gun1.enabled = false; // Disable script cua gun2
        gun2.enabled = false; // Disable script cua gun2

        // Destroy player? - VE NHA TU LAM BANG COROUTINE
        StartCoroutine(delayForDead());


    // Play audio 'sad sound' va stop/mute background music thong qua GameManager
    GameManagerGAM105.gm.PlaySadSoundAndStopMusic();

        Debug.Log("Player died");
    }

    IEnumerator delayForDead()
    {
        yield return new WaitForSeconds(1f);
        GameManagerGAM105.gm.ui.Open_HighScoreBoard();
        GameManagerGAM105.gm.PlayDie(); // Goi PlayDie method trong GameManagerGAM105
        Destroy(gameObject); // Xóa Player và tất cả component
        Time.timeScale = 0f; // Dung game
    }
}

