using UnityEngine;

public class XoayQuanhTamCoFlipX : MonoBehaviour
{
    [SerializeField] protected Transform centerPoint; // Điểm tâm xoay
    SpriteRenderer spriteRenderer; // SpriteRenderer để thay đổi hướng

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.RotateAround(centerPoint.position, Vector3.forward, 90 * Time.deltaTime);
        transform.rotation = Quaternion.identity; // Reset rotation để tránh xoay sprite liên tục

        Vector3 directionToCenter = centerPoint.position - transform.position;
        if (directionToCenter.x < 0)
        {
            spriteRenderer.flipX = true;
            // Debug.Log($"FlipX: true");
        }
        if (directionToCenter.x > 0)
        {
            spriteRenderer.flipX = false;
        }
    }
        void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            Destroy(gameObject); // Xoa doi tuong khi dan va cham
        }
    }
}
