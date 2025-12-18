using UnityEngine;
using UnityEngine.UI;

public class RapidFirePowerManager : MonoBehaviour
{
    public static RapidFirePowerManager Instance { get; private set; }

    [Tooltip("Neu true, dan se ban cuc nhanh.")]
    public bool IsActive { get; private set; }

    [Header("Thiet lap Rapid Fire")]
    [SerializeField] private float rapidFireDuration = 8f;
    [SerializeField] private float cooldownDuration = 5f;
    
    [Header("Tham chieu UI")]
    [Tooltip("Icon co mau, hoi phuc theo chieu doc. Can dat Image Type thanh Filled.")]
    [SerializeField] private Image cooldownFillImage;
    [Tooltip("Icon nen xam, hien thi khi cooldown.")]
    [SerializeField] private Image backgroundImage;

    private float rapidFireTimeLeft;
    private float cooldownTimeLeft;
    private bool isInCooldown;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Hide UI initially until picked up
        SetUIVisibility(false);
    }

    private void Update()
    {
        if (IsActive && !isInCooldown)
        {
            // Rapid fire active
            rapidFireTimeLeft -= Time.deltaTime;
            if (rapidFireTimeLeft <= 0f)
            {
                StartCooldown();
            }
            
            // Flashing effect when active (Alpha oscillates between 0.3 and 1.0)
            float alpha = 0.3f + Mathf.PingPong(Time.time * 5f, 0.7f);
            UpdateUI(1f, alpha);
        }
        else if (isInCooldown)
        {
            // In cooldown
            cooldownTimeLeft -= Time.deltaTime;
            if (cooldownTimeLeft <= 0f)
            {
                EndCooldown();
            }
            
            // Calculate fill amount (0 to 1)
            float progress = 1f - (cooldownTimeLeft / cooldownDuration);
            UpdateUI(progress, 1f); // Full alpha
        }
    }

    public void Enable(float duration = -1f)
    {
        // Show UI when picked up
        SetUIVisibility(true);

        IsActive = true;
        isInCooldown = false;
        rapidFireTimeLeft = duration < 0f ? rapidFireDuration : duration;
        cooldownTimeLeft = 0f;
        UpdateUI(1f, 1f);
    }

    private void StartCooldown()
    {
        IsActive = false;
        isInCooldown = true;
        cooldownTimeLeft = cooldownDuration;
    }

    private void EndCooldown()
    {
        isInCooldown = false;
        cooldownTimeLeft = 0f;
        // Tu dong enable tro lai khi ket thuc cooldown
        Enable();
    }

    private void UpdateUI(float fillAmount, float alpha)
    {
        if (cooldownFillImage != null)
        {
            cooldownFillImage.fillAmount = fillAmount;
            
            // Ap dung gia tri alpha cho hieu ung nhap nhay
            Color c = cooldownFillImage.color;
            c.a = alpha;
            cooldownFillImage.color = c;
        }
    }

    private void SetUIVisibility(bool visible)
    {
        if (cooldownFillImage != null) cooldownFillImage.gameObject.SetActive(visible);
        if (backgroundImage != null) backgroundImage.gameObject.SetActive(visible);
    }
}
