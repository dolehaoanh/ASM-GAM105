using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [Tooltip("Giá trị mỗi xu")]
    public int coinValue = 1;

    [Tooltip("Tiếng nhặt xu")]
    [SerializeField] private AudioClip pickupSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Báo cho GM là đã nhặt coin
            if (GameManagerGam105.Instance != null)
            {
                GameManagerGam105.Instance.AddCoin(coinValue);
            }

            // Phát âm thanh nếu có
            if (pickupSound != null)
            {
                // Phát âm thanh tại vị trí của đồng xu để không bị cắt khi đối tượng bị phá hủy
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }
            Destroy(gameObject);
        }
    }
}
