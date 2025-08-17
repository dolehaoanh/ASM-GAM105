using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    #region Animator Hashes
    // --- Toi uu hoa Animator bang cach luu tru ID cua cac parameter ---
    private static readonly int AnimX = Animator.StringToHash("x");
    private static readonly int AnimY = Animator.StringToHash("y");
    private static readonly int AnimRun = Animator.StringToHash("run");
    #endregion

    #region Events
    // --- Thong bao khi chi so cua Player thay doi ---
    public static event System.Action<float, float> OnHealthChanged;
    public static event System.Action<float, float> OnEnergyChanged; // THEM EVENT MOI CHO ENERGY
    public static event System.Action<float> OnAttackChanged;
    public static event System.Action<float> OnDefenseChanged;
    public static event System.Action<float> OnSpeedChanged;
    #endregion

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
    // --- BIEN MOI DE THAM CHIEU COLLIDER ---
    private Collider2D playerCollider;

    [Header("Energy & Dash")]
    public float maxEnergy = 100f;
    public float dashCost = 0f;
    public float dashSpeed = 20f;
    public float dashDuration = 1f;
    public float energyRegenRate = 10f;
    public float energyDepletionRate = 5f; // THEM DONG NAY: Nang luong tieu hao moi giay khi di chuyen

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
        playerCollider = GetComponent<Collider2D>();

        if (statsSO != null)
        {
            // Su dung dung ten bien duoc dinh nghia trong PlayerStatsSO.cs
            health = statsSO.maxHealth;
            atk = statsSO.attackPower;
            defense = statsSO.defense;
            speed = statsSO.speed;
        }
        
        currentEnergy = maxEnergy;
        
        // --- KHOI TAO CAC GIA TRI BAN DAU ---
        UpdateAllStatsUI();
        UpdateSwordDamage(); // GOI KHI BAT DAU DE DAM BAO KIEM CO DAMAGE CHINH XAC
    }

    void UpdateAllStatsUI()
    {
        OnHealthChanged?.Invoke(health, statsSO.maxHealth);
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
        OnAttackChanged?.Invoke(atk);
        OnDefenseChanged?.Invoke(defense);
        OnSpeedChanged?.Invoke(speed);
    }

    void Update()
    {
        if (dead) return;

        // --- Input ---
        float inputH = Input.GetAxisRaw("Horizontal");
        float inputV = Input.GetAxisRaw("Vertical");
        Vector2 direction = new Vector2(inputH, inputV).normalized;

        // --- Animation ---
        UpdateAnimation(direction, inputH, inputV);

        // --- Movement ---
        // FIX: Player chi di chuyen khi khong dash VA con energy
        if (!isDashing && currentEnergy > 0)
        {
            rg.linearVelocity = direction * speed;
        }
        else if (!isDashing)
        {
            // Tu dong dung lai neu het energy
            rg.linearVelocity = Vector2.zero;
        }

        // --- Dash Trigger on button Q down ---
        if (Input.GetKeyDown(KeyCode.Q) && currentEnergy >= dashCost && !isDashing)
        {
            StartCoroutine(DashCoroutine(direction));
        }

        // --- Energy Regen/Depletion ---
        EnergyCalc(direction); // FIX: Truyen huong di chuyen vao ham EnergyCalc
    }

    // --- Phuong thuc moi de xu ly rieng logic cho Animation ---
    private void UpdateAnimation(Vector2 direction, float inputH, float inputV)
    {
        if (_animator == null) return;

        // FIX: Neu dang dash, khong cap nhat animation de giu nguyen trang thai huong dash.
        if (isDashing) return;

        // Neu player dang di chuyen (va khong dash)
        if (direction.magnitude > 0)
        {
            _animator.SetBool(AnimRun, true);
            // Truyen gia tri input vao blend tree de chon animation huong di dung
            _animator.SetFloat(AnimX, inputH);
            _animator.SetFloat(AnimY, inputV);
        }
        else
        {
            // Neu player dung yen, tat animation "run"
            _animator.SetBool(AnimRun, false);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isInvincible || dead)
        {
            Debug.Log("Dang invincible hoac da chet");
            return;
        }

        defense *= 1.01f; // Tang defense moi khi bi danh
        float finalDamage = Mathf.Max(1f, damage - defense);
        health -= finalDamage;

        UpdateHpBar();
        OnHealthChanged?.Invoke(health, statsSO.maxHealth); // THONG BAO HEALTH MOI
        OnDefenseChanged?.Invoke(defense); // --- Thong bao chi so Def moi ---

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
        atk *= 1f + percent / 100f;
        OnAttackChanged?.Invoke(atk);
        UpdateSwordDamage(); // GOI MOI KHI ATK THAY DOI
    }

    // --- HAM MOI DE DONG BO SAT THUONG CUA KIEM ---
    private void UpdateSwordDamage()
    {
        // Tim component WeaponDamage tren object con (Sword)
        WeaponDamage swordDamage = GetComponentInChildren<WeaponDamage>();
        if (swordDamage != null)
        {
            // Cap nhat sat thuong cua kiem de khop voi sat thuong cua player
            swordDamage.damage = this.atk;
        }
    }

    // --- HAM DEBUG PLAYER'S HP TU EDITOR ---
