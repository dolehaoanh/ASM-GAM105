using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public abstract class EnemyLGD : MonoBehaviour
{
    [Header("Explosion Prefab")]
    [SerializeField] private GameObject explosionPrefab; // Prefab explosion khi enemy chet, de trong thi se ko instantiate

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
    protected Transform enemyTransform;  // Transform de quay 180 do khi bi ban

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


    //XOAY 180 KHI TRUNG DAN
    private bool isRotatingOnHit = false;
    public virtual void OnHitByBullet()
    {
        if (isRotatingOnHit) return; // Neu dang quay roi thi khong lam lai

        // Tu dong tim transform de quay neu chua co     
        var sr = GetComponentInChildren<SpriteRenderer>();
        enemyTransform = sr.transform;
        StartCoroutine(RotateEnemy180());

        //CODE XOAY 180 NGAY LAP TUC:
        // Vector3 currentEuler = enemyTransform.localEulerAngles;
        // currentEuler.z = (currentEuler.z + 180f) % 360f;
        // enemyTransform.localEulerAngles = currentEuler;
    }

    IEnumerator RotateEnemy180()
    {
        isRotatingOnHit = true; // Danh dau dang quay
        Quaternion targetRotation = enemyTransform.rotation * Quaternion.Euler(0, 0, 180f);

        float rotationSpeed = 555f;
        while (Quaternion.Angle(enemyTransform.rotation, targetRotation) > 0.00111f) //Khi goc chua bang 0 thi lap (gia tri dat lon hon 0 1 chut de tranh infinite loop)
        {
            enemyTransform.rotation = Quaternion.RotateTowards(enemyTransform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            yield return null; // Doi den frame tiep theo, neu goc giua enemyTransform va targetRotation van chua = 0 thi loop tiep
        }
        enemyTransform.rotation = targetRotation; // Dam bao quay ve goc chinh xac
        isRotatingOnHit = false; // Reset trang thai quay ve "dang khong quay"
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
        // TAO RA VU NO KHI QUAI CHET:
        GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Destroy(explosion, 0.2f); // Tu dong huy sau 0.2 giay

        // Kiem tra co prefab va random theo ti le
        if (itemDropPrefab != null && Random.value < itemDropChance)
        {
            // Spawn item tai vi tri enemy
            Instantiate(itemDropPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);  
    }
    
}