using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(HorizontalLayoutGroup))]
[RequireComponent(typeof(ContentSizeFitter))]
public class PowerUpTray : MonoBehaviour
{
    public static PowerUpTray Instance { get; private set; }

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
}
