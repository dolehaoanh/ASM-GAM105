using UnityEngine;
using UnityEngine.UI;

public class RapidFirePowerManager : MonoBehaviour
{
    public static RapidFirePowerManager Instance { get; private set; }

    [Tooltip("Neu true, dan se ban cuc nhanh.")]
    public bool IsActive { get; private set; }

    [Header("Thiet lap Rapid Fire")]
    [SerializeField] private float rapidFireDuration = 4f;
    [SerializeField] private float cooldownDuration = 5f;
    
    [Header("Tham chieu den UI")]
    [Tooltip("Prefab chua chua script PowerUpIcon.")]
    [SerializeField] private GameObject uiPrefab;

    private PowerUpIcon uiInstance;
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
        // UI chi duoc tao ra khi nhat duoc pickup
    }

    private void Update()
    {
        if (uiInstance == null) return;

        if (IsActive && !isInCooldown)
        {
            // Rapid fire active
            rapidFireTimeLeft -= Time.deltaTime;
            if (rapidFireTimeLeft <= 0f)
            {
                StartCooldown();
            }
            
            // Hieeu ung UI nhap nhay khi active
            float alpha = 0.3f + Mathf.PingPong(Time.time * 5f, 0.7f);
            uiInstance.SetFillAmount(1f);
            uiInstance.SetFillColor(Color.white); // Mau goc
            uiInstance.SetFillAlpha(alpha);
            uiInstance.SetBackgroundVisible(true);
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
            uiInstance.SetFillAmount(progress);
            uiInstance.SetFillColor(Color.gray); // Chuyen sang mau xam khi dang fill
            uiInstance.SetFillAlpha(1f);
            uiInstance.SetBackgroundVisible(true);
        }
    }

    public void Enable(float duration = -1f)
    {
        // Create UI if it doesn't exist yet
        if (uiInstance == null && uiPrefab != null && PowerUpTray.Instance != null)
        {
            GameObject obj = Instantiate(uiPrefab, PowerUpTray.Instance.transform);
            uiInstance = obj.GetComponent<PowerUpIcon>();
        }

        IsActive = true;
        isInCooldown = false;
        rapidFireTimeLeft = duration < 0f ? rapidFireDuration : duration;
        cooldownTimeLeft = 0f;
        
        if (uiInstance != null)
        {
            uiInstance.SetFillAmount(1f);
            uiInstance.SetFillColor(Color.white);
            uiInstance.SetFillAlpha(1f);
            uiInstance.SetBackgroundVisible(true);
        }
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
        // Tu dong kich hoat tro lai
        Enable();
    }
}
