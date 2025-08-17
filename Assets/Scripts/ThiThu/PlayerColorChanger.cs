using UnityEngine;
using System.Collections;

public class PlayerColorChanger : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Phim de kich hoat thay doi mau sac.")]
    [SerializeField] private KeyCode activationKey = KeyCode.Alpha2;

    [Tooltip("Danh sach cac mau de doi luan phien. Mau dau tien la mau mac dinh.")]
    [SerializeField] private Color[] colorCycle = new Color[]
    {
        Color.white,                // Mau mac dinh
        new Color(1f, 1f, 0f),      // Mau Vang
        new Color(0f, 1f, 1f),      // Mau Xanh nhat
        new Color(1f, 0f, 1f),      // Mau Hong
        new Color(1f, 0f, 0f),      // Mau Do
        new Color(0f, 1f, 0f)       // Mau Xanh luc
    };

    // Bien de luu trang thai
    private SpriteRenderer playerSpriteRenderer;
    private int currentColorIndex = 0;
    private bool isChanging = false; // Ngan chan spam phim

    void Start()
    {
        // Tu dong tim SpriteRenderer cua player
        playerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (playerSpriteRenderer == null)
        {
            Debug.LogError("Khong tim thay SpriteRenderer tren Player hoac object con.");
        }
    }

    void Update()
    {
        // Kiem tra input va dam bao khong co qua trinh thay doi nao dang dien ra
        if (Input.GetKeyDown(activationKey) && !isChanging)
        {
            StartCoroutine(ChangeColorSequence());
        }
    }

    private IEnumerator ChangeColorSequence()
    {
        isChanging = true;

        // --- 1. Hieu ung nhap nhay ---
        if (playerSpriteRenderer != null)
        {
            for (int i = 0; i < 3; i++) // Nhap nhay 3 lan
            {
                playerSpriteRenderer.enabled = false;
                yield return new WaitForSeconds(0.08f);
                playerSpriteRenderer.enabled = true;
                yield return new WaitForSeconds(0.08f);
            }
        }

        // --- 2. Logic de chuyen doi mau sac theo thu tu ---
        // Chuyen den mau tiep theo trong danh sach, tu dong quay ve dau khi het
        currentColorIndex = (currentColorIndex + 1) % colorCycle.Length;

        if (playerSpriteRenderer != null)
        {
            playerSpriteRenderer.color = colorCycle[currentColorIndex];
        }

        isChanging = false;
    }
}