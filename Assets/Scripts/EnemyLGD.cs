using UnityEngine;
using UnityEngine.UI;
public abstract class EnemyLGD : MonoBehaviour
{
    // Prefab vat pham se roi ra khi enemy chet (co the de trong neu khong muon drop)
    [Header("Item Drop Settings")]
    [Tooltip("Prefab vat pham se spawn khi enemy chet")] 
    public GameObject itemDropPrefab;
    // Ti le roi vat pham (0 = khong bao gio, 1 = luon roi, tam thoi set: 1.0 = 100% de test)
    [Range(0,1)]
    [Tooltip("Ti le roi vat pham (0-1)")]
    public float itemDropChance = 1.0f;


    protected PlayerController player;
    [SerializeField] protected Image hpBar;
    protected float currentHP;
    protected float maxHP;


    // Them transform de de quay khi bi trung dan (chi quay visual, ko quay root)
    [SerializeField] protected Transform rotateOnHit;
    protected virtual void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
    }
    protected virtual void Update() { }
    protected void FlipEnemy()
    {
        if (player != null)
        {
            transform.localScale = new Vector3(player.transform.position.x < transform.position.x ? -1 : 1, 1, 1);
        }
    }


    // Goi khi enemy bi trung dan -> quay Z 180 do tren visual child
    // Ly do: root co the bi cac he thong khac (Animator/logic) reset rotation
    public virtual void OnHitByBullet()
    {
        if (rotateOnHit == null)
        {
            var sr = GetComponentInChildren<SpriteRenderer>();
            rotateOnHit = sr != null ? sr.transform : transform;
        }
    // Debug: in ra transform se quay va goc Z truoc/sau
    float beforeZ = rotateOnHit.localEulerAngles.z;
    // Debug.Log($"[EnemyLGD] OnHitByBullet doi tuong={rotateOnHit.name} Z(truoc)={beforeZ}");

    // Quay Z 180 do (va mod 360 do de tranh tran so)
    Vector3 currentEuler = rotateOnHit.localEulerAngles;
    currentEuler.z = (currentEuler.z + 180f) % 360f;
    rotateOnHit.localEulerAngles = currentEuler;

    float afterZ = rotateOnHit.localEulerAngles.z;
    // Debug.Log($"[EnemyLGD] OnHitByBullet doi tuong={rotateOnHit.name} Z(sau)={afterZ}");
    }


    protected void UpdateHpBar()
    {
        if (hpBar != null && maxHP > 0)
        {
            hpBar.fillAmount = currentHP / maxHP;
            // Luon giu HP bar local scale.x positive duong de ko bi flip (dang ko hoat dong voi Orc)
            Vector3 barScale = hpBar.rectTransform.localScale;
            barScale.x = Mathf.Abs(barScale.x);
            hpBar.rectTransform.localScale = barScale;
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
            // Debug log khi drop item
            // Debug.Log($"[EnemyLGD] {gameObject.name} roi item {itemDropPrefab.name} tai {transform.position}");
        }
        else if (itemDropPrefab == null)
        {
            Debug.LogWarning($"[EnemyLGD] {gameObject.name} khong co itemDropPrefab duoc gan! Khong the drop item.");
        }
        Destroy(gameObject);
    }
}