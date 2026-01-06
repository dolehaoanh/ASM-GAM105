using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;

public class EnemyLGD : MonoBehaviour
{
    [Header("Values")]
    public float curSpeed;
    public Transform player;

    [Header("Attack Settings")]
    public float atk_Damage;
    public float atk_Range;
    public float atk_Cooldown;

    public float maxHP; // FIX: De public cho de theo doi
    public float currentHP; // Updated to public for SwordDamage access
    [SerializeField] protected Image hpBarImage;

    [Header("Visuals")]
    public Transform enemyVisuals;
    protected Vector3 originalVisualsScale; // Lưu scale ban đầu của visuals
    public AudioSource soundEffect;

    [Header("Item Drops (Optional)")]
    [Tooltip("Prefab vat pham roi ra khi chet")]
    public GameObject itemDropPrefab;
    [Tooltip("Ti le roi vat pham (0.0 - 1.0)")]
    public float itemDropChance = 0.5f; // 50% mac dinh
    [Tooltip("Neu duoc gan, script se thu lay tu ObjectPooler thay vi Instantiate")]
    public string itemDropTag;
    
    [Tooltip("Neu object nay duoc quan ly trong pool, dien Tag vao day de tra ve pool khi chet")]
    public string poolTag;

    // --- NEW: Knockback Variables ---
    private Coroutine knockbackCoroutine;
    private Coroutine stunCoroutine;
    private Transform enemyTransform; // Transform cha de xoay

    protected virtual void Start()
    {
        InitializeHealth(maxHP);

        // Tim player neu chua gan
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        // Lưu scale ban đầu của visuals nếu có
        if (enemyVisuals != null)
        {
            originalVisualsScale = enemyVisuals.localScale;
        }
    }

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
            rb.bodyType = RigidbodyType2D.Dynamic; // FIX: Reset lai body type ve Dynamic
        }
        
        // FIX: Ensure Collider is enabled (it was disabled in Die/Explode)
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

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
