using UnityEngine;

// Ten lop da duoc doi de phan anh chuc nang chung cua no
public class ProjectileMover : MonoBehaviour
{
    [Header("Thiet lap Di chuyen")]
    [Tooltip("Toc do di chuyen cua dan.")]
    [SerializeField] private float speed = 25f;
    [Tooltip("Thoi gian ton tai (giay).")]
    [SerializeField] private float lifetime = 10f;

    // --- LOGIC MOI DE XOAY HINH ANH ---
    [Header("Thiet lap Xoay")]
    [Tooltip("Chon de tu dong xoay hinh anh theo huong di chuyen.")]
    [SerializeField] private bool rotateToMatchDirection = true;
    [Tooltip("Goc lech de dieu chinh huong cua hinh anh (vi du: -90 cho mui ten).")]
    [SerializeField] private float rotationOffset = -90f;


    private Vector3 moveDirection;
    private float knockbackForce;
    private Vector2 knockbackDirection;

    private void Start()
    {
        // Tu huy sau mot khoang thoi gian de toi uu
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Di chuyen dan theo huong da duoc gan
        transform.Translate(moveDirection * (speed * Time.deltaTime), Space.World);
    }

    // --- LOGIC MOI DE XU LY VA CHAM ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Tim component EnemyLGD tren doi tuong va cham
        EnemyLGD enemy = other.GetComponent<EnemyLGD>();
        if (enemy != null)
        {
            // Lay sat thuong tu component WeaponDamage cua mui ten
            float damage = GetComponent<WeaponDamage>()?.damage ?? 0;
            
            // Gay sat thuong va ap dung knockback
            enemy.TakeDamage(damage, knockbackForce, knockbackDirection);
            
            // Huy mui ten sau khi trung
            Destroy(gameObject);
        }
    }

    // Ham nay duoc goi tu bat ky script ban nao de gan huong
    public void SetHuong(Vector3 direction)
    {
        moveDirection = direction.normalized;

        // --- LOGIC MOI DE XOAY HINH ANH ---
        // Neu duoc chon, tinh toan va ap dung goc xoay
        if (rotateToMatchDirection)
        {
            // Tinh goc dua tren huong di chuyen
            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            // Ap dung goc xoay, cung voi do lech da thiet lap
            transform.rotation = Quaternion.Euler(0f, 0f, angle + rotationOffset);
        }
    }

    // --- HAM MOI DE NHAN GIA TRI KNOCKBACK ---
    public void SetKnockback(float force, Vector2 direction)
    {
        knockbackForce = force;
        knockbackDirection = direction.normalized;
    }
}