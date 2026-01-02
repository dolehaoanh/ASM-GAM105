using UnityEngine;

/// <summary>
/// A power-up item that activates the Player's sword.
/// </summary>
public class SwordPowerUp : MonoBehaviour
{
    [Header("UI Settings")]
    [Tooltip("If assigned, this prefab will be instantiated into the PowerUpTray layout.")]
    public GameObject uiIconPrefab;

    [Tooltip("Fallback: Sprite to use if no prefab is assigned.")]
    public Sprite iconSprite;
    public Color iconColor = Color.white;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Tim component WeaponSwitcher tren Player
            WeaponSwitcher weaponSwitcher = collision.GetComponent<WeaponSwitcher>();
            if (weaponSwitcher == null)
            {
                weaponSwitcher = collision.GetComponentInChildren<WeaponSwitcher>();
            }

            if (weaponSwitcher != null)
            {
                // Kich hoat kiem
                weaponSwitcher.ActivateSword();
                
                // --- Add icon to UI Tray ---
                if (PowerUpTray.Instance != null)
                {
                    // Option 1: Instantiate Prefab (Preferred by User)
                    if (uiIconPrefab != null)
                    {
                        Instantiate(uiIconPrefab, PowerUpTray.Instance.transform);
                    }
                    // Option 2: Register Sprite dynamically (Fallback)
                    else if (iconSprite != null)
                    {
                        PowerUpTray.Instance.RegisterPowerUp(iconSprite, iconColor);
                    }
                }

                // Huy object power-up nay sau khi nhat
                Destroy(gameObject);
            }
        }
    }
}
