using UnityEngine;

public class PiercingPowerManager : MonoBehaviour
{
    // Toggle don gian ma dan co the doc va spawn
    public static PiercingPowerManager Instance { get; private set; }

    [Tooltip("Neu true thi dan se co kha nang xuyen tao vao doi mau.")]
    public bool IsActive { get; private set; }

    [Tooltip("Neu dat > 0 thi power-up se tu dong het han sau khoang thoi gian nay (giay). Dat bang 0 de vinh vien.")]
    public float defaultDuration;
    [SerializeField] private float cooldownDuration = 5f;

    [Header("Tham chieu den UI")]
    [Tooltip("Prefab chua chua script PowerUpIcon.")]
    [SerializeField] private GameObject uiPrefab;

    private PowerUpIcon uiInstance;
    private float timeLeft;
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

    private void Update()
    {
        if (uiInstance == null) return;

        if (IsActive && !isInCooldown)
        {
            // Flashing effect when active
            float alpha = 0.3f + Mathf.PingPong(Time.time * 5f, 0.7f);
            uiInstance.SetFillAmount(1f);
            uiInstance.SetFillColor(Color.white);
            uiInstance.SetFillAlpha(alpha);
            uiInstance.SetBackgroundVisible(false);

            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f)
            {
                StartCooldown();
            }
        }
        else if (isInCooldown)
        {
            cooldownTimeLeft -= Time.deltaTime;
            if (cooldownTimeLeft <= 0f)
            {
                EndCooldown();
            }

            // Calculate fill amount (0 to 1)
            float progress = 1f - (cooldownTimeLeft / cooldownDuration);
            uiInstance.SetFillAmount(progress);
            uiInstance.SetFillColor(Color.gray);
            uiInstance.SetFillAlpha(1f);
            uiInstance.SetBackgroundVisible(true);
        }
    }

    public void Enable(float duration = -1f)
    {
        // Tao UI neu chua ton tai
        if (uiInstance == null && uiPrefab != null && PowerUpTray.Instance != null)
        {
            GameObject obj = Instantiate(uiPrefab, PowerUpTray.Instance.transform);
            uiInstance = obj.GetComponent<PowerUpIcon>();
        }

        IsActive = true;
        isInCooldown = false;
        
        // Xac dinh thoi gian ton tai
        float d = duration < 0f ? defaultDuration : duration;
        // Neu duration = 0 (vinh vien) nhung muon co cooldown loop, ta phai gan gia tri mac dinh (vd: 5s)
        if (d <= 0f) d = 5f; 
        
        timeLeft = d;
        cooldownTimeLeft = 0f;

        if (uiInstance != null)
        {
            uiInstance.SetFillAmount(1f);
            uiInstance.SetFillColor(Color.white);
            uiInstance.SetFillAlpha(1f);
            uiInstance.SetBackgroundVisible(false);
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
        Enable();
    }
}
