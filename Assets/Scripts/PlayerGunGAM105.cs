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
    private Camera mainCamera;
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

        // Find the main camera in the scene
        mainCamera = Camera.main;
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
        // --- Tinh toan huong nham mot lan duy nhat o day ---
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;
        Vector3 aimDirection = (mousePosition - transform.position).normalized;

        // Viec nham ban luon duoc thuc hien, truyen huong da tinh toan vao
        HandleAiming(aimDirection);

        // Kiem tra input ban
        if (Input.GetMouseButton(0))
        {
            // --- FIX: Pass the mouse position to the Fire method ---
            Fire(mousePosition);
        }

        // --- Shoot ghost bullet when F is pressed ---
        if (Input.GetKeyDown(KeyCode.F))
        {
            // --- FIX: Pass the mouse position to the FireGhost method ---
            FireGhost(mousePosition);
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
    private void Fire(Vector3 mousePosition) // The mousePosition parameter is now ignored, but we can leave it for now
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireRate;

        // --- FIX: Spawn the bullet with no rotation, just like the original code ---
        GameObject bulletObject = ObjectPooler.Instance.SpawnFromPool("PlayerBullet", bulletSpawnPoint.position, Quaternion.identity);
    
        if (bulletObject == null) return;

        // --- NO LONGER NEEDED: The bullet now handles its own direction ---
        // BulletGam105 bulletMovement = bulletObject.GetComponent<BulletGam105>();
        // if (bulletMovement != null)
        // {
        //     Vector3 fireDirection = (mousePosition - bulletSpawnPoint.position).normalized;
        //     bulletMovement.SetHuong(fireDirection);
        // }

        // --- The rest of the code remains the same ---
        WeaponDamage bulletDamage = bulletObject.GetComponent<WeaponDamage>();
        if (bulletDamage != null)
        {
            float damageToDeal = 5f;
            if (GameManagerGam105.Instance != null && GameManagerGam105.Instance.instantKillMode)
            {
                damageToDeal = 999999f;
            }
            else if (playerController != null)
            {
                damageToDeal = playerController.Atk;
            }
            bulletDamage.damage = damageToDeal;
        }

        if (gunShotAudio != null)
        {
            gunShotAudio.Play();
        }
    }

    // --- You should apply a similar simplification to FireGhost if needed ---
    private void FireGhost(Vector3 mousePosition)
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireRate;

        if (ghostBulletPrefab == null) return; // Safety check

        GameObject bulletObject = Instantiate(ghostBulletPrefab, bulletSpawnPoint.position, Quaternion.identity);

        GhostBulletGam105 ghostBullet = bulletObject.GetComponent<GhostBulletGam105>();
        if (ghostBullet != null)
        {
            // --- FIX: Calculate direction from the bullet's actual spawn point to the mouse ---
            Vector3 fireDirection = (mousePosition - bulletSpawnPoint.position).normalized;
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