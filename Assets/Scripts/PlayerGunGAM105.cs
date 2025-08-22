using UnityEngine;

public class PlayerGunGAM105 : MonoBehaviour
{
    #region Fields - Khai bao bien
    [Header("References - Tham chieu")]
    [SerializeField] private SpriteRenderer gunSpriteRenderer;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject ghostBulletPrefab; // NEW: assign in Inspector
    [SerializeField] private AudioSource gunShotAudio;

    [Header("Gun Stats - Thong so sung")]
    [SerializeField] private float fireRate = 0.15f;
    [SerializeField] private int maxAmmo = 30;

    [Header("Gun Visuals - Hinh anh sung")]
    [SerializeField] private Sprite[] gunSprites;

    // Bien private de kiem soat trang thai
    private float nextFireTime = 0f;
    private int currentAmmo;
    private PlayerController playerController;
    #endregion

    #region Unity Lifecycle - Vong doi Unity
    private void Start()
    {
        // Luu lai tham chieu de toi uu hieu nang
        playerController = GetComponentInParent<PlayerController>();
        if (gunSpriteRenderer == null)
        {
            gunSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        currentAmmo = maxAmmo;
    }

    private void Update()
    {
        // Goi mot ham duy nhat de xu ly tat ca input, giup code gon gang
        HandleAllInputs();
    }
    #endregion

    #region Input & Logic Handlers - Xu ly Logic va Input
    private void HandleAllInputs()
    {
        // --- FIX: Tinh toan huong nham mot lan duy nhat o day ---
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;
        Vector3 aimDirection = (mousePosition - transform.position);

        // Viec nham ban luon duoc thuc hien, truyen huong da tinh toan vao
        HandleAiming(aimDirection);

        // Kiem tra input ban, truyen huong da tinh toan vao
        if (Input.GetMouseButton(0))
        {
            Fire(aimDirection);
        }

        // --- Shoot ghost bullet when F is pressed ---
        if (Input.GetKeyDown(KeyCode.F))
        {
            FireGhost(aimDirection);
        }

        // Kiem tra input thay dan
        if (Input.GetMouseButtonDown(1))
        {
            Reload();
        }

        // Kiem tra input doi sung
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ChangeGunSprite();
        }
    }

    private void HandleAiming(Vector3 aimDirection)
    {
        // Khong can tinh toan lai huong o day, chi can su dung
        transform.rotation = Quaternion.LookRotation(Vector3.forward, aimDirection.normalized);

        // Cap nhat hinh anh cua sung (lat sprite, thu tu hien thi)
        UpdateGunVisuals(aimDirection.normalized);
    }

    private void UpdateGunVisuals(Vector3 normalizedAimDirection)
    {
        // Lat sprite cua sung dua tren huong nham
        if (normalizedAimDirection.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (normalizedAimDirection.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        // Dieu chinh thu tu hien thi de sung nam truoc hoac sau player
        if (Input.GetAxisRaw("Vertical") > 0)
        {
            gunSpriteRenderer.sortingOrder = -1; // Nam sau player
        }
        else
        {
            gunSpriteRenderer.sortingOrder = 0; // Nam truoc player
        }
    }
    #endregion

    #region Gun Actions - Hanh dong cua sung
    private void Fire(Vector3 fireDirection)
    {
        // Kiem tra xem da den luc ban phat tiep theo chua
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;

        // Tao vien dan va thiet lap thong so
        GameObject bulletObject = Instantiate(bulletPrefab, bulletSpawnPoint.position, Quaternion.identity);
        
        BulletGAM105 bulletMovement = bulletObject.GetComponent<BulletGAM105>();
        WeaponDamage bulletDamage = bulletObject.GetComponent<WeaponDamage>();

        // Thiet lap huong di chuyen cho dan (su dung huong da duoc truyen vao)
        if (bulletMovement != null)
        {
            bulletMovement.SetHuong(fireDirection);
        }

        // Thiet lap sat thuong cho dan
        if (bulletDamage != null)
        {
            float damageToDeal = 5f; // Sat thuong mac dinh
            if (GameManagerGAM105.Instance != null && GameManagerGAM105.Instance.instantKillMode)
            {
                damageToDeal = 999999f;
            }
            else if (playerController != null)
            {
                damageToDeal = playerController.atk;
            }
            // Gan sat thuong vao bien public cua component WeaponDamage
            bulletDamage.damage = damageToDeal;
        }

        // Phat am thanh ban
        if (gunShotAudio != null)
        {
            gunShotAudio.Play();
        }
    }

    // --- Fire ghost bullet that passes through everything ---
    private void FireGhost(Vector3 fireDirection)
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireRate;

        if (ghostBulletPrefab == null) return; // Safety check

        GameObject bulletObject = Instantiate(ghostBulletPrefab, bulletSpawnPoint.position, Quaternion.identity);

        GhostBulletGAM105 ghostBullet = bulletObject.GetComponent<GhostBulletGAM105>();
        if (ghostBullet != null)
        {
            ghostBullet.SetHuong(fireDirection);
        }

        if (gunShotAudio != null)
        {
            gunShotAudio.Play();
        }
    }

    private void Reload()
    {
        if (currentAmmo < maxAmmo)
        {
            currentAmmo = maxAmmo;
            // Co the them am thanh hoac hieu ung UI o day
        }
    }

    private void ChangeGunSprite()
    {
        if (gunSprites == null || gunSprites.Length == 0) return;

        int randomIndex = Random.Range(0, gunSprites.Length);
        gunSpriteRenderer.sprite = gunSprites[randomIndex];
    }
    #endregion
}