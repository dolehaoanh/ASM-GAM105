using UnityEngine;

public class BulletGam105 : MonoBehaviour
{
    [Tooltip("Toc do di chuyen cua dan.")]
    [SerializeField] private float speed = 25f;
    [Tooltip("Thoi gian ton tai (giay).")]
    [SerializeField] private float lifetime = 3f;

    private Vector3 moveDirection;

    //Piecring support
    [SerializeField] private bool canPierce;
    public bool CanPierce => canPierce; // Accessor (property dạng public) để đọc status của khả năng xuyên táo
    
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color piercingColor = Color.deepSkyBlue;

    private SpriteRenderer sr;
    private WeaponDamage weaponDamage;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        weaponDamage = GetComponent<WeaponDamage>(); // Get component WeaponDamage đã gắn trong Inspector của đạn
    }
    private void Start()
    {
        // Tự hủy sau một khoảng thời gian để tối ưu
        Destroy(gameObject, lifetime);
        sr = GetComponent<SpriteRenderer>();

        // Bật khả năng xuyên táo nếu power-up này đang active khi đạn sinh ra
        if (PiercingPowerManager.Instance != null && PiercingPowerManager.Instance.IsActive)
        {
            // PIERCING BULLET SETUP
            canPierce = true;
            if (sr != null) sr.color = piercingColor;
            
            // Báo WeaponDamage KHÔNG xoá đạn on hit
            if (weaponDamage != null)
            {
                weaponDamage.destroyOnHit = false;
            }
        }
        else
        {
            // --- SETUP CỦA BULLET THƯỜNG ---
            canPierce = false;
            if (sr != null) sr.color = normalColor;
            // BEHAVIOUR THƯỜNG (Destroy bullet on hit)
            if (weaponDamage != null)
            {
                weaponDamage.destroyOnHit = true;
            }
        }
    }

    private void Update()
    {
        // Di chuyen dan theo huong da duoc gan
        transform.Translate(moveDirection * (speed * Time.deltaTime));
    }

    // Ham nay duoc goi tu PlayerGun de gan huong
    public void SetHuong(Vector3 direction)
    {
        moveDirection = direction.normalized;
    }

    private void OnTriggerEnter2D(Collider2D other) // Xoá đạn khi gặp vật cản
    {
        if (other.CompareTag("Obstacle")) // Bỏ && !canPierce vì quá OP !!
        {
            Destroy(gameObject);
        }
    }

    public void SetPiercing(bool piercingEnabled)
    {
        canPierce = piercingEnabled;
        if (sr != null) sr.color = piercingEnabled ? piercingColor : normalColor;
    }
}
