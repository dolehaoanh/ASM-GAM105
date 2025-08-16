using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    #region Singleton
    // --- Mau Singleton cho PlayerController ---
    public static PlayerController Instance { get; private set; }
    #endregion

    [Header("Player Stats (SO)")]
    public PlayerStatsSO statsSO;

    [Header("Component References")]
    public Rigidbody2D rg;
    private Animator _animator;
    private AudioSource audioSource;
    public Image hpBar; // Keo tha HP Bar Image vao day

    [Header("Energy & Dash")]
    public float maxEnergy = 100f;
    public float dashCost = 20f;
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float energyRegenRate = 10f;

    // --- State Variables ---
    public bool dead { get; private set; }
    public float health { get; private set; }
    public float atk { get; private set; }
    private float defense;
    private float speed;
    private float currentEnergy;
    private bool isDashing = false;
    private bool isInvincible = false;

    private void Awake()
    {
        // --- Thuc thi Singleton ---
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        rg = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        // --- Khoi tao Stats tu ScriptableObject ---
        if (statsSO != null)
        {
            health = statsSO.maxHealth;
            atk = statsSO.attackPower;
            defense = statsSO.defense;
            speed = statsSO.speed;
        }
        currentEnergy = maxEnergy;
        UpdateHpBar();
    }

    void Update()
    {
        if (dead) return;

        // --- Input ---
        float inputH = Input.GetAxisRaw("Horizontal");
        float inputV = Input.GetAxisRaw("Vertical");
        Vector2 direction = new Vector2(inputH, inputV).normalized;

        // --- Movement ---
        if (!isDashing)
        {
            rg.linearVelocity = direction * speed;
        }

        // --- Dash ---
        if (Input.GetKeyDown(KeyCode.Space) && currentEnergy >= dashCost && !isDashing)
        {
            StartCoroutine(DashCoroutine(direction));
        }

        // --- Energy Regen ---
        EnergyCalc();
    }

    public void TakeDamage(float damage)
    {
        if (isInvincible || dead) return;

        defense *= 1.01f; // Tang defense moi khi bi danh
        float finalDamage = Mathf.Max(1f, damage - defense);
        health -= finalDamage;

        UpdateHpBar();

        if (health <= 0f)
        {
            health = 0f;
            PlayerDie();
        }
    }

    private void PlayerDie()
    {
        dead = true;
        rg.linearVelocity = Vector2.zero;
        // --- Thong bao cho GameManager rang Player da chet ---
        GameManagerGAM105.Instance.HandlePlayerDeath();
        StartCoroutine(delayForDead());
    }

    IEnumerator delayForDead()
    {
        // Coroutine nay chi con nhiem vu huy Player sau 1 giay
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
        Time.timeScale = 0f;
    }

    // --- Cac phuong thuc Public de GameManager goi ---
    public void IncreaseAttackByPercent(float percent)
    {
        atk *= (1 + percent / 100f);
    }

    public void SetPlayerScale(float multiplier)
    {
        transform.localScale = Vector3.one * multiplier;
    }

    // --- Phuong thuc public moi de NPC co the goi ---
    public void HealToFull()
    {
        if (dead) return; // Khong the hoi mau neu da chet
        
        if (statsSO != null)
        {
            health = statsSO.maxHealth;
        }
        
        UpdateHpBar(); // Cap nhat lai thanh mau tren UI
    }

    private void UpdateHpBar()
    {
        if (hpBar != null && statsSO != null)
        {
            hpBar.fillAmount = health / statsSO.maxHealth;
        }
    }

    private void EnergyCalc()
    {
        if (!isDashing)
        {
            currentEnergy = Mathf.Min(maxEnergy, currentEnergy + energyRegenRate * Time.deltaTime);
        }
    }

    IEnumerator DashCoroutine(Vector2 dashDirection)
    {
        isDashing = true;
        isInvincible = true;
        currentEnergy -= dashCost;

        rg.linearVelocity = dashDirection * dashSpeed;
        yield return new WaitForSeconds(dashDuration);
        rg.linearVelocity = Vector2.zero;

        isDashing = false;
        isInvincible = false;
    }
}

// VANILLA PLAYERCONTROLLER
// using UnityEngine;
// using UnityEngine.UI;
// using TMPro;
// using System.Collections;
// using UnityEditor;

