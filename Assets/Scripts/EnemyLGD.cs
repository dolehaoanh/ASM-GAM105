using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI; // Them de access NavMeshAgent

public abstract class EnemyLGD : MonoBehaviour
{
    // [Header("Explosion Prefab")]
    // [SerializeField] private GameObject explosionPrefab; // CHUYEN SANG BASIC ENEMY

    [Header("Item Drop Settings")]
    [Tooltip("Prefab vat pham se spawn khi enemy chet")]
    public GameObject itemDropPrefab;
    [Range(0, 1)]
    [Tooltip("Ti le roi vat pham (0-1)")]
    public float itemDropChance = 0.44f;
    
    [Header("Thiet lap Pooling")]
    [Tooltip("Tag cua pool de spawn/return enemy nay.")]
    public string poolTag;
    [Tooltip("Tag cua pool de spawn item drop (neu co).")]
    public string itemDropTag = "Coin"; // Mac dinh la Coin

    protected PlayerController player;
    
    // FIX: Thay doi tu GameObject sang Image de tham chieu truc tiep
    [SerializeField] protected Image hpBarImage; 
    
    protected float currentHP;
    protected float maxHP;

    protected Transform enemyVisuals;
    protected Transform enemyTransform;
    private Vector3 originalVisualsScale; // BIEN MOI DE LUU TRU SCALE GOC
    private Coroutine knockbackCoroutine; // To keep track of the knockback routine
    private Coroutine stunCoroutine; // To keep track of the stun routine

    protected virtual void Start()
    {
        // Start chi chay 1 lan khi khoi tao, nen chuyen logic tim kiem sang Awake hoac OnEnable neu can thiet
        // Nhung FindAnyObjectByType kha nang, nen giu o Start hoac Awake
        if (player == null) player = FindAnyObjectByType<PlayerController>();
        
        enemyVisuals = transform.Find("Visuals");
        if (enemyVisuals == null)
        {
            enemyVisuals = transform;
        }
        
        // FIX: Luu lai scale goc cua visuals object khi bat dau
        if (enemyVisuals != null)
        {
            originalVisualsScale = enemyVisuals.localScale;
        }
    }

    // --- RESET TRANG THAI KHI SPAWN TU POOL ---
    protected virtual void OnEnable()
    {
        // Reset cac coroutine
        if (knockbackCoroutine != null) StopCoroutine(knockbackCoroutine);
        if (stunCoroutine != null) StopCoroutine(stunCoroutine);
        knockbackCoroutine = null;
        stunCoroutine = null;

        // Reset NavMeshAgent neu co
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.isStopped = false;
            agent.velocity = Vector3.zero;
        }

