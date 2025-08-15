using UnityEngine;
using TMPro;

public class Lab7Ball : MonoBehaviour
{
    public AudioClip popClip;    // Âm thanh pop

    // KHONG CAN NUA VOI LOGIC MOI: 
    // public Sprite[] ballSprites; // Mảng chứa các sprite của bóng


    // HAI BIEN DUOI DAY KHONG CAN NUA VI DA CHUYEN LOGIC SANG SPAWNER
    // public static int ballClickCount = 0;   // Biến đếm toàn cục (static) để đếm số lần bóng được click

    // // Tham chiếu tới TMP Text để hiển thị số bóng đã bấm
    // public static TMP_Text ballCountText; // Tham chiếu tới TMP Text


    // KHONG CAN HAM Start() NUA VI SPRITES DA DUOC RANDOM O Lab7Spawner
    // void Start()
    // {
    //     // Ngẫu nhiên chọn sprite cho bóng
    //     int randomIndex = Random.Range(0, ballSprites.Length);
    //     if (randomIndex >= 0 && randomIndex < ballSprites.Length)
    //     {
    //         SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
    //         spriteRenderer.sprite = ballSprites[randomIndex];
    //     }
    // }

    void OnMouseDown()
    {
        // Khi bóng bị click
        Debug.Log("Đã click trúng quả bóng: " + gameObject.name);

        // Phát âm thanh pop - lam nhu the nay thi se khong bi mat am thanh khi click
        //if (popClip != null)
            AudioSource.PlayClipAtPoint(popClip, transform.position);

        Lab7Spawner.instance.IncrementScore(); // Gọi hàm tăng điểm từ Lab7Spawner

        // CODE KO CAN NUA VI DA CHUYEN LOGIC SANG SPAWNER:
        //     Tăng biến đếm và cập nhật text
        //     ballClickCount++;
        //     if (ballCountText != null)
        //     ballCountText.text = ballClickCount.ToString();

        Destroy(gameObject); // Xoá bóng ngay lập tức
    }
}
