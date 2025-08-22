using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    #region Animator Hashes
    // --- Toi uu hoa Animator bang cach luu tru ID cua cac parameter (Hoc theo JetBrain Rider ---
    public GameObject explosionPrefab; // Prefab cho hieu ung no khi Player chet
    public GameObject playerPrefab; // Prefab cua Player de spawn khi nhan Enter
    private static readonly int AnimX = Animator.StringToHash("x");
    private static readonly int AnimY = Animator.StringToHash("y");
    private static readonly int AnimRun = Animator.StringToHash("run");
    #endregion

    #region Events
    // --- Thong bao khi chi so cua Player thay doi ---
    public static event System.Action<float, float> OnHealthChanged;
    public static event System.Action<float, float> OnEnergyChanged;
    public static event System.Action<float> OnAttackChanged;
    public static event System.Action<float> OnDefenseChanged;
    public static event System.Action<float> OnSpeedChanged;
    #endregion

    #region Singleton
    // --- Singleton cho PlayerController ---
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
    public float energyDepletionRate = 5f; // Energy tieu hao moi giay khi di chuyen

    // MOVESPEED INCREASE MULTIPLIER
    float moveSpeedIncreaseMultiplier = 2f; // Tang toc do di chuyen khi giu Shift
    
    // --- State Variables ---
    public bool dead { get; private set; }
    public float health { get; private set; }
    public float atk { get; private set; }
    private float defense;
    private float speed;
    private float currentEnergy;
    private bool isDashing = false;
    private bool isInvincible = false;
    private bool isDoubleSized = false;

    // --- BIEN THAM CHIEU SCRIPT CUA KIEM ---
    private PlayerSword playerSword;

    private void Awake()
    {
        // --- Thuc thi Singleton ---
        if (Instance == null)
        {
            Instance = this;
        }
        // Do NOT destroy this if another instance exists (allow multiple players)

        // --- Tim script PlayerSword tren object con ---
        playerSword = GetComponentInChildren<PlayerSword>();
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

        //Sprint Logic
        bool isSprinting = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && currentEnergy > 0;

        // Tinh toan toc do hien tai dua tren co dang sprint ko.
        float currentSpeed = isSprinting ? speed * moveSpeedIncreaseMultiplier : speed;
        
        // Ap dung toc do vao Rigidbody:
        // Player chi di chuyen khi khong Dash & con Energy
        if (!isDashing && currentEnergy > 0)
        {
            // Dung 'currentSpeed' thay vi 'speed' de ap dung toc do sprint.
            rg.linearVelocity = direction * currentSpeed;
        }
        else if (!isDashing)
        {
            // Tu dong dung lai neu het energy.
            rg.linearVelocity = Vector2.zero;
        }

        // --- Dash Trigger on button Q down ---
        if (Input.GetKeyDown(KeyCode.Q) && currentEnergy >= dashCost && !isDashing)
        {
            StartCoroutine(DashCoroutine(direction));
        }

        // --- Energy Regen/Depletion ---
        EnergyCalc(direction);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (!isDoubleSized)
            {
                transform.localScale = new Vector3(2f, 2f, 2f);
                isDoubleSized = true;
            }
            else
            {
                transform.localScale = Vector3.one;
                isDoubleSized = false;
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>())
            {
                // Case-insensitive check for coin objects
                if (obj.name.ToLower().StartsWith("coin"))
                {
                    if (explosionPrefab != null)
                    {
                        Instantiate(explosionPrefab, obj.transform.position, Quaternion.identity);
                    }
                    Destroy(obj);
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            // Instantiate a copy of the player prefab at current position + (1,0,0)
            if (playerPrefab != null)
            {
                Vector3 spawnPos = transform.position + Vector3.right; // Offset to avoid overlap
                GameObject newPlayer = Instantiate(playerPrefab, spawnPos, transform.rotation);
                newPlayer.SetActive(true); // Ensure the new player is active
                Debug.Log("Player copy instantiated at: " + newPlayer.transform.position);
            }
            else
            {
                Debug.LogWarning("Player prefab not assigned in Inspector!");
            }
        }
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

    private void UpdateSwordDamage()
    {
        // PlayerController khong can biet chi tiet ve WeaponDamage.
        // No ra lenh cho PlayerSword tu cap nhat, truyen vao chi so ATK hien tai.
        if (playerSword != null)
        {
            playerSword.UpdateDamage(this.atk);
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
        Debug.Log($"Player .localscale set thanh: {multiplier}.");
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

    // --- HAM HEAL DAN DAN - GOI TU SCRIPT KHAC DUOC ---
    public void Heal(float amount)
    {
        if (dead) return; // Khong the hoi mau neu da chet

        health += amount;
        // Dam bao mau khong vuot qua gia tri toi da
        health = Mathf.Clamp(health, 0f, statsSO.maxHealth);

        // Cap nhat lai UI de hien thi so mau moi
        UpdateHpBar();
        OnHealthChanged?.Invoke(health, statsSO.maxHealth);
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
            // Lay huong di chuyen cuoi cùng tu animator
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