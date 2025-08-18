using UnityEngine;

public class GiftBox : MonoBehaviour
{
    public event System.Action OnPickedUp;
    [Header("Score Added Value")]
    [Tooltip("So diem se duoc cong khi nhat hop qua nay.")]
    [SerializeField] private int scoreValue = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Goi ham AddScore cua GameManager de cong diem
            if (GameManagerGAM105.Instance != null)
            {
                GameManagerGAM105.Instance.AddScore(scoreValue);
            }

            // Notify GiftBoxSpawner
            OnPickedUp?.Invoke();
            // Tu huy sau khi duoc nhat
            Destroy(gameObject);
        }
    }
}