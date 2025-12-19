using UnityEngine;

public class PlayerGunGAM105 : MonoBehaviour
{
    #region Fields - Khai bao bien
    [Header("References - Tham chieu")]
    [SerializeField] private SpriteRenderer gunSpriteRenderer;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject ghostBulletPrefab; //assign qua Inspector
    [SerializeField] private AudioClip gunShotAudioClip; // THAY DOI: Tu AudioSource sang AudioClip để tiếng súng bắn của viên đạn trước không cắt ngang tiếng của viên đạn sau

    [Header("Gun Stats - Thong so sung")]
    [SerializeField] private float fireRate = 0.55f;
    [SerializeField] private float rapidFireRate = 0.05f; // Fire rate khi rapid fire o trang thai active
    [SerializeField] private int maxAmmo = 30;
    [SerializeField] private float minFireRate = float.Epsilon; // Gia tri fire rate toi thieu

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

        // Tìm camera chính trong scene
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
            // Truyền vị trí chuột vào phương thức Fire
            Fire(mousePosition);
        }

        // Bắn đạn GhostBullet khi nhấn F
        if (Input.GetKeyDown(KeyCode.F))
        {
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

    // --- PHUONG THUC MOI DE TANG TOC DO BAN ---
    public void ApplyFireRateMultiplier(float multiplier)
    {
        // Nhan fire rate voi he so de giam theo cap so nhan
        fireRate *= multiplier;
        // Dam bao fireRate khong giam xuong duoi muc toi thieu
        fireRate = Mathf.Max(fireRate, minFireRate);
        Debug.Log("Fire rate tăng thành: " + fireRate);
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
    private void Fire(Vector3 mousePosition)
    {
        if (Time.time < nextFireTime) return;
        
        // Check if rapid fire is active and use rapid fire rate
        float currentFireRate = fireRate;
        if (RapidFirePowerManager.Instance != null && RapidFirePowerManager.Instance.IsActive)
        {
            currentFireRate = rapidFireRate;
        }
        
        nextFireTime = Time.time + currentFireRate;

        // Spawn bullet ko quan tâm đến rotation
        GameObject bulletObject = ObjectPooler.Instance.SpawnFromPool("PlayerBullet", bulletSpawnPoint.position, Quaternion.identity);
    
        if (bulletObject == null) return;

        // Cùng logic với đạn Ghost
        BulletGam105 bulletMovement = bulletObject.GetComponent<BulletGam105>();
        WeaponDamage bulletDamage = bulletObject.GetComponent<WeaponDamage>();

        // Kiem tra va kich hoat che do dan xuyen thau
        if (PiercingPowerManager.Instance != null && PiercingPowerManager.Instance.IsActive)
        {
            // Bao cho bullet biet no la dan xuyen (de doi mau)
            if (bulletMovement != null) bulletMovement.SetPiercing(true);
            // Khong pha huy dan khi va cham (de xuyen qua)
            if (bulletDamage != null) bulletDamage.destroyOnHit = false;
        }
        else
        {
            // Dat lai trang thai mac dinh neu khong co power-up
            if (bulletMovement != null) bulletMovement.SetPiercing(false);
            if (bulletDamage != null) bulletDamage.destroyOnHit = true;
        }

        if (bulletMovement != null)
        {
            // Tính toán hướng bắn từ điểm spawn của đạn đến vị trí chuột
            Vector3 fireDirection = (mousePosition - bulletSpawnPoint.position).normalized;
            bulletMovement.SetHuong(fireDirection);
        }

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
            // FIX: Dat pool tag de WeaponDamage tra ve pool thay vi destroy
            bulletDamage.poolTag = "PlayerBullet";
        }

        if (gunShotAudioClip != null)
        {
            AudioSource.PlayClipAtPoint(gunShotAudioClip, transform.position);
        }
    }
    private void FireGhost(Vector3 mousePosition)
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireRate;

        if (ghostBulletPrefab == null) return; // Kiểm tra null để tránh lỗi

        GameObject bulletObject = Instantiate(ghostBulletPrefab, bulletSpawnPoint.position, Quaternion.identity);

        GhostBulletGam105 ghostBullet = bulletObject.GetComponent<GhostBulletGam105>();
        if (ghostBullet != null)
        {
            // Tính hướng bắn từ điểm spawn của đạn đến vị trí chuột
            Vector3 fireDirection = (mousePosition - bulletSpawnPoint.position).normalized;
            ghostBullet.SetHuong(fireDirection);
        }

        if (gunShotAudioClip != null)
        {
            AudioSource.PlayClipAtPoint(gunShotAudioClip, transform.position);
        }
    }

    private void Reload()
    {
        if (currentAmmo < maxAmmo)
        {
            currentAmmo = maxAmmo;
            // GĐ2: Thêm âm thanh / hiệu ứng UI ở đây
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