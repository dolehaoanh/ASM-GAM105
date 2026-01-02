using UnityEngine;
using UnityEngine.UI;

public class PowerUpIcon : MonoBehaviour
{
    [Header("Cac tham chieu")]
    [Tooltip("Icon co mau sac cua skill se duoc fill. Loai Image phai la 'Filled'.")]
    [SerializeField] private Image fillImage;
    [Tooltip("Icon nen xam/khong hoat dong.")]
    [SerializeField] private Image backgroundImage;

    public void SetFillAmount(float amount)
    {
        if (fillImage) fillImage.fillAmount = amount;
    }

    public void SetFillColor(Color color)
    {
        if (fillImage) fillImage.color = color;
    }
    
    public void SetFillAlpha(float alpha)
    {
        if (fillImage)
        {
            Color c = fillImage.color;
            c.a = alpha;
            fillImage.color = c;
        }
    }

    public void SetBackgroundVisible(bool visible)
    {
        if (backgroundImage) backgroundImage.enabled = visible;
    }
    public void SetIconSprite(Sprite icon) { if (fillImage) fillImage.sprite = icon; } }
