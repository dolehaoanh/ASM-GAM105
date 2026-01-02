using UnityEngine;

/// <summary>
/// A power-up item that activates the Player's sword.
/// </summary>
public class SwordPowerUp : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Tim component WeaponSwitcher tren Player
            WeaponSwitcher weaponSwitcher = collision.GetComponent<WeaponSwitcher>(); // Kiem tra tren chinh object Player truoc
            if (weaponSwitcher == null)
            {
                weaponSwitcher = collision.GetComponentInChildren<WeaponSwitcher>();
            }

            if (weaponSwitcher != null)
            {
                // Kich hoat kiem
                weaponSwitcher.ActivateSword();
                
                // Huy object power-up nay sau khi nhat
                Destroy(gameObject);
            }
        }
    }
}
