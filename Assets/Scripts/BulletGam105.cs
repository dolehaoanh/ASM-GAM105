using UnityEngine;
using System.Collections;

public class BulletGam105 : MonoBehaviour
{
    [Tooltip("Toc do di chuyen cua dan.")]
    [SerializeField] private float speed = 10f;
    [Tooltip("Thoi gian ton tai (giay).")]
    [SerializeField] private float lifetime = 3f;

    private Vector3 moveDirection;

    //Chức năng xuyên táo (piercing)
    [SerializeField] private bool canPierce;
    public bool CanPierce => canPierce;

    [Header("Visuals")]
    [Tooltip("Sprite cho dan thuong.")]
    [SerializeField] private Sprite normalSprite;
    [Tooltip("Sprite cho dan xuyen thau.")]
    [SerializeField] private Sprite piercingSprite;
    [Tooltip("Goc lech de dieu chinh huong cua hinh anh (vi du: -90 cho sprite dan).")]
    [SerializeField] private float rotationOffset = -90f;

    private SpriteRenderer sr;
    private WeaponDamage weaponDamage;
    private Animator animator; // Them tham chieu Animator

    private void Awake()
    {
        // FIX: Tim SpriteRenderer o ca object con (Visuals) de an toan hon
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();

        // FIX: Tu dong lay sprite mac dinh neu chua duoc gan trong Inspector
        if (normalSprite == null && sr != null)
        {
            normalSprite = sr.sprite;
        }

        weaponDamage = GetComponent<WeaponDamage>();
        animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    // OnEnable được gọi khi đối tượng active (bao gồm cả từ pool)
    private void OnEnable()
    {
        // Bắt đầu timer để deactive
        StartCoroutine(DeactivateAfterTime(lifetime));

        // FIX: Tu dong kiem tra trang thai Piercing ngay khi spawn
        // --> dam bao sprite duoc set dung ngay lap tuc, ke ca khi PlayerGun chua kip goi SetPiercing
        // --> nhu vay tat ca dan dc spawn khi PiercingPower active se co hinh dung tuong ung chu ko dung hinh mac dinh

        if (PiercingPowerManager.Instance != null)
        {
            SetPiercing(PiercingPowerManager.Instance.IsActive);
        }
    }

    private void Update()
    {
        // Logic di chuyển
        transform.position += moveDirection * (speed * Time.deltaTime);
    }

    public void SetHuong(Vector3 direction)
    {
        moveDirection = direction.normalized;

        // Tinh goc dua tren huong di chuyen
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg; // Mathf.Atan trả về radian, nhân với Rad2Deg để chuyển sang độ
        // Ap dung goc xoay, cung voi do lech da thiet lap
        transform.rotation = Quaternion.Euler(0f, 0f, angle + rotationOffset); // rotationOffset de dieu chinh huong cua sprite (-90 cho sprite dan - xem file sprite asset de check) 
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
        
        // FIX: Disable Animator neu co, de tranh viec Animator override sprite
        if (animator != null)
        {
            animator.enabled = !piercingEnabled;
        }

        if (sr != null)
        {
            // Thay doi sprite thay vi mau sac
            if (piercingEnabled)
            {
                // Chi thay doi neu co sprite piercing, tranh bi mat hinh
                if (piercingSprite != null) sr.sprite = piercingSprite;
            }
            else
            {
                // Tra ve sprite thuong
                if (normalSprite != null) sr.sprite = normalSprite;
            }
        }
    }
}
