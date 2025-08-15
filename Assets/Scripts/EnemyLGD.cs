using UnityEngine;
using UnityEngine.UI;

public abstract class EnemyLGD : MonoBehaviour
{
    // Prefab vat pham se roi ra khi enemy chet (co the de trong neu khong muon drop)
    [Header("Item Drop Settings")]
    [Tooltip("Prefab vat pham se spawn khi enemy chet")]
    public GameObject itemDropPrefab;
    // Ti le roi vat pham (0 = khong bao gio, 1 = luon roi, tam thoi set: 1.0 = 100% de test)
    [Range(0, 1)]
    [Tooltip("Ti le roi vat pham (0-1)")]
    public float itemDropChance = 1.0f;

    protected PlayerController player;
    [SerializeField] protected Image hpBar;
    protected float currentHP;
    protected float maxHP;

    // Cac bien nay se duoc tu dong tim va gan luc runtime
    // Khong can keo tha vao Inspector
    protected Transform enemyVisuals; // Transform de flip trai/phai
    protected Transform rotateOnHit;  // Transform de quay 180 do khi bi ban

    protected virtual void Start()
    {
        player = FindAnyObjectByType<PlayerController>();

        // Tu dong tim object "Visuals" de flip
        enemyVisuals = transform.Find("Visuals");
        if (enemyVisuals == null)
        {
            // Fallback: neu khong co child "Visuals", dung chinh object nay
            // de tranh loi, nhung HP bar se bi flip
            enemyVisuals = transform;
        }
    }

    protected virtual void Update() { }

    // Ham de flip ke thu theo huong nguoi choi
    protected void FlipEnemy()
    {
        if (player != null && enemyVisuals != null)
        {
            // Chi flip object visuals, khong flip object cha
            if (player.transform.position.x < transform.position.x)
            {
                // Huong sang trai
                enemyVisuals.localScale = new Vector3(-1, 1, 1);
            }
            else
            {
                // Huong sang phai
                enemyVisuals.localScale = new Vector3(1, 1, 1);
            }
        }
    }


    // Goi khi enemy bi trung dan -> quay Z 180 do tren visual child
    // Ly do: root co the bi cac he thong khac (Animator/logic) reset rotation
    public virtual void OnHitByBullet()
    {
        // Tu dong tim transform de quay neu chua co
        if (rotateOnHit == null)
        {
            var sr = GetComponentInChildren<SpriteRenderer>();
            rotateOnHit = sr != null ? sr.transform : transform;
        }
        Vector3 currentEuler = rotateOnHit.localEulerAngles;
        currentEuler.z = (currentEuler.z + 180f) % 360f;
        rotateOnHit.localEulerAngles = currentEuler;
    }


    protected void UpdateHpBar()
    {
        if (hpBar != null && maxHP > 0)
        {
            hpBar.fillAmount = currentHP / maxHP;
        }
    }
    public virtual void TakeDamage(float damage)
    {
        // Method rong, moi loai enemy co cach xu ly khac nhau
    }
    // Ham xu ly khi enemy chet
    // LUU Y: Neu override Die() o subclass, phai goi base.Die() de dam bao logic drop item va log hoat dong!
    public virtual void Die()
    {
        // Kiem tra co prefab va random theo ti le
        if (itemDropPrefab != null && Random.value < itemDropChance)
        {
            // Spawn item tai vi tri enemy
            Instantiate(itemDropPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}