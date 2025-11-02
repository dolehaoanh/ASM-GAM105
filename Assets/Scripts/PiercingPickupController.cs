using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PiercingPickup : MonoBehaviour
{
    [Tooltip("Thời gian buff, 0 = vô tận")]
    public float durationSeconds;

    private void Reset()
    {
        // Đảm bảo tương tác dạng Trigger
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (PiercingPowerManager.Instance == null)
        {
            Debug.LogWarning("Không tìm thấy PiercingPowerManager trong scene! (thêm vào GO bất kỳ để fix)");
        }
        else
        {
            PiercingPowerManager.Instance.Enable(durationSeconds);
        }

        // THÊM: chạy VFX/SFX ở dưới đây

        Destroy(gameObject);
    }
}
