using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(HorizontalLayoutGroup))]
[RequireComponent(typeof(ContentSizeFitter))]
public class PowerUpTray : MonoBehaviour
{
    public static PowerUpTray Instance { get; private set; }

    [Header("Settings")]
    [Tooltip("Prefab cua PowerUpIcon de instantiate")]
    public GameObject powerUpIconPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        // Thiet lap Layout Group
        HorizontalLayoutGroup layout = GetComponent<HorizontalLayoutGroup>();
        if (layout)
        {
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.spacing = 10f; 
        }

        // Thiet lap Content Size Fitter de tu dong dieu chinh kich thuoc tray dua tren icon
        ContentSizeFitter fitter = GetComponent<ContentSizeFitter>();
        if (fitter)
        {
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }
    }

    // --- NEW: Method de them icon vao tray ---
    public void RegisterPowerUp(Sprite icon, Color color)
    {
        if (powerUpIconPrefab == null)
        {
            Debug.LogWarning("PowerUpTray: Missing powerUpIconPrefab assign!");
            return;
        }

        GameObject iconObj = Instantiate(powerUpIconPrefab, transform);
        PowerUpIcon iconScript = iconObj.GetComponent<PowerUpIcon>();
        if (iconScript != null)
        {
         
            Image img = iconObj.GetComponent<Image>(); // Kiem tra Image co ton tai khong
            iconScript.SetIconSprite(icon); // Set sprite cho icon
            iconScript.SetFillColor(color);
        }
    }
}
