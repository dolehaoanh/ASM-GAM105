using UnityEngine;

public class NPC_Healer : MonoBehaviour
{
    PlayerController pl;
    public GameObject HealPanel;

    void Update()
    {
        if (pl != null && Input.GetKeyDown(KeyCode.E))
        {
            HealPanel.SetActive(true);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            pl = collision.GetComponent<PlayerController>();
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            pl = null;
            if (HealPanel != null)
            {
                HealPanel.SetActive(false);
            }
        }
    }

    public void HealPanelClickYes()
    {
        // Goi phuong thuc HealToFull() cua PlayerController thay vi truc tiep thay doi health
        if (pl != null)
        {
            pl.HealToFull();
        }
        HealPanel.SetActive(false);
    }
    public void HealPanelClickNo()
    {
        HealPanel.SetActive(false);
    }
}
