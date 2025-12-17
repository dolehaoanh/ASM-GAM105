using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class DangerZone : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float unlockTime = 10.0f;
    [SerializeField] private Collider2D pickupCollider; // Drag your PowerUp's collider here

    private Coroutine countdownCoroutine;
    private bool isUnlocked = false;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    //  CHUAN: Dung Gizmos de to visualize cac zone co trong gameplay trong Editor
    private void OnDrawGizmos()
    {
        // Hien thi visualization cua collider 2D la hinh tron trong Editor de de tuong tuong
        CircleCollider2D circleCol = GetComponent<CircleCollider2D>();
        if (circleCol != null)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.2f); // Mau do mo va hoi trong suot
            Vector2 center = transform.TransformPoint(circleCol.offset);
            float radius = circleCol.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);

            Gizmos.DrawSphere(center, radius);
            Gizmos.color = Color.red; // Vien mau do dam
            Gizmos.DrawWireSphere(center, radius);
        }
        else
        {
            Debug.LogWarning("DangerZone: Khong tim thay CircleCollider2D de ve Gizmos!");
        }
    }

    private void Start()
    {
        // Neu pickupCollider chua duoc gan thu cong, thu tim no trong cac con
        if (pickupCollider == null)
        {
            // Tim con dau tien co collider
            foreach (Transform child in transform)
            {
                Collider2D col = child.GetComponent<Collider2D>();
                if (col != null)
                {
                    pickupCollider = col;
                    break;
                }
            }
        }

        // Lock powerup ngay khi bat dau
        if (pickupCollider != null)
        {
            pickupCollider.enabled = false;
        }
        else
        {
            Debug.LogWarning($"DangerZone '{name}' khong co PowerUp collider duoc gan hoac dc tim thay trong cac doi tuong con!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (isUnlocked) return;

            if (countdownCoroutine != null) StopCoroutine(countdownCoroutine);
            countdownCoroutine = StartCoroutine(CountdownRoutine());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (countdownCoroutine != null)
            {
                StopCoroutine(countdownCoroutine);
                countdownCoroutine = null;
            }

            if (GameManagerGam105.Instance != null)
            {
                GameManagerGam105.Instance.HideDangerWarning();
            }
        }
    }

    private IEnumerator CountdownRoutine()
    {
        float timer = unlockTime;

        while (timer > 0)
        {
            if (GameManagerGam105.Instance != null)
            {
                GameManagerGam105.Instance.ShowDangerTimer(timer);
            }
            
            timer -= Time.deltaTime;
            yield return null;
        }

        // Unlock sequence
        if (GameManagerGam105.Instance != null)
        {
            GameManagerGam105.Instance.ShowDangerTimer(0f);
            yield return new WaitForSeconds(0.2f);
            GameManagerGam105.Instance.HideDangerWarning();
        }

        if (pickupCollider != null)
        {
            pickupCollider.enabled = true;
            Debug.Log("Danger Zone Power-up da duoc unlock!");
        }
        
        isUnlocked = true;
    }
}