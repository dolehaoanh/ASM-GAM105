using UnityEngine;
// using UnityEngine.UI; // Khong can thiet nua

public class WeaponSwitcher : MonoBehaviour
{
    // --- THEM EVENT MOI ---
    // Event nay se thong bao cho cac script khac khi vu khi thay doi
    // bool = true neu la Cung, bool = false neu la Sung
    public static event System.Action<bool> OnWeaponSwitched;

    [Header("Thiet lap Vu khi")]
    [Tooltip("GameObject chua Sung")]
    [SerializeField] private GameObject gunWeaponObject;
    [Tooltip("GameObject chua Cung")]
    [SerializeField] private GameObject bowWeaponObject;

    // --- TAM XOA MAY DONG NAY DE KIEM TRA LOGIC MOI ---
    // [Header("Thiet lap UI")]
    // [Tooltip("Icon cua Cung tren UI")]
    // [SerializeField] private Image bowIconUI;

    // Bien de luu trang thai
    private bool isBowEquipped = false;

    void Start()
    {
        // Thiet lap trang thai ban dau
        SwitchToGun();
    }

    void Update()
    {
        // Kiem tra input de doi vu khi
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            if (isBowEquipped)
            {
                SwitchToGun();
            }
            else
            {
                SwitchToBow();
            }
        }
    }

    void SwitchToGun()
    {
        gunWeaponObject.SetActive(true);
        bowWeaponObject.SetActive(false);
        // if (bowIconUI != null) bowIconUI.enabled = false; // XOA DONG NAY
        isBowEquipped = false;
        OnWeaponSwitched?.Invoke(false); // Thong bao rang Sung da duoc trang bi
    }

    void SwitchToBow()
    {
        gunWeaponObject.SetActive(false);
        bowWeaponObject.SetActive(true);
        // if (bowIconUI != null) bowIconUI.enabled = true; // XOA DONG NAY
        isBowEquipped = true;
        OnWeaponSwitched?.Invoke(true); // Thong bao rang Cung da duoc trang bi
    }
}