using UnityEngine;

[RequireComponent(typeof(Collider2D))] // YEU CAU BAT BUOC PHAI CO COLLIDER2D


public class DangerZone : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true; // Dam bao Collider2D la dang Trigger de khong can tro di chuyen
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiem tra xem co phai va cham voi Player khong
        if (other.CompareTag("Player"))
        {
            // FIX: Su dung Instance thay cho gm
            Debug.Log("Player entered the danger zone!");
            if (GameManagerGAM105.Instance != null)
            {
                GameManagerGAM105.Instance.ShowDangerWarning();
            }
        }
    }

    // CODE DE TAT CANH BAO KHI PLAYER ROI KHOI DANGER ZONE NGAY LAP TUC:
    // private void OnTriggerExit2D(Collider2D other)
    // {
    //     // Kiem tra xem co phai Player da roi khoi vung nguy hiem khong
    //     if (other.CompareTag("Player"))
    //     {
    //         Debug.Log("Player exited the danger zone!");
    //         if (GameManagerGAM105.Instance != null)
    //         {
    //             GameManagerGAM105.Instance.HideDangerWarning();
    //         }
    //     }
    // }
}
