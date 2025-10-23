using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [Tooltip("The amount of coins this pickup is worth.")]
    public int coinValue = 1;

    [Tooltip("Sound effect to play on pickup.")]
    [SerializeField] private AudioClip pickupSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object that entered the trigger is the player
        if (other.CompareTag("Player"))
        {
            // Notify the GameManager that a coin has been collected
            if (GameManagerGam105.Instance != null)
            {
                GameManagerGam105.Instance.AddCoin(coinValue);
            }

            // Play a sound effect if one is assigned
            if (pickupSound != null)
            {
                // Play sound at the coin's position so it's not cut off when the object is destroyed
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }

            // Destroy the coin object
            Destroy(gameObject);
        }
    }
}
