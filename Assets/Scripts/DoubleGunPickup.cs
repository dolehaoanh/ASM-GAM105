using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DoubleGunPickup : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] [Range(0f, 1f)] private float volume = 1f;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (DoubleGunPowerManager.Instance == null)
        {
            Debug.LogWarning("DoubleGunPowerManager not found in scene!");
        }
        else
        {
            DoubleGunPowerManager.Instance.Enable();
        }

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, volume);
        }

        Destroy(gameObject);
    }
}
