using UnityEngine;

public class PiercingPowerManager : MonoBehaviour
{
    // Simple global toggle that bullets can read at spawn
    public static PiercingPowerManager Instance { get; private set; }

    [Tooltip("If true, newly spawned bullets will be piercing and colored blue.")]
    public bool IsActive { get; private set; }

    [Tooltip("If set > 0, the power-up will automatically expire after this duration (seconds). Set to 0 for permanent.")]
    public float defaultDuration;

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
        IsActive = true;
        timeLeft = duration < 0f ? defaultDuration : duration;

        // Note: Already-spawned bullets won't change color mid-flight unless set manually.
    }

    private void Disable()
    {
        IsActive = false;
        timeLeft = 0f;
    }
}
