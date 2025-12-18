using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RapidFirePickup : MonoBehaviour
{
    [Tooltip("Thoi gian buff, 0 = vô tận")]
    public float durationInSeconds = 8f;

    [Header("Am thanh")]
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

        if (RapidFirePowerManager.Instance == null)
        {
            Debug.LogWarning("Không tìm thấy RapidFirePowerManager trong scene!");
        }
        else
        {
            RapidFirePowerManager.Instance.Enable(durationInSeconds);
        }

        // Phat am thanh khi nhan pickup neu da duoc gan
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, volume);
        }

        Destroy(gameObject);
    }
}
