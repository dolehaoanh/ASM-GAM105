using UnityEngine;

public class PlayerGunGAM105 : MonoBehaviour
{
    public SpriteRenderer sr;
    // SAO LUU CODE: private readonly float _rotateOffset = 180f;

    [Header("Gun Visuals")] // --- HEADER MOI ---
    [SerializeField] private Sprite[] gunSprites;

    [SerializeField] private Transform firePos;
    [SerializeField] private float fireRate = 0.15f; // khoang thoi gian giua cac shots
    [SerializeField] private int maxAmmo = 30;
    private float _nextFire = 0f;
    private int _currentAmmo;

    public Transform bulletPosGAM105; //vi tri vien dan sinh ra
    public GameObject bulletGAM105; // vien dan

    public AudioSource gunShotAudio; // Assign in Inspector !

    void Start()
    {
        _currentAmmo = maxAmmo;
        sr = GetComponentInChildren<SpriteRenderer>(); //Lay SpriteRenderer cua Child Object
    }
    void Update()
    {
        // --- THEM LOGIC MOI DE DOI SPRITE SUNG ---
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ChangeGunSprite();
        }

        //Xoay huong sung the vi tri chuot

        Vector3 mousePosition =
        Camera.main.ScreenToWorldPoint(Input.mousePosition); //Convert tu toa do man hinh sang toa do the gioi

        mousePosition.z = 0;
        Vector3 gunDirection = mousePosition - transform.position;
        gunDirection.Normalize();
        transform.rotation = Quaternion.LookRotation(Vector3.forward, gunDirection);

        //Lat sung (Flip X) trai phai
        if (gunDirection.x > 0) transform.localScale = new Vector3(1, 1, 1);
        if (gunDirection.x < 0) transform.localScale = new Vector3(-1, 1, 1);


        //lat sung xuong duoi khi di chuyen len tren
        if (Input.GetAxisRaw("Vertical") > 0) sr.sortingOrder = -1;
        if (Input.GetAxisRaw("Vertical") < 0 || Input.GetAxisRaw("Horizontal") != 0) sr.sortingOrder = 0;

        if (Input.GetMouseButton(0) && Time.time > _nextFire)
        {
            _nextFire = Time.time + fireRate;

            GameObject b = Instantiate(bulletGAM105, bulletPosGAM105.position, Quaternion.identity);
          
            gunDirection.Normalize();
            gunDirection.z = 0;

            b.GetComponent<BulletGAM105>().SetHuong(gunDirection);

            // FIX: Check for instant kill mode
            if (GameManagerGAM105.Instance != null && GameManagerGAM105.Instance.instantKillMode)
            {
                // In instant kill mode, give the bullet a huge damage value
                b.GetComponent<BulletGAM105>().SetDamage(999999f);
            }
            else
            {
                // Normal mode: use the player's actual attack stat
                float playerDamage = 5f;
                PlayerController pc = GetComponentInParent<PlayerController>();
                if (pc != null)
                    playerDamage = pc.atk;

                b.GetComponent<BulletGAM105>().SetDamage(playerDamage);
            }

            if (gunShotAudio != null)
                gunShotAudio.Play();
        }
        Reload();
    }

    // --- THEM PHUONG THUC MOI DE THUC HIEN DOI SPRITE ---
    private void ChangeGunSprite()
    {
        // Kiem tra xem mang gunSprites co ton tai va co phan tu khong
        if (gunSprites != null && gunSprites.Length > 0)
        {
            // Chon mot sprite ngau nhien tu mang
            int randomIndex = Random.Range(0, gunSprites.Length);
            // Gan sprite moi cho SpriteRenderer cua sung
            sr.sprite = gunSprites[randomIndex];
        }
    }

    void Reload()
    {
        if (Input.GetMouseButtonDown(1) && _currentAmmo < maxAmmo)
        {
            _currentAmmo = maxAmmo;
        }
    }

    //SAO LUU CODE:
    // void RotateGun()
    // {
    //     if (Input.mousePosition.x < 0 || Input.mousePosition.y < 0 || Input.mousePosition.x > Screen.width ||
    //         Input.mousePosition.y > Screen.height)
    //     {
    //         return;
    //         
    //     }
    //
    //     if (Camera.main != null)
    //     {
    //         Vector3 displacement = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
    //         float angle = Mathf.Atan2(displacement.y, displacement.x) * Mathf.Rad2Deg;
    //         transform.rotation = Quaternion.Euler(0f, 0f, angle - _rotateOffset);
    //         if (angle < -90 || angle > 90)
    //         {
    //             transform.localScale = new Vector3(1f, 1f, 1f);
    //         }
    //         else
    //         {
    //             transform.localScale = new Vector3(1f, -1f, 1f);
    //         }
    //     }
    // }
    // void Fire()
    // {
    //     if (Input.GetMouseButtonDown(0) && _currentAmmo > 0 && Time.time > _nextFire)
    //     {
    //         _nextFire = Time.time + fireRate;
    //         _currentAmmo--;
    //         
    //         Quaternion bulletRotation = transform.rotation; // Or however you determine the gun's facing
    //         Instantiate(bulletPrefabs, firePos.position, bulletRotation);
    //         
    //         //Instantiate(bulletPrefabs, firePos.position, firePos.rotation);
    //     }
    // }
}
