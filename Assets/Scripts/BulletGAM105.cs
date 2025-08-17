using Unity.Collections;
using UnityEngine;

public class BulletGAM105 : MonoBehaviour
{
    // Vector huong (direction) xac dinh huong di chuyen cua dan
    // Gia tri nay duoc truyen vao tu script PlayerGunGAM105 luc tao dan
    // Cac buoc:
    // 1. Khi nguoi choi ban, PlayerGunGAM105 tinh toan huong sung (gunDirection) dua tren vi tri chuot va vi tri player
    // 2. PlayerGunGAM105 tao vien dan moi va goi SetHuong(gunDirection) de gan huong di chuyen cho dan
    // 3. BulletGAM105 luu lai vector huong nay va su dung de di chuyen dan trong Update()
    Vector3 huong;
    private float damage; // Set khi tạo đạn
    // FIX: Tang toc do dan de di chuyen nhanh hon
    public float speed = 25f; 
    private void Start()
    {
    // Dat tag de dong bo voi Sword (PlayerBullet)
    gameObject.tag = "PlayerBullet";
        Destroy(gameObject, 3f); // Huỷ đạn sau 3 giây để tối ưu hóa
    }

    void Update()
    {
        // Di chuyen dan theo huong da duoc gan luc tao dan
        transform.Translate(huong * speed * Time.deltaTime);
    }

    // Ham nay duoc goi tu trong PlayerGunGAM105 luc tao dan
    // x chinh la vector huong (gunDirection) tinh tu player den vi tri chuot
    public void SetHuong(Vector3 x)
    {
        huong = x;
    }

    // Hàm để gán damage cho viên đạn khi tạo ra
    public void SetDamage(float dmg)
    {
        damage = dmg;
    }

    // Xử lý va chạm với enemy
    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyLGD enemy = collision.GetComponent<EnemyLGD>() ?? collision.GetComponentInParent<EnemyLGD>();
        if (enemy != null)
        {
            // Destroy enemy ngay lap tuc: 
            // enemy.Die();
            enemy.TakeDamage(damage);
            enemy.OnHitByBullet();
            Destroy(gameObject);
        }
    }
}
