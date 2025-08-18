using UnityEngine;

public class DoiTuongXoayQuanhTam : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            Destroy(gameObject); // Xoa doi tuong khi dan va cham
        }
    }
}
