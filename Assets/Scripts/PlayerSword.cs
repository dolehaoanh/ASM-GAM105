using UnityEngine;

public class PlayerSword : MonoBehaviour
{
    [Header("Visuals")]
    public float speed; // Toc do quay cua kiem

    // --- BIEN MOI ---
    private WeaponDamage weaponDamage; // Tham chieu den component sat thuong

    private void Awake()
    {
        // Lay tham chieu den component WeaponDamage tren cung object nay
        weaponDamage = GetComponent<WeaponDamage>();
    }

    void Update()
    {
        // Logic quay kiem (thay Lap day)
        transform.rotation *= Quaternion.AngleAxis(speed * Time.deltaTime, Vector3.back);
    }

    // --- PHUONG THUC PUBLIC DE PLAYERCONTROLLER GOI ---
    public void UpdateDamage(float playerAttackStat)
    {
        if (weaponDamage == null)
        {
            Debug.LogWarning("PlayerSword khong tim thay component WeaponDamage.");
            return;
        }

        // --- LOGIC KIEM TRA INSTANT KILL MODE ---
        // Kiem tra xem che do Instant Kill trong GameManager co dang bat ko
        if (GameManagerGAM105.Instance != null && GameManagerGAM105.Instance.instantKillMode)
        {
            // Neu co, gan sat thuong cuc lon de giet ke dich ngay lap tuc
            weaponDamage.damage = 999999f;
        }
        else
        {
            // Neu khong, su dung sat thuong binh thuong tu chi so ATK cua Player
            weaponDamage.damage = playerAttackStat;
        }
    }
}
