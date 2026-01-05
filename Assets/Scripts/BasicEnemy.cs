using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BasicEnemy : EnemyLGD
{
    [Header("Hieu ung")]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float explosionRadius = 2f; // Ban kinh vu no
    [SerializeField] private AudioClip explosionSound; // Am thanh no

    private NavMeshAgent agent;
    [Header("Stats cua Enemy")]
    public EnemyInfomationGAM105[] levelStats;
    private int currentLevel = 0;
    private Animator _animator;
    private bool isDying = false;

    protected override void Start()
    {
        base.Start(); // Goi Start() cua class cha (EnemyLGD)
        agent = GetComponent<NavMeshAgent>();

        // FIX: Them cau hinh de NavMeshAgent hoat dong dung trong 2D
        if (agent != null)
        {
            agent.updateRotation = false; // NavMesh se khong tu dong xoay object
            agent.updateUpAxis = false;   // Giu truc Z khong thay doi (quan trong cho 2D)
        }

        // FIX: Su dung GetComponentInChildren de tim Animator o object con (Visuals)
        _animator = GetComponentInChildren<Animator>();

        if (levelStats.Length > 0)
        {
            // Su dung InitializeHealth de dam bao UI duoc cap nhat khi bat dau
            InitializeHealth(levelStats[currentLevel].maxHealth);
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        isDying = false;
        
        // Reset mau sac sprite
        var spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.white; // Gia su mau goc la trang
        }

        // Reset Animator neu can
        if (_animator != null)
        {
            _animator.Rebind();
            _animator.Update(0f);
        }

        // InitializeHealth will be called by SetStats from Spawner for pooled objects
        // But for safety, if levelStats is already valid, re-init
        if (levelStats != null && levelStats.Length > 0)
        {
             // Ensure currentLevel is within bounds
             currentLevel = Mathf.Clamp(currentLevel, 0, levelStats.Length - 1);
             InitializeHealth(levelStats[currentLevel].maxHealth);
        }
    }

    public void SetStats(EnemyInfomationGAM105 stat)
    {
        // Replaces the levelStats array with a single element array containing the passed stat
        // This is safe because Spawner is the authority
        this.levelStats = new EnemyInfomationGAM105[] { stat };
        this.currentLevel = 0;
        InitializeHealth(stat.maxHealth);
    }

    protected override void Update()
    {
        // Neu da chet thi khong di chuyen
        if (isDying) return;

        base.Update();
        FlipEnemy(); // FIX: Bat lai ham nay de sprite xoay trai/phai dung huong player

        if (player != null)
        {
            if (agent != null)
            {
                agent.SetDestination(player.transform.position);
            }
        }
    }

    // --- PHUONG THUC MOI DE XU LY VA CHAM VOI PLAYER ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Neu da trong qua trinh chet thi khong xu ly them
        if (isDying) return;

        if (collision.CompareTag("Player"))
        {
            isDying = true; // Thiet lap trang thai chet ngay lap tuc
            PlayerController pc = collision.GetComponent<PlayerController>();
            StartCoroutine(SelfDestructSequence(pc));
        }
    }

    // --- COROUTINE MOI DE XU LY HIEU UNG TU HUY ---
    private IEnumerator SelfDestructSequence(PlayerController player)
    {
        // Dung di chuyen
        if (agent != null) agent.isStopped = true;
        
        // Tim SpriteRenderer de thay doi mau
        var spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            Color originalColor = spriteRenderer.color;
            float flashEndTime = Time.time + 0.3f;

            // Vong lap de nhap nhay mau do trong 0.2 giay
            while (Time.time < flashEndTime)
            {
                spriteRenderer.color = Color.red;
                yield return new WaitForSeconds(0.05f);
                spriteRenderer.color = originalColor;
                yield return new WaitForSeconds(0.05f);
            }
            spriteRenderer.color = originalColor; // Dam bao mau tro ve binh thuong
        }
        else
        {
            // Neu khong co sprite, chi can doi
            yield return new WaitForSeconds(0.3f);
        }

        // Gay sat thuong cho player (DA CHUYEN SANG ExplodeAndDestroy)
        // if (player != null && levelStats.Length > 0)
        // {
        //     player.TakeDamage(levelStats[currentLevel].atkDmg);
        // }

        // Goi coroutine no va chet (khong cong diem)
        StartCoroutine(ExplodeAndDestroy(false));
    }

    private IEnumerator ExplodeAndDestroy(bool shouldAddScore)
    {
        isDying = true; // Dam bao trang thai chet duoc thiet lap chinh xac
        
        // FIX: Dung di chuyen ngay lap tu khi bat dau no
        if (agent != null)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero; // Reset NavMesh agent velocity
        }

        // Stop Rigidbody2D movement completely
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
            rb.bodyType = RigidbodyType2D.Static; // Freeze completely
        }

        // Disable collider to prevent being pushed
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // An toan bo object cha cua thanh HP (bao gom ca border)
        if (hpBarImage != null && hpBarImage.transform.parent != null)
        {
            hpBarImage.transform.parent.gameObject.SetActive(false);
        }

        // Phat am thanh no
        if (explosionSound != null)
        {
            PlaySound2D(explosionSound);
        }

        // --- XU LY SAT THUONG DIEN RONG ---
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.gameObject == gameObject) continue;

            // 1. Voi Player
            PlayerController pc = hitCollider.GetComponent<PlayerController>();
            if (pc != null && levelStats.Length > 0)
            {
                pc.TakeDamage(levelStats[currentLevel].atkDmg);
                continue;
            }

            // 2. Voi cac Enemy khac
            EnemyLGD enemy = hitCollider.GetComponent<EnemyLGD>();
            if (enemy != null && levelStats.Length > 0)
            {
                enemy.TakeDamage(levelStats[currentLevel].atkDmg);
                continue;
            }

            // 3. Voi coins
            CoinPickup coin = hitCollider.GetComponent<CoinPickup>();
            if (coin != null)
            {
                Destroy(coin.gameObject);
                continue;
            }

            // 4. Voi Chest (GiftBox)
            GiftBox chest = hitCollider.GetComponent<GiftBox>();
            if (chest != null)
            {
                Destroy(chest.gameObject);
                continue;
            }
        }
        
        // Coi "BasicEnemyExplode" la hieu ung no
        if (_animator != null)
        {
            _animator.Play("BasicEnemyExplode");
            yield return new WaitForSeconds(0.5f);
        }
        else if (explosionPrefab != null)
        {
            // Fallback: Chi spawn prefab neu khong co animator de chay state
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        // Goi base.Die() va truyen thong tin co cong diem hay khong
        base.Die(shouldAddScore);
    }

    public override void TakeDamage(float damage)
    {
        // Neu da chet thi khong nhan them sat thuong
        if (isDying) return;

        if (levelStats.Length > 0)
        {
            float finalDamage = Mathf.Max(1f, damage - levelStats[currentLevel].def);
            currentHP -= finalDamage;
            
            UpdateHpBar();

            if (currentHP <= 0f)
            {
                // Bat dau coroutine chet khi bi giet
                StartCoroutine(ExplodeAndDestroy(true));
            }
        }
    }

    // Helper method de phat am thanh 2D
    private void PlaySound2D(AudioClip clip)
    {
        GameObject go = new GameObject("TempAudio");
        go.transform.position = transform.position;
        
        AudioSource audioSource = go.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.spatialBlend = 0f; // 2D sound
        audioSource.Play();
        
        Destroy(go, clip.length);
    }
}
