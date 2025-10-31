using UnityEngine;
using System.Collections;

public class BulletGam105 : MonoBehaviour
{
    [Tooltip("Toc do di chuyen cua dan.")]
    [SerializeField] private float speed = 25f;
    [Tooltip("Thoi gian ton tai (giay).")]
    [SerializeField] private float lifetime = 3f;

    private Vector3 moveDirection;

    //Chức năng xuyên táo (piercing)
    [SerializeField] private bool canPierce;
    public bool CanPierce => canPierce;

    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color piercingColor = Color.deepSkyBlue;

    private SpriteRenderer sr;
    private WeaponDamage weaponDamage;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        weaponDamage = GetComponent<WeaponDamage>();
    }

    // OnEnable được gọi khi đối tượng active (bao gồm cả từ pool)
    private void OnEnable()
    {
        // Bắt đầu timer để deactive
        StartCoroutine(DeactivateAfterTime(lifetime));
    }

    private void Update()
    {
        // Logic di chuyển
        transform.Translate(moveDirection * speed * Time.deltaTime);
    }

    // --- NEW: Restore this method so the gun can tell the bullet where to go ---
    public void SetHuong(Vector3 direction)
    {
        moveDirection = direction.normalized;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle") && !canPierce)
        {
            ObjectPooler.Instance.ReturnToPool("PlayerBullet", gameObject);
        }
    }

    private IEnumerator DeactivateAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        ObjectPooler.Instance.ReturnToPool("PlayerBullet", gameObject);
    }

    public void SetPiercing(bool piercingEnabled)
    {
        canPierce = piercingEnabled;
        if (sr != null) sr.color = piercingEnabled ? piercingColor : normalColor;
    }
}
