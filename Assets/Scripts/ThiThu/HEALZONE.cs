using UnityEngine;
using System.Collections;

public class HEALZONE : MonoBehaviour
{
    [Tooltip("Luong mau hoi phuc moi giay.")]
    [SerializeField] private float healingRate = 50f;
    [Tooltip("Thoi gian ton tai cua vung hoi mau (giay).")]
    [SerializeField] private float lifetime = 2f;

    private PlayerController playerInZone = null;
    private Coroutine healingCoroutine = null;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiem tra xem co phai la player khong / va chua co trong vung
        if (playerInZone == null && collision.CompareTag("Player"))
        {
            playerInZone = collision.GetComponent<PlayerController>();
            if (playerInZone != null)
            {
                // Bat dau coroutine de hoi mau theo thoi gian
                healingCoroutine = StartCoroutine(HealOverTime());
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Kiem tra xem player di ra co phai la object dang duoc hoi mau khong
        if (playerInZone != null && collision.gameObject == playerInZone.gameObject)
        {
            // Dung coroutine hoi mau va reset trang thai
            if (healingCoroutine != null)
            {
                StopCoroutine(healingCoroutine);
            }
            playerInZone = null;
            healingCoroutine = null;
        }
    }

    private IEnumerator HealOverTime()
    {
        // Vong lap nay se chay moi frame khi coroutine duoc kich hoat
        while (true)
        {
            // Hoi mau cho player theo ty le da dinh
            playerInZone.Heal(healingRate * Time.deltaTime);
            // Doi den frame tiep theo truoc khi tiep tuc vong lap
            yield return null;
        }
    }
}
