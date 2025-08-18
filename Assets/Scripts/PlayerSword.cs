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
        // Giu lai logic quay kiem
        transform.rotation *= Quaternion.AngleAxis(speed * Time.deltaTime, Vector3.back);
    }

    // --- PHUONG THUC PUBLIC MOI DE PLAYERCONTROLLER GOI ---
    public void UpdateDamage(float playerAttackStat)
    {
        if (weaponDamage == null)
        {
            Debug.LogWarning("PlayerSword khong tim thay component WeaponDamage.");
            return;
        }

        weaponDamage.damage = playerAttackStat;
    }
}
