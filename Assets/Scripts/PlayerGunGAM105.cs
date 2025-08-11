using UnityEngine;

public class PlayerGunGAM105 : MonoBehaviour
{
    public SpriteRenderer sr;
    // SAO LUU CODE: private readonly float _rotateOffset = 180f;

    [SerializeField] private Transform firePos;
    [SerializeField] private GameObject bulletPrefabs;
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

            //Tao vien dan 'b'
            GameObject b = Instantiate(bulletGAM105, bulletPosGAM105.position, Quaternion.identity);
          
            gunDirection.Normalize();
            gunDirection.z = 0;

            // !QUAN TRONG! - Dong duoi day duoc goi tu 'b' tao tu BulletGAM105 de truyen gunDirection vao SetHuong()!
            b.GetComponent<BulletGAM105>().SetHuong(gunDirection);

            // Lấy damage hiện tại của player
            float playerDamage = 5f; //C# yeu cau bien cuc bo phai duoc assign day du truoc khi su dung ko thi se bao loi! (ke ca khi pc = null)
            PlayerController pc = GetComponentInParent<PlayerController>();
            if (pc != null)
                playerDamage = pc.atk; // gan pc atk dam value hien tai vao

            b.GetComponent<BulletGAM105>().SetDamage(playerDamage);

            // Play am thanh gun shot
            if (gunShotAudio != null)
                gunShotAudio.Play();
        }
        // SAO LUU CODE:
        // RotateGun();
        // Fire();
        Reload();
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
