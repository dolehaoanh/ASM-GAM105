using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class DangerZone : MonoBehaviour
{
    [Header("Thiet lap Danger Zone")]
    [SerializeField] private float unlockTime = 10.0f; // Thoi gian dem nguoc de unlock power-up
    [SerializeField] private Collider2D pickupCollider; // Drag your PowerUp's collider here

    private Coroutine countdownCoroutine;
    private bool isUnlocked = false; // Theo doi trang thai unlock cua power-up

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
        // Neu pickupCollider da duoc gan san (boi Manager) thi chi can dam bao no duoc khoa (locked).
        if (pickupCollider != null)
        {
            pickupCollider.enabled = false;
            return; 
        }

        // Fallback: Neu ko duoc assign thu cong trong Manager Neu ko duoc assign thu cong trong Manager, thu tim no trong cac doi tuong con
        // (De ho tro cach truyen thong - keo tha truc tiep prefabs vao scene)
        foreach (Transform child in transform)
        {
            Collider2D col = child.GetComponent<Collider2D>();
            if (col != null)
            {
                pickupCollider = col;
                break;
            }
        }

        // Lock power-up nay ngay lap tuc
        if (pickupCollider != null)
        {
            pickupCollider.enabled = false;
        }
        // Da bo canh bao o day de console de~ doc neu co zone duoc de trong co y
    }

    //Phuong thuc duoc call boi DangerZoneManager de inject power-up
    public void SetupPowerUp(Collider2D col)
    {
        pickupCollider = col;
        if (pickupCollider != null)
        {
            pickupCollider.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (isUnlocked) return;

            // Reset bat ky coroutine cu nao dang chay (mac du Exit da xu ly, nhung de cho chac)
            if (countdownCoroutine != null) StopCoroutine(countdownCoroutine);
            
            // Bat dau dem nguoc moi tu dau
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
                // Reset UI ve trang thai mac dinh hoac an di de lan sau hien thi dung
                // (Tuy thuoc vao implementation cua GameManager, nhung Hide thuong la du)
            }
        }
    }

    private IEnumerator CountdownRoutine()
    {
        // Luon bat dau timer tu gia tri unlockTime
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