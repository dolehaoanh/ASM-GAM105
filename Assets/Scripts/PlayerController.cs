using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    #region Animator Hashes
    // Toi uu hoa Animator through luu tru ID cua cac parameter (Hoc theo JetBrain Rider
    public GameObject explosionPrefab; // Prefab de hien thi hieu ung no khi xoa coin
    public GameObject playerPrefab; // Prefab cua Player de spawn khi nhan Enter
    private static readonly int AnimX = Animator.StringToHash("x");
    private static readonly int AnimY = Animator.StringToHash("y");
    private static readonly int AnimRun = Animator.StringToHash("run");
    #endregion

    #region Events
    // Thong bao khi chi so cua Player change (de dung cho UI va he thong khac)
    public static event System.Action<float, float> OnHealthChanged;
    public static event System.Action<float, float> OnEnergyChanged;
    public static event System.Action<float> OnAttackChanged;
    public static event System.Action<float> OnDefenseChanged;
    public static event System.Action<float> OnSpeedChanged;
    #endregion

    #region Singleton
    // !!! Singleton cho PlayerController !!!
    public static PlayerController Instance { get; private set; }
    #endregion

    [FormerlySerializedAs("statsSO")]
    [Header("Player Stats (SO)")]
    public PlayerStatsSO statsSo;

    [Header("Component References")]
    public Rigidbody2D rg;
    public SpriteRenderer spriteRenderer;
    private Animator _animator;
    public Image hpBar; // Keo tha HP Bar Image vao day
    public bool showOverheadHpBar = true; // Toggle hien thi HP bar tren dau Player

    // Sửa: Chỉ cần một tham chiếu đến container chứa toàn bộ vũ khí
    [Header("Weapon Visuals")]
    [Tooltip("Kéo GameObject 'WeaponsContainer' vào đây")]
    public GameObject weaponsContainer;

    private Collider2D _playerCollider;

    [Header("Jump To Cursor")]
    [SerializeField] private LayerMask jumpObstacleLayers; // Layer mask cua tuong va cac chuong ngai vat
    [SerializeField] private float jumpCooldown = 0.5f;
    [SerializeField] private float jumpDuration = 0.5f;
    [SerializeField] private float jumpDistance = 7f; // Khoang cach nhay toi diem con tro (khong doi)
    [SerializeField] private float jumpAoeRadius = 5f;
    [SerializeField] private float jumpKnockbackForce = 15f;
    [SerializeField] private float jumpStunDuration = 0.66f;
    [SerializeField] private float jumpMaxScale = 2.5f;
    [SerializeField] private AnimationCurve jumpScaleCurve;
    private float _lastJumpTime = -99f;


    [Header("Energy & Dash")]
    public float maxEnergy = 100f;
    public float dashCost;
    public float dashSpeed = 20f;
    public float dashDuration = 1f;
    public float energyRegenRate = 10f;
    public float energyDepletionRate = 5f; // Energy lost mỗi dây khi di chuyển

    readonly float _moveSpeedIncreaseMultiplier = 2f; // Tang toc do move khi giu Shift

    // --- Các biến trạng thái ---
    public bool Dead { get; private set; }
    private float Health { get; set; }
    public float Atk { get; private set; }
    private float _defense;
    private float _speed;
    private float _currentEnergy;
    private bool _isDashing;
    private bool _isInvincible;

    // --- Các biến để leo thang ---
    private bool isClimbing = false;
    private float climbSpeed;
    private float originalGravityScale;
    private bool isInLadderZone = false;

    // --- Parameter hash cho animator để cải thiện hiệu năng ---
    private static readonly int AnimIsClimbing = Animator.StringToHash("isClimbing");
    private static readonly int AnimClimbDirection = Animator.StringToHash("climbDirection");

    private bool _isDoubleSized;

    private PlayerSword _playerSword; // Refer den script PlayerSword
    private PlayerGunGAM105 _playerGun; // Refer den script PlayerGun
    private PlayerBow _playerBow; // Refer den script PlayerBow

    // Để dùng cho hiệu ứng nhấp nháy khi nhận sát thương
    private Color originalColor;
    public Color flashColor = Color.red; // Màu nhấp nháy
    public float flashDuration = 0.3f;   // Thời gian nhấp nháy
    public int flashCount = 3;           // Số lần nhấp nháy

    private void Awake()
    {
        // --- Thuc thi Singleton ---
        if (Instance == null)
        {
            Instance = this;
        }
        // Không destroy nếu đã có instance khác (để cho phép nhân bản)

        // Tim script PlayerSword trong object con
        _playerSword = GetComponentInChildren<PlayerSword>();
        _playerGun = GetComponentInChildren<PlayerGunGAM105>();
        _playerBow = GetComponentInChildren<PlayerBow>();

        // Lưu lại gravity scale ban đầu
        originalGravityScale = GetComponent<Rigidbody2D>().gravityScale;
    }

    void Start()
    {
        rg = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        GetComponent<AudioSource>();
        _playerCollider = GetComponent<Collider2D>();

        originalColor = spriteRenderer.color; // Luu mau goc de revert lai sau khi nhap nhay

        if (statsSo != null)
        {
            // Su dung dung ten bien da dinh nghia trong PlayerStatsSO.cs
            Health = statsSo.maxHealth;
            Atk = statsSo.attackPower;
            _defense = statsSo.defense;
            _speed = statsSo.speed;
        }

        _currentEnergy = maxEnergy;

        // KHOI TAO CAC GIA TRI BAN DAU
        UpdateHpBarVisibility();
        UpdateAllStatsUI();
        UpdateSwordDamage(); // GOI KHI BAT DAU DE DAM BAO SWORD CO DAMAGE CHINH XAC
    }

    void UpdateAllStatsUI()
    {
        OnHealthChanged?.Invoke(Health, statsSo.maxHealth);
        OnEnergyChanged?.Invoke(_currentEnergy, maxEnergy);
        OnAttackChanged?.Invoke(Atk);
        OnDefenseChanged?.Invoke(_defense);
        OnSpeedChanged?.Invoke(_speed);
    }

    void Update()
    {
        if (Dead) return;

        // Logic để bắt đầu leo thang
        if (isInLadderZone && !isClimbing)
        {
            if (Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f)
            {
                isClimbing = true;
                rg.gravityScale = 0f; 
                rg.linearVelocity = Vector2.zero;

                SetWeaponsActive(false);

                if (_animator != null) _animator.SetBool(AnimIsClimbing, true);
            }
        }

        // Tách biệt logic di chuyển khi leo thang và bình thường
        if (isClimbing)
        {
            HandleClimbing();
            // Khi đang leo, không thực hiện các hành động khác như di chuyển ngang, nhảy, dash ...
            return; 
        }
        
        // Logic di chuyển và hành động bình thường
        HandleNormalMovementAndActions();

        // Các logic debug / chức năng đặc biệt khác
        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (!_isDoubleSized)
            {
                transform.localScale = new Vector3(2f, 2f, 2f);
                _isDoubleSized = true;
            }
            else
            {
                transform.localScale = Vector3.one;
                _isDoubleSized = false;
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            foreach (CoinPickup coin in FindObjectsByType<CoinPickup>(FindObjectsSortMode.None))
            {
                if (explosionPrefab != null)
                {
                    Instantiate(explosionPrefab, coin.transform.position, Quaternion.identity);
                }
                Destroy(coin.gameObject);
            }
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            // Tạo 1 copy của player prefab tại vị trí hiện tại + (1,0,0)
            if (playerPrefab != null)
            {
                Vector3 spawnPos = transform.position + Vector3.right; // Offset để tránh chồng lên nhau
                GameObject newPlayer = Instantiate(playerPrefab, spawnPos, transform.rotation);
                newPlayer.SetActive(true); // Đảm bảo object (player) mới được kích hoạt
                Debug.Log("Player copy instantiated at: " + newPlayer.transform.position);
            }
            else
            {
                Debug.LogWarning("Player prefab is not assigned in Inspector!");
            }
        }
    }

    // Gộp logic di chuyển và hành động bình thường vào một hàm
    private void HandleNormalMovementAndActions()
    {
        // Input
        float inputH = Input.GetAxisRaw("Horizontal");
        float inputV = Input.GetAxisRaw("Vertical");
        Vector2 direction = new Vector2(inputH, inputV).normalized;

        // Nhay
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= _lastJumpTime + jumpCooldown)
        {
            Vector2 jumpDir = direction;
            if (jumpDir == Vector2.zero)
            {
                if (_animator != null)
                {
                    jumpDir = new Vector2(_animator.GetFloat(AnimX), _animator.GetFloat(AnimY)).normalized;
                }
                if (jumpDir == Vector2.zero) jumpDir = Vector2.down;
            }
            StartCoroutine(JumpCoroutine(jumpDir));
        }

        // Animation
        UpdateAnimation(direction, inputH, inputV);

        // Movement
        bool isSprinting = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && _currentEnergy > 0;
        float currentSpeed = isSprinting ? _speed * _moveSpeedIncreaseMultiplier : _speed;

        if (!_isDashing && _currentEnergy > 0)
        {
            rg.linearVelocity = direction * currentSpeed;
        }
        else if (!_isDashing)
        {
            rg.linearVelocity = Vector2.zero;
        }

        // Dash Trigger bằng phím Q
        if (Input.GetKeyDown(KeyCode.Q) && _currentEnergy >= dashCost && !_isDashing)
        {
            StartCoroutine(DashCoroutine(direction));
        }

        // Tăng giảm năng lượng khi di chuyển hoặc đứng yên
        EnergyCalc(direction);
    }

    // Phương thức xử lý khi đang leo thang
    private void HandleClimbing()
    {
        // Chỉ cho phép di chuyển lên/xuống
        float inputV = Input.GetAxisRaw("Vertical");
        rg.linearVelocity = new Vector2(0, inputV * climbSpeed);

        // Cập nhật animation
        if (_animator != null)
        {
            // Đặt hướng animation dựa trên input
            // 1 = đi lên (tốc độ bình thường)
            // -1 = đi xuống (đảo ngược animation)
            // 0 = đứng yên (dừng animation)
            _animator.SetFloat(AnimClimbDirection, inputV);
        }

        // Nếu người chơi không còn trong vùng thang, thoát chế độ leo
        if (!isInLadderZone)
        {
            ExitClimbingState();
        }
    }

    // Phương thức để thoát khỏi trạng thái leo
    private void ExitClimbingState()
    {
        if (!isClimbing) return; 
        isClimbing = false;
        rg.gravityScale = originalGravityScale; 

        SetWeaponsActive(true);

        // Báo Animator ngừng leo
        if (_animator != null)
        {
            _animator.SetBool(AnimIsClimbing, false);
            // Reset hướng leo để tránh bug
            _animator.SetFloat(AnimClimbDirection, 0);
        }
    }

    // Hàm helper để bật/tắt container vũ khí
    private void SetWeaponsActive(bool isActive)
    {
        if (weaponsContainer != null)
        {
            weaponsContainer.SetActive(isActive);
        }
    }

    //Phuong thuc moi de xu ly riêng rẽ logic cho Animation
    private void UpdateAnimation(Vector2 direction, float inputH, float inputV)
    {
        if (_animator == null) return;

        // Neu dang dash, will not update animation (de giu nguyen trang thai huong dash)
        if (_isDashing) return;

        // Neu player dang move (va ko dash)
        if (direction.magnitude > 0)
        {
            _animator.SetBool(AnimRun, true);
            // Pass gia tri input vao blend tree de select animation huong di dung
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
        if (_isInvincible || Dead)
        {
            Debug.Log("Dang invincible or da chet");
            return;
        }

        StartCoroutine(RapidFlashEffect());

        _defense *= 1.01f; // Tang defense moi khi bi hit
        float finalDamage = Mathf.Max(1f, damage - _defense);
        Health -= finalDamage;

        UpdateHpBar();
        OnHealthChanged?.Invoke(Health, statsSo.maxHealth); // THONG BAO HEALTH MOI
        OnDefenseChanged?.Invoke(_defense); // Thong bao chi so Def moi

        if (Health <= 0f)
        {
            Health = 0f;
            PlayerDie();
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Xử lý khi vào vùng Ladder
        if (other.TryGetComponent<Ladder>(out Ladder ladder))
        {
            isInLadderZone = true;
            climbSpeed = ladder.climbSpeed;
        }
        // Thêm điều kiện !isClimbing cho Hazard
        else if (other.CompareTag("Hazard"))
        {
            // CHỈ chết nếu đang KHÔNG leo thang
            if (!isClimbing && !Dead)
            {
                PlayerDie();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Ladder>() != null)
        {
            isInLadderZone = false;
            ExitClimbingState();
        }
    }

    private void PlayerDie()
    {
        Dead = true;
        rg.linearVelocity = Vector2.zero;
        // Thong bao cho GameManager Player da chet
        GameManagerGam105.Instance.HandlePlayerDeath();
        StartCoroutine(DelayForDead());
    }

    IEnumerator DelayForDead()
    {
        // Coroutine nay chi con task huy Player sau 1 sec
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
        Time.timeScale = 0f;
    }

    // Cac phuong thuc Public de GameManager goi
    public void IncreaseAttackByPercent(float percent)
    {
        Atk *= 1f + percent / 100f;
        OnAttackChanged?.Invoke(Atk);
        UpdateSwordDamage(); // GOI MOI KHI ATK CHANGE
    }

    public void ApplyFireRateMultiplier(float multiplier)
    {
        if (_playerGun != null)
        {
            _playerGun.ApplyFireRateMultiplier(multiplier);
        }
        if (_playerBow != null)
        {
            _playerBow.ApplyFireRateMultiplier(multiplier);
        }
    }

    private void UpdateSwordDamage()
    {
        // PlayerController khong can biet chi tiet ve WeaponDamage, no ra lenh cho PlayerSword tu cap nhat, truyen vao chi so ATK hien tai.
        if (_playerSword)
        {
            _playerSword.UpdateDamage(this.Atk);
        }
    }

    // HAM DEBUG PLAYER'S HP TU EDITOR
#if UNITY_EDITOR
    public void Debug_SetHealth(float value)
    {
        if (Dead) return; // Khong lam gi neu da chet

        Health = value;

        // Thong bao cho UI va cac he thong khac rang mau da thay doi
        OnHealthChanged?.Invoke(Health, statsSo.maxHealth);
        // UpdateHpBar(); // Cap nhat truc tiep thanh mau

        Debug.Log($"DEBUG: Player health set to {value}.");
    }

    // Chuwng nang debug de giet Player ngay lap tuc
    [ContextMenu("Debug: Kill Player")]
    public void Debug_KillPlayer()
    {
        PlayerDie();
    }
#endif

    public void SetPlayerScale(float multiplier)
    {
        transform.localScale = Vector3.one * multiplier;
        Debug.Log($"Player .localscale set thanh: {multiplier}.");
    }

    // HAM MOI DE CAC SCRIPT KHAC CO THE SET TRANG THAI BAT TU
    public void SetInvincibility(bool state)
    {
        _isInvincible = state;
        Debug.Log("Player invincibility duoc set thanh: " + state);
    }

    // Phuong thuc de NPC co the hoi mau full
    public void HealToFull()
    {
        if (Dead) return; // Khong the hoi mau neu da chet

        if (statsSo != null)
        {
            Health = statsSo.maxHealth;
        }

        UpdateHpBar(); // Cap nhat lai thanh mau tren UI
        OnHealthChanged?.Invoke(Health, statsSo.maxHealth); // THONG BAO HEALTH MOI SAU KHI HOI MAU
    }

    // HAM HEAL DAN DAN - GOI TU SCRIPT KHAC DUOC
    public void Heal(float amount)
    {
        if (Dead) return; // Khong the hoi mau neu da chet

        Health += amount;
        // Dam bao mau khong vuot qua gia tri toi da
        Health = Mathf.Clamp(Health, 0f, statsSo.maxHealth);

        // Cap nhat lai UI de hien thi so mau moi
        UpdateHpBar();
        OnHealthChanged?.Invoke(Health, statsSo.maxHealth);
    }

    
    private void UpdateHpBar()
    {
        if (hpBar != null && statsSo != null)
        {
            hpBar.fillAmount = Health / statsSo.maxHealth;
        }
    }
    

    // Ham EnergyCalc - xu ly ca viec tieu hao va hoi phuc nang luong
    private void EnergyCalc(Vector2 moveDirection)
    {
        if (_isDashing) return; // Neu dang dash thi khong lam gi ca

        if (moveDirection.magnitude > 0)
        {
            // Player dang di chuyen -> Giam energy
            _currentEnergy -= energyDepletionRate * Time.deltaTime;
        }
        else
        {
            // Player dung yen -> Hoi energy
            _currentEnergy += energyRegenRate * Time.deltaTime;
        }

        // Gioi han energy luon trong khoang 0 -> maxEnergy
        _currentEnergy = Mathf.Clamp(_currentEnergy, 0, maxEnergy);

        // Thong bao su thay doi cho UI
        OnEnergyChanged?.Invoke(_currentEnergy, maxEnergy);
    }

    IEnumerator DashCoroutine(Vector2 dashDirection)
    {
        // Xu ly truong hop dash khi dang dung yen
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

        _isDashing = true;
        _isInvincible = true;
        _playerCollider.isTrigger = true; // Chuyen collider thanh Trigger

        // Freeze animation để tạo cảm giác "sliding"
        if (_animator != null) _animator.speed = 0;

        _currentEnergy -= dashCost;
        OnEnergyChanged?.Invoke(_currentEnergy, maxEnergy); // THONG BAO ENERGY MOI SAU KHI DASH

        rg.linearVelocity = dashDirection * dashSpeed;
        yield return new WaitForSeconds(dashDuration);
        rg.linearVelocity = Vector2.zero;

        _isDashing = false;
        _isInvincible = false;
        _playerCollider.isTrigger = false; // Tra collider ve trang thai binh thuong

        // Unfreeze animation về playback bình thường
        if (_animator != null) _animator.speed = 1;
    }

    // Coroutine để jump
    private IEnumerator JumpCoroutine(Vector2 direction)
    {
        _lastJumpTime = Time.time;
        _isInvincible = true;

        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + (Vector3)direction * jumpDistance;

        // Kiem tra co chuong ngai vat khong bang RayCastHit2D
        RaycastHit2D hit = Physics2D.Raycast(startPos, direction, jumpDistance, jumpObstacleLayers);
        if (hit.collider != null)
        {
            // Neu cham vao tuong, thi nhay chi den gan cham tuong
            targetPos = hit.point - (direction * 0.5f); // Offset 1 chut de tranh bi 'dinh' khi cham vao tuong
        }

        Vector3 originalScale = Vector3.one; // Coi scale ban đầu là 1,1,1

        float elapsedTime = 0f;
        while (elapsedTime < jumpDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / jumpDuration;

            // Di chuyển player về phía đích
            transform.position = Vector3.Lerp(startPos, targetPos, progress);

            // Thay đổi kich thước player dựa trên curve
            float scaleMultiplier = jumpScaleCurve.Evaluate(progress) * (jumpMaxScale - 1f) + 1f;
            transform.localScale = originalScale * scaleMultiplier;

            yield return null;
        }

        // Đảm bảo vị trí và kích thước cuối cùng là chính xác
        transform.position = targetPos;
        transform.localScale = originalScale;
        _isInvincible = false;

        // Apply hiệu ứng khi tiếp đất
        ApplyLandingAoE();
    }

    // Hiệu ứng AOE khi tiếp đất
    private void ApplyLandingAoE()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, jumpAoeRadius);
        foreach (var hitCollider in hitColliders)
        {
            EnemyLGD enemy = hitCollider.GetComponent<EnemyLGD>();
            if (enemy != null)
            {
                // Stun quái
                enemy.ApplyStun(jumpStunDuration);

                // Knockback quái
                Vector2 knockbackDir = (enemy.transform.position - transform.position).normalized;
                enemy.TakeDamage(0, jumpKnockbackForce, knockbackDir);
            }
        }
    }


    private IEnumerator RapidFlashEffect()
    {
        if (spriteRenderer != null)
        {
            float interval = flashDuration / (flashCount * 2); // Tinh thoi gian giua cac lan nhap nhay

            for (int i = 0; i < flashCount; i++)
            {
                // Đổi sang màu flash
                spriteRenderer.color = flashColor;
                yield return new WaitForSeconds(interval);

                // Đổi về màu gốc
                spriteRenderer.color = originalColor;
                yield return new WaitForSeconds(interval);
            }
        }
    }

    private void OnValidate()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null) return;
            UpdateHpBarVisibility();
        };
#endif
    }

    private void UpdateHpBarVisibility()
    {
        if (hpBar != null)
        {
            // Neu hpBar co parent va parent khong phai la Player (this.transform), thi disable parent (thuong la Background)
            if (hpBar.transform.parent != null && hpBar.transform.parent != transform)
            {
                hpBar.transform.parent.gameObject.SetActive(showOverheadHpBar);
            }
            else
            {
                // Fallback: chi disable chinh no
                hpBar.gameObject.SetActive(showOverheadHpBar);
            }
        }
    }
}