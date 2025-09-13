using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PiercingPickup : MonoBehaviour
{
    [Tooltip("How long the piercing effect lasts. Set to 0 for permanent until something disables it.")]
    public float durationSeconds;

    private void Reset()
    {
        // Ensure it acts as a trigger
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (PiercingPowerManager.Instance == null)
        {
            Debug.LogWarning("PiercingPowerManager not found in scene. Add one to any GameObject.");
        }
        else
        {
            PiercingPowerManager.Instance.Enable(durationSeconds);
        }

        // Optional: play a VFX/SFX here

        Destroy(gameObject);
    }
}