// public class PlayerController : MonoBehaviour
// {
//     // -----------------------------------------------------------------------------
//     // DS CAC MEMBER DANG STATIC
//     // -----------------------------------------------------------------------------
//     // Optimization cho cac Animator parameters (Blend Tree) - theo JetBrain Rider huong dan
//     private static readonly int Run = Animator.StringToHash("run");
//     private static readonly int X = Animator.StringToHash("x");
//     private static readonly int Y = Animator.StringToHash("y");


//     // -----------------------------------------------------------------------------
//     // SERIALIZED FIELD & PUBLIC VARIABLE
//     // -----------------------------------------------------------------------------
//     [Header("STATS SCRIPTABLE OBJECT")]
//     public PlayerStatsSO statsSO; // Kéo PlayerStatsSO vào đây

//     [Header("COMPONENTS")]
//     public Animator _animator;
//     public Rigidbody2D rg;
//     public PlayerGunGAM105 gun1;
//     public PlayerGunGAM105 gun2;

//     [Header("MOVEMENT")]
//     public float moveSpeed = 5f;

//     [Header("HEALTH & UI REFERENCES")]
//     [SerializeField] public Image hpBar;
//     public TMP_Text healthText; // Assign trong Inspector!
//     public TMP_Text attackPowerText; // Assign trong Inspector!
//     public TMP_Text defenseText; // Assign trong Inspector!
//     public TMP_Text speedText; // Assign trong Inspector!


//     [Header("SHIELD")]
//     [SerializeField] private GameObject shield;

//     [Header("ENERGY")]
//     [SerializeField] private Image energyBar;
//     [SerializeField] private float maxEnergy = 100f;
//     [SerializeField] private float RateGiamEnergy = 5f; // Nang luong tieu hao moi giay khi di chuyen
//     [SerializeField] private float RateHoiPhucEnergy = 10f; // Nang luong hoi phuc moi giay khi dung yen

//     [Header("DASH")]
//     [SerializeField] private float dashSpeed = 20f;
//     [SerializeField] private float dashDuration = 0.5f;

//     [Header("GUNS")]
//     [SerializeField] private Sprite[] gunSprites; // MANG CHUA SPRITE DE RANDOM SPRITE SUNG

//     [Header("AUDIO")]
//     public AudioClip sadClip;


//     // -----------------------------------------------------------------------------
//     // STATE VARIABLE
//     // -----------------------------------------------------------------------------
//     // Player State
//     public bool dead;
//     public float health;
//     public float atk;
//     private float defense;
//     private float speed;

//     // Input & Movement State
//     public float inputH;
//     public float inputV;
//     public Vector2 direction;

//     // Energy State
//     private float currentEnergy;

//     // Dash State
//     private bool isDashing = false; // Bien kiem soat trang thai dash
//     private bool isInvincible = false; // Bien kiem soat trang thai bat tu

//     // Components
//     private AudioSource audioSource;


//     // -----------------------------------------------------------------------------
//     // CAC METHOD DANG 'UNITY LIFE CIRCLE'
//     // -----------------------------------------------------------------------------
//     void Start()
//     {
//         // Lay component tu Player
//         rg = GetComponent<Rigidbody2D>();
//         _animator = GetComponent<Animator>();
//         audioSource = GetComponent<AudioSource>();
//         if (audioSource == null)
//         {
//             audioSource = gameObject.AddComponent<AudioSource>();
//         }

//         // KHOI TAO ENERGY
//         currentEnergy = maxEnergy;
//         UpdateEnergyBar();

//         // KHOI TAO STATS
//         if (statsSO != null)
//         {
//             health = statsSO.maxHealth;
//             atk = statsSO.attackPower;
//             defense = statsSO.defense;
//             speed = statsSO.speed;
//         }
//         else
//         {
//             Debug.LogWarning("PlayerStatsSO not assigned on PlayerController.");
//         }

//         // KHOI TAO UI
//         GameManagerGAM105.gm.UpdateUIHealth(health, statsSO != null ? statsSO.maxHealth : 0f);
//         GameManagerGAM105.gm.UpdateUIAtkDmg(atk);
//         UpdateHealthUI();
//         UpdateAttackPowerUI();
//         UpdateDefenseUI();
//         UpdateSpeedUI();
//         UpdateHpBar();
//     }

//     void Update()
//     {
//         //CODE TRONG UPDATE CHO CHUC NANG DASH
//         //------------------------------------------
//         if (Input.GetKeyDown(KeyCode.Q) && !isDashing)
//         {
//             Debug.Log("Q pressed for Dash!");
//             StartCoroutine(DashCoroutine());
//         }
//         //------------------------------------------


//         // CODE BAT SHIELD:
//         if (Input.GetKeyDown(KeyCode.T))
//         {
//             Debug.Log("T pressed for Shield!");
//             StartCoroutine(ActivateShield());
//         }


//         // LOGIC MOI: Kiem tra an phim '1' de doi sung
//             if (Input.GetKeyDown(KeyCode.Alpha1))
//             {
//                 ChangeGunSprite();
//             }

//         inputH = Input.GetAxisRaw("Horizontal");
//         inputV = Input.GetAxisRaw("Vertical");
//         direction = new Vector2(inputH, inputV);
//         direction.Normalize(); //Normalize method nay -> magnitude

//         // GOI HAM TINH TOAN ENERY MOI FRAME KHI NHAN VAT DI CHUYEN
//         EnergyCalc();

//         if (direction.magnitude > 0 && !isDashing) // Them dieu kien !isDashing
//         {
//             _animator.SetBool(Run, true);
//             _animator.SetFloat(X, inputH);
//             _animator.SetFloat(Y, inputV);
//         }
//         else
//         {
//             _animator.SetBool(Run, false);
//         }
//     }

//     private void FixedUpdate()
//     {
//         //NEU DANG DASH --> KHONG LAM GI CA DE DASH O UPDATE BINH THUONG DUOC AP DUNG
//         if (isDashing)
//         {
//             return;
//         }

//         if (!dead && currentEnergy > 0) // THEM DIEU KIEN PHAI CO ENERGY MOI DI CHUYEN DUOC
//             rg.linearVelocity = direction * moveSpeed; // linearVelocity thay the velocity trong Unity 6
//         else rg.linearVelocity = Vector2.zero; // Neu khong co energy: dung lai
//     }

//     void OnTriggerEnter2D(Collider2D col)
//     {
//         // Chuyen kiem tra va cham sang script cua cac loai enemy
//     }


//     // -----------------------------------------------------------------------------
//     // PUBLIC METHODS
//     // -----------------------------------------------------------------------------
//     public void TakeDamage(float damage)
//     {
//         // NEU DANG BAT TU --> KHONG NHAN SAT THUONG
//         if (isInvincible) return;

//         // Debug.Log($"Player nhan {damage} tu enemy");
//         // Tang defense cua player them 1% moi lan player bi hit
//         defense *= 1.01f;
//         UpdateDefenseUI();
//         if (GameManagerGAM105.gm != null)
//         {
//             GameManagerGAM105.gm.ui.SetUIDefText(defense.ToString("F2"));
//         }

//         float finalDamage = Mathf.Max(1f, damage - defense);
//         health -= finalDamage;
//         // Debug.Log($"Player con lai {health} mau");
//         if (health <= 0f)
//         {
//             health = 0f;
//             PlayerDie();
//         }
//         if (statsSO != null)
//             GameManagerGAM105.gm.UpdateUIHealth(health, statsSO.maxHealth);
//         UpdateHpBar();
//     }

//     public void IncreaseAttackByPercent(float percent)
//     {
//         atk *= 1f + percent / 100f;
//         UpdateAttackPowerUI();
//         if (GameManagerGAM105.gm != null)
//         {
//             GameManagerGAM105.gm.UpdateUIAtkDmg(atk);
//         }
//         // Debug.Log($"Player attack increased by {percent}%. New attack: {atk}");
//     }


//     // -----------------------------------------------------------------------------
//     // CAC METHOD PRIVATE:
//     // -----------------------------------------------------------------------------
//     private void PlayerDie()
//     {
//         dead = true;
//         _animator.Play("Player_Dead");
//         gun1.enabled = false; // Disable script cua gun2
//         gun2.enabled = false; // Disable script cua gun2

//         // Destroy player? - VE NHA TU LAM BANG COROUTINE
//         StartCoroutine(delayForDead());

//         // Play audio 'sad sound' va stop/mute background music thong qua GameManager
//         GameManagerGAM105.gm.PlaySadSoundAndStopMusic();