        // Reset Rigidbody neu co
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
        }

        // Reset HP Bar UI
        if (hpBarImage != null && hpBarImage.transform.parent != null)
        {
            hpBarImage.transform.parent.gameObject.SetActive(true);
        }
    }

    // --- PHUONG THUC KHOI TAO MAU CHO ENEMY ---
    protected void InitializeHealth(float startingHealth)
    {
        maxHP = startingHealth;
        currentHP = maxHP;
        UpdateHpBar(); // Goi de cap nhat UI ngay khi khoi tao
    }

    protected virtual void Update() { }

    // Ham de flip ke thu theo huong nguoi choi
    protected void FlipEnemy()
    {
        if (player != null && enemyVisuals != null)
        {
            // FIX: Logic duoc dao nguoc de enemy luon huong ve phia player
            if (player.transform.position.x > enemyVisuals.position.x)
            {
                // Player o ben phai -> Enemy xoay ve ben phai (scale.x duong)
                enemyVisuals.localScale = originalVisualsScale;
            }
            else
            {
                // Player o ben trai -> Enemy xoay ve ben trai (scale.x am)
                enemyVisuals.localScale = new Vector3(-originalVisualsScale.x, originalVisualsScale.y, originalVisualsScale.z);
            }
        }
    }


    //XOAY 180 KHI TRUNG DAN
    private bool isRotatingOnHit = false;
    public virtual void OnHitByBullet()
    {
        if (isRotatingOnHit) return; // Neu dang quay roi thi khong lam lai

        // Tu dong tim transform de quay neu chua co     
        var sr = GetComponentInChildren<SpriteRenderer>();
        enemyTransform = sr.transform;
        // StartCoroutine(RotateEnemy180());

        //CODE XOAY 180 NGAY LAP TUC:
        // Vector3 currentEuler = enemyTransform.localEulerAngles;
        // currentEuler.z = (currentEuler.z + 180f) % 360f;
        // enemyTransform.localEulerAngles = currentEuler;
    }

    // IEnumerator RotateEnemy180()
    // {
    //     isRotatingOnHit = true;
    //     float duration = 0.2f;
    //     float elapsed = 0f;
    //     Quaternion startRotation = enemyTransform.localRotation;
    //     Quaternion endRotation = startRotation * Quaternion.Euler(0, 0, 180);

    //     while (elapsed < duration)
    //     {
    //         enemyTransform.localRotation = Quaternion.Slerp(startRotation, endRotation, elapsed / duration);
    //         elapsed += Time.deltaTime;
    //         yield return null;
    //     }
    //     enemyTransform.localRotation = endRotation;
    //     isRotatingOnHit = false;
    // }

    protected void UpdateHpBar()
    {
        if (hpBarImage != null && maxHP > 0)
        {
            hpBarImage.fillAmount = currentHP / maxHP;
        }
    }
    public virtual void TakeDamage(float damage)
    {
        // Method rong, moi loai enemy co cach xu ly khac nhau
    }
    public virtual void TakeDamage(float damage, float knockbackForce = 0f, Vector2 knockbackDirection = default)
    {
        currentHP -= damage;
        UpdateHpBar();

        if (currentHP <= 0)
        {
            Die();
        }
        else
        {
            // Apply knockback if knockbackForce is greater than 0
            if (knockbackForce > 0 && GetComponent<Rigidbody2D>() != null)
            {
                // Stop any existing knockback to handle multiple hits
                if (knockbackCoroutine != null)
                {
                    StopCoroutine(knockbackCoroutine);
                }
                knockbackCoroutine = StartCoroutine(KnockbackCoroutine(knockbackDirection, knockbackForce, 0.15f));
            }
        }
    }

    // --- NEW: Public method to apply stun ---
    public void ApplyStun(float duration)
    {
        if (stunCoroutine != null)
        {
            StopCoroutine(stunCoroutine);
        }
        stunCoroutine = StartCoroutine(StunCoroutine(duration));
    }

    private IEnumerator StunCoroutine(float duration)
    {
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        bool wasAgentStopped = agent != null && agent.isStopped;

        // Disable AI movement
        if (agent != null)
        {
            agent.isStopped = true;
        }

        // Wait for the stun duration
        yield return new WaitForSeconds(duration);

        // Re-enable AI movement only if it wasn't already stopped
        if (agent != null && !wasAgentStopped)
        {
            agent.isStopped = false;
        }
        stunCoroutine = null;
    }

    private IEnumerator KnockbackCoroutine(Vector2 knockbackDirection, float knockbackForce, float duration)
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        NavMeshAgent agent = GetComponent<NavMeshAgent>();

        // Disable AI movement during knockback
        // if (agent != null)
        // {
        //     agent.isStopped = true;
        // }

        // Apply an instant force
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero; // Reset velocity truoc khi apply force moi
#else
        rb.velocity = Vector2.zero;
#endif
        rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);

        // Wait for the knockback duration
        yield return new WaitForSeconds(duration);

        // Stop the knockback movement
        if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
        }

        // // Re-enable AI movement
        // if (agent != null)
        // {
        //     agent.isStopped = false;
        // }
        // knockbackCoroutine = null;
    }

    // Ham xu ly khi enemy chet
    // LUU Y: Neu override Die() o subclass, phai goi base.Die() de dam bao logic drop item va log hoat dong!
    public virtual void Die(bool awardPoints = true)
    {
        // Phat hieu ung no -> CHUYEN SANG BASIC ENEMY
        // if (explosionPrefab != null)
        // {
        //     Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        // }

        // --- Chi cong diem va kill count neu duoc phep ---
        if (awardPoints && GameManagerGam105.Instance != null)
        {
            // Them diem (gia su moi enemy cho 1 diem)
            GameManagerGam105.Instance.AddScore(1);
            // Dang ky la da giet mot ke dich de kich hoat power-up
            GameManagerGam105.Instance.RegisterEnemyKill();
        }

        // Logic roi vat pham
        if (itemDropPrefab != null && Random.value < itemDropChance)
        {
            // Thu spawn tu pool truoc
            if (!string.IsNullOrEmpty(itemDropTag) && ObjectPooler.Instance != null)
            {
                GameObject drop = ObjectPooler.Instance.SpawnFromPool(itemDropTag, transform.position, Quaternion.identity);
                // Neu pool tra ve null (do chua config pool), fallback ve Instantiate
                if (drop == null)
                {
                    Instantiate(itemDropPrefab, transform.position, Quaternion.identity);
                }
            }
            else
            {
                Instantiate(itemDropPrefab, transform.position, Quaternion.identity);
            }
        }

        // Huy doi tuong enemy hoac tra ve pool
        if (!string.IsNullOrEmpty(poolTag) && ObjectPooler.Instance != null)
        {
            ObjectPooler.Instance.ReturnToPool(poolTag, gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
}