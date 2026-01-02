using UnityEngine;
using UnityEngine.UI;                 
using System;                         

public class WeaponSwitcher : MonoBehaviour
{
    public GameObject gunWeaponObject;
    public GameObject bowWeaponObject;
    public GameObject swordWeaponObject; // [NEW] Reference to Sword
    
    // public Image bowIconUI; // XOA DONG NAY, UI se do UIManager quan ly
    
    private bool isBowEquipped = false;

    // --- EVENT DE THONG BAO CHO UIMANAGER ---
    public event Action<bool> OnWeaponSwitched; // true = bow, false = gun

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
        if (gunWeaponObject != null) gunWeaponObject.SetActive(true);
        if (bowWeaponObject != null) bowWeaponObject.SetActive(false);
        if (swordWeaponObject != null) swordWeaponObject.SetActive(false);
        
        // if (bowIconUI != null) bowIconUI.enabled = false; // XOA DONG NAY
        isBowEquipped = false;
        OnWeaponSwitched?.Invoke(false); // Thong bao rang Sung da duoc trang bi
    }

    void SwitchToBow()
    {
        // if (gunWeaponObject != null) gunWeaponObject.SetActive(false); // FIX: Keep gun active
        if (bowWeaponObject != null) bowWeaponObject.SetActive(true);
        if (swordWeaponObject != null) swordWeaponObject.SetActive(false);

        // if (bowIconUI != null) bowIconUI.enabled = true; // XOA DONG NAY
        isBowEquipped = true;
        OnWeaponSwitched?.Invoke(true); // Thong bao rang Cung da duoc trang bi
    }

    // [NEW] Method to activate sword from PowerUp
    public void ActivateSword()
    {
        // if (gunWeaponObject != null) gunWeaponObject.SetActive(false); // FIX: Keep gun active
        if (bowWeaponObject != null) bowWeaponObject.SetActive(false);
        if (swordWeaponObject != null) swordWeaponObject.SetActive(true);
        
        isBowEquipped = false; // Reset state
        // Optional: Notify UI if needed, but for now we keep it simple
    }
}