//         // Debug.Log("Player has died.");
//     }


//     // TINH TOAN THANH NANG LUONG:
//     private void EnergyCalc()
//     {
//         if (direction.magnitude > 0)
//         {
//             // Player dang di chuyen -> Giam energy
//             currentEnergy -= RateGiamEnergy * Time.deltaTime;
//         }
//         else
//         {
//             // Player dung yen -> Hoi energy
//             currentEnergy += RateHoiPhucEnergy * Time.deltaTime;
//         }

//         // Gioi han energy luon trong khoang 0 -> maxEnergy
//         currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);
//         UpdateEnergyBar();
//     }


//     // DAO SPRITE GUN:
//     private void ChangeGunSprite()
//     {
//         // Kiem tra xem gun1 va mang gunSprites co ton tai khong
//         if (gun1 != null && gunSprites != null && gunSprites.Length > 0)
//         {
//             // Lay SpriteRenderer ma script PlayerGunGAM105 da tham chieu (toi uu hon)
//             SpriteRenderer gunSpriteRenderer = gun1.sr;
//             if (gunSpriteRenderer != null)
//             {
//                 int randomIndex = Random.Range(0, gunSprites.Length);
//                 gunSpriteRenderer.sprite = gunSprites[randomIndex];
//             }
//         }
//     }

//     // --- UI Update Methods ---
//     private void UpdateEnergyBar()
//     {
//         if (energyBar != null)
//         {
//             energyBar.fillAmount = currentEnergy / maxEnergy;
//         }
//     }

//     private void UpdateHpBar()
//     {
//         if (hpBar != null && statsSO != null)
//             hpBar.fillAmount = health / statsSO.maxHealth;
//     }

//     void UpdateHealthUI()
//     {
//         if (healthText != null)
//             healthText.text = Mathf.CeilToInt(health).ToString();
//     }

//     void UpdateAttackPowerUI()
//     {
//         if (attackPowerText != null)
//             attackPowerText.text = ((int)atk).ToString();
//     }

//     void UpdateDefenseUI()
//     {
//         if (defenseText != null)
//             defenseText.text = defense.ToString("F2");
//     }

//     void UpdateSpeedUI()
//     {
//         if (speedText != null)
//             speedText.text = speed.ToString();
//     }


//     // -----------------------------------------------------------------------------
//     // COROUTINES
//     // -----------------------------------------------------------------------------

//     // BAT SHIELD:
//     private IEnumerator ActivateShield()
//     {
//         shield.SetActive(true);
//         isInvincible = true; // Dat trang thai Bat Tu
//         yield return new WaitForSeconds(2f);
//         shield.SetActive(false);
//         isInvincible = false; // Dat trang thai Bat Tu la false
//     }


//     //COROUTINE DE THUC HIEN DASH
//     IEnumerator DashCoroutine() 
//     {
//         isDashing = true; // Dat trang thai Dash la dang Dash
//         isInvincible = true; // Dat trang thai Bat Tu

//         if (direction == Vector2.zero)
//         {
//             direction = new Vector2(_animator.GetFloat(X), _animator.GetFloat(Y)).normalized; // Neu khong co huong, lay huong hien tai cua Animator
//             if (direction == Vector2.zero)
//             {
//                 direction = Vector2.down; // Neu van khong co huong, mac dinh di xuong (vi bat dau game nhan vat quay xuong duoi)
//             }
//         }
//         rg.linearVelocity = direction * dashSpeed; // DASH!!!!

//         // Doi het thoi gian dash thi tat trang thai dash
//         yield return new WaitForSeconds(dashDuration);
//         isDashing = false;

//         //TINH TOAN THOI GIAN BAT TU CON LAI (1s tru di dashDuration)
//         yield return new WaitForSeconds(1f - dashDuration);
//         isInvincible = false; // Dat trang thai Bat Tu la false sau 1 giay
//     }

//     IEnumerator delayForDead()
//     {
//         yield return new WaitForSeconds(1f);
//         GameManagerGAM105.gm.ui.Open_HighScoreBoard();
//         GameManagerGAM105.gm.UpdateHighScoreBoard(); // Goi PlayDie method trong GameManagerGAM105
//         Destroy(gameObject); // Xoa Player va tat ca component
//         Time.timeScale = 0f; // Dung game
//     }
// }