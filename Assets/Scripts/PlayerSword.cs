using UnityEngine;

public class PlayerSword : MonoBehaviour
{
    [Header("Visuals")]
    public float speed; // Toc do quay cua sword

    // --- BIEN MOI ---
    private WeaponDamage _weaponDamage; // Tham chieu den component sat thuong cu
    private SwordDamage _swordDamage;   // [NEW] Tham chieu den component sat thuong moi

    private void Awake()
    {
        // Lay tham chieu den cac component WeaponDamage/SwordDamage tren cung object nay
        _weaponDamage = GetComponent<WeaponDamage>();
        _swordDamage = GetComponent<SwordDamage>();
    }

    void Update()
    {
        // Logic quay kiem (thay Lap day)
        transform.rotation *= Quaternion.AngleAxis(speed * Time.deltaTime, Vector3.back);
    }

    // --- PHUONG THUC PUBLIC DE PLAYER CONTROLLER GOI ---
    public void UpdateDamage(float playerAttackStat)
    {
        // --- LOGIC KIEM TRA INSTANT KILL MODE ---
        var gameManager = GameManagerGam105.Instance;
        bool isInstantKill = (gameManager && gameManager.instantKillMode);

        // Uu tien cap nhat SwordDamage neu co
        if (_swordDamage != null)
        {
            _swordDamage.forceInstantKill = isInstantKill;
            // Khong can set damage vi no tu tinh theo HP ke dich
        }

        // Van giu ho tro cho WeaponDamage neu no ton tai (fallback)
        if (_weaponDamage != null)
        {
            if (isInstantKill)
            {
                _weaponDamage.damage = 999999f;
            }
            else
            {
                _weaponDamage.damage = playerAttackStat;
            }
        }
        
        if (_weaponDamage == null && _swordDamage == null)
        {
             Debug.Log("PlayerSword does not find any damage component (WeaponDamage or SwordDamage).");
        }
    }
}
