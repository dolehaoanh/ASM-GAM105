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
            // Bao GamaManagerGAM105 hien thi Warning ('decouple' Zone voi UI)
            Debug.Log("Player entered the danger zone!");
            if (GameManagerGAM105.gm != null)
            {
                GameManagerGAM105.gm.ShowDangerWarning();
            }
        }
    }

}
