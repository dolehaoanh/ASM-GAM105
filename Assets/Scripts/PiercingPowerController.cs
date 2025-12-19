using UnityEngine;

public class PiercingPowerManager : MonoBehaviour
{
    // Toggle don gian ma dan co the doc va spawn
    public static PiercingPowerManager Instance { get; private set; }

    [Tooltip("Neu true thi dan se co kha nang xuyen tao vao doi mau.")]
    public bool IsActive { get; private set; }

    [Tooltip("Neu dat > 0 thi power-up se tu dong het han sau khoang thoi gian nay (giay). Dat bang 0 de vinh vien.")]
    public float defaultDuration;

    [Header("Tham chieu den UI")]
    [Tooltip("Prefab chua chua script PowerUpIcon.")]
    [SerializeField] private GameObject uiPrefab;

    private PowerUpIcon uiInstance;
    private float timeLeft;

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
        if (!IsActive || timeLeft <= 0f) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            Disable();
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
        timeLeft = duration < 0f ? defaultDuration : duration;

        if (uiInstance != null)
        {
            uiInstance.SetFillAmount(1f);
            uiInstance.SetFillColor(Color.white);
            uiInstance.SetBackgroundVisible(false);
        }
    }

    private void Disable()
    {
        IsActive = false;
        timeLeft = 0f;
        
        // Them: lam mo hoac bo UI khi het han
        if (uiInstance != null)
        {
            uiInstance.SetFillColor(Color.gray);
            uiInstance.SetBackgroundVisible(true);
        }
    }
}
