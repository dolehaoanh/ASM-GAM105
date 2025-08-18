using System.Collections;
using UnityEngine;

public class GiftBox : MonoBehaviour
{
    public event System.Action OnPickedUp;
    [Header("Score Added Value")]
    [Tooltip("So diem se duoc cong khi nhat hop qua nay.")]
    [SerializeField] private int scoreValue = 10;
    private Animator animator;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Goi ham AddScore cua GameManager de cong diem
            if (GameManagerGAM105.Instance != null)
            {
                GameManagerGAM105.Instance.AddScore(scoreValue);
            }
            if (animator != null)
            {
                animator.SetTrigger("PickedUp");
            }

            // Notify GiftBoxSpawner
            OnPickedUp?.Invoke();

            // Tu huy sau khi duoc nhat
            StartCoroutine(DestroyAfterAnimation());
        }
    }

    private IEnumerator DestroyAfterAnimation()
    {
        // Dung cho animation "PickedUp" hoat dong
        yield return new WaitForSeconds(0.5f);
        if (gameObject != null)
        {
            Destroy(gameObject);
        }
    }
}