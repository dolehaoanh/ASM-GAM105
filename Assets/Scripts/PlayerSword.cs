using UnityEngine;

public class PlayerSword : MonoBehaviour
{
    [Header("Visuals")]
    public float speed; // Toc do quay cua sword

    // --- BIEN MOI ---
    private WeaponDamage _weaponDamage; // Tham chieu den component sat thuong

    private void Awake()
    {
        // Lay tham chieu den component WeaponDamage tren cung object nay
        _weaponDamage = GetComponent<WeaponDamage>();
    }

    void Update()
    {
        // Logic quay kiem (thay Lap day)
        transform.rotation *= Quaternion.AngleAxis(speed * Time.deltaTime, Vector3.back);
    }

    // --- PHUONG THUC PUBLIC DE PLAYER CONTROLLER GOI ---
    public void UpdateDamage(float playerAttackStat)
    {
        if (!_weaponDamage)
        {
            Debug.Log("PlayerSword does not find the component WeaponDamage.");
            return;
        }

        // --- LOGIC KIEM TRA INSTANT KILL MODE ---
        // Kiem tra xem che do Instant Kill trong GameManager co dang bat ko
        var gameManager = GameManagerGam105.Instance;
        if (gameManager&& gameManager.instantKillMode)
        {
            // Neu co, gan sat thuong cuc lon de giet ke dich ngay lap tuc
            _weaponDamage.damage = 999999f;
        }
        else
        {
            // Neu khong, su dung sat thuong binh thuong tu chi so ATK cua Player
            _weaponDamage.damage = playerAttackStat;
        }
    }
}