#if UNITY_EDITOR
    public void Debug_SetHealth(float value)
    {
        if (dead) return; // Khong lam gi neu da chet

        health = value;
        
        // Thong bao cho UI va cac he thong khac rang mau da thay doi
        OnHealthChanged?.Invoke(health, statsSO.maxHealth);
        UpdateHpBar(); // Cap nhat truc tiep thanh mau

        Debug.Log($"DEBUG: Player health set to {value}.");
    }
#endif

    public void SetPlayerScale(float multiplier)
    {
        transform.localScale = Vector3.one * multiplier;
    }

    // --- HAM MOI DE CAC SCRIPT KHAC CO THE SET TRANG THAI BAT TU ---
    public void SetInvincibility(bool state)
    {
        isInvincible = state;
        Debug.Log("Player invincibility duoc set thanh: " + state);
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
        OnHealthChanged?.Invoke(health, statsSO.maxHealth); // THONG BAO HEALTH MOI SAU KHI HOI MAU
    }

    private void UpdateHpBar()
    {
        if (hpBar != null && statsSO != null)
        {
            hpBar.fillAmount = health / statsSO.maxHealth;
        }
    }

    // FIX: Ham EnergyCalc duoc viet lai hoan toan de xu ly ca viec tieu hao va hoi phuc
    private void EnergyCalc(Vector2 moveDirection)
    {
        if (isDashing) return; // Neu dang dash thi khong lam gi ca

        if (moveDirection.magnitude > 0)
        {
            // Player dang di chuyen -> Giam energy
            currentEnergy -= energyDepletionRate * Time.deltaTime;
        }
        else
        {
            // Player dung yen -> Hoi energy
            currentEnergy += energyRegenRate * Time.deltaTime;
        }

        // Gioi han energy luon trong khoang 0 -> maxEnergy
        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);
        
        // Thong bao su thay doi cho UI
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }

    IEnumerator DashCoroutine(Vector2 dashDirection)
    {
        // FIX: Xu ly truong hop dash khi dang dung yen
        if (dashDirection == Vector2.zero)
        {
            // Lay huong di chuyen cuoi cung tu animator
            dashDirection = new Vector2(_animator.GetFloat(AnimX), _animator.GetFloat(AnimY));
            // Neu van khong co huong (vi du: luc moi bat dau game), mac dinh dash xuong duoi
            if (dashDirection == Vector2.zero)
            {
                dashDirection = Vector2.down;
            }
        }

        isDashing = true;
        isInvincible = true;
        playerCollider.isTrigger = true; // FIX: Chuyen collider thanh Trigger

        // --- FIX: Freeze the animation to create a "sliding" effect ---
        if (_animator != null) _animator.speed = 0;

        currentEnergy -= dashCost;
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy); // THONG BAO ENERGY MOI SAU KHI DASH

        rg.linearVelocity = dashDirection * dashSpeed;
        yield return new WaitForSeconds(dashDuration);
        rg.linearVelocity = Vector2.zero;

        isDashing = false;
        isInvincible = false;
        playerCollider.isTrigger = false; // FIX: Tra collider ve trang thai binh thuong

        // --- FIX: Unfreeze the animation to resume normal playback ---
        if (_animator != null) _animator.speed = 1;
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