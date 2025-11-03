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
        if (sr != null)
        {
            // Thay doi sprite thay vi mau sac
            sr.sprite = piercingEnabled ? piercingSprite : normalSprite;
        }
    }
}
