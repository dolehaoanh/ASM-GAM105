using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PiercingPickup : MonoBehaviour
{
    [Tooltip("Thời gian buff, 0 = vô tận")]
    public float durationInSeconds;

    [Header("Audio")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] [Range(0f, 1f)] private float volume = 1f;

    private void Reset()
    {
        // Đảm bảo tương tác dạng Trigger
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return; // Chỉ tương tác với Player (dấu ! là để tránh lỗi NullReference nếu không có tag)

        if (PiercingPowerManager.Instance == null)
        {
            Debug.LogWarning("Không tìm thấy PiercingPowerManager trong scene! (thêm vào GO bất kỳ để fix)");
        }
        else
        {
            PiercingPowerManager.Instance.Enable(durationInSeconds);
        }

        // Chay am thanh nhan powerup neu da assign  
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, volume);
        }

        Destroy(gameObject);
    }
}
