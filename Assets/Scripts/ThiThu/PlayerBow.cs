using UnityEngine;

public class PlayerBow : MonoBehaviour
{
    [Header("References (Tham chieu)")]
    [SerializeField] private Transform arrowSpawnPoint;
    [SerializeField] private GameObject arrowPrefab; // Keo prefab Mui ten vao day
    [SerializeField] private AudioClip bowShotAudioClip;

    [Header("Weapon Stats")]
    [SerializeField] private float fireRate = 0.8f; // Cung ban cham hon sung
    [SerializeField] private float knockbackForce = 10f; // Luc day lui cua mui ten
    [SerializeField] private float minFireRate = float.Epsilon; // Gia tri fire rate toi thieu

    private float nextFireTime = 0f;
    private PlayerController playerController;

    private void Start()
    {
        playerController = GetComponentInParent<PlayerController>();
    }

    private void Update()
    {
        HandleAiming();
        if (Input.GetMouseButton(0))
        {
            Fire();
        }
    }

    void HandleAiming()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 aimDirection = (mousePosition - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(Vector3.forward, aimDirection);
    }

    public void ApplyFireRateMultiplier(float multiplier)
    {
        // Nhan fire rate voi he so de giam theo cap so nhan
        fireRate *= multiplier;
        // Dam bao fireRate khong giam xuong duoi muc toi thieu
        fireRate = Mathf.Max(fireRate, minFireRate);
        Debug.Log("Bow fire rate updated to: " + fireRate);
    }

    void Fire()
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireRate;

        GameObject arrowObject = Instantiate(arrowPrefab, arrowSpawnPoint.position, Quaternion.identity);
        
        ProjectileMover arrowMovement = arrowObject.GetComponent<ProjectileMover>();
        WeaponDamage arrowDamage = arrowObject.GetComponent<WeaponDamage>();

        if (arrowMovement != null)
        {
            arrowMovement.SetHuong(transform.up); // Ban theo huong cua cung
            arrowMovement.SetKnockback(knockbackForce, transform.up); // GAN LUC DAY LUI
        }

        if (arrowDamage != null)
        {
            // --- LOGIC MOI: Kiem tra che do Instant Kill ---
            if (GameManagerGam105.Instance != null && GameManagerGam105.Instance.instantKillMode)
            {
                // Neu che do kich hoat, gan sat thuong cuc lon
                arrowDamage.damage = 999999f;
            }
            else
            {
                // Neu khong, tinh sat thuong binh thuong
                arrowDamage.damage = playerController.Atk * 1.5f; // Vi du: Cung gay them sat thuong
            }
        }

        if (bowShotAudioClip != null)
        {
            AudioSource.PlayClipAtPoint(bowShotAudioClip, transform.position);
        }
    }
}