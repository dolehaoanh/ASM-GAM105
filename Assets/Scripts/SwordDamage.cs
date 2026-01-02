using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Handles damage logic specifically for the Sword weapon.
/// Deals damage equal to 50% of the enemy's CURRENT HP, unless in instant kill mode.
/// </summary>
public class SwordDamage : MonoBehaviour
{
    [Tooltip("If true, overrides the half-hp logic and deals massive damage.")]
    public bool forceInstantKill = false;

    [Tooltip("Tag for pool return if needed (optional for sword).")]
    public string poolTag;

    // --- NEW: Cooldown Logic ---
    private Dictionary<int, float> lastHitTimes = new Dictionary<int, float>();
    [Tooltip("Time in seconds to wait before hitting the same enemy again.")]
    public float hitCooldown = 0.25f; // Faster reset (0.25s) 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Tim kiem enemy component tren object vua hit
        EnemyLGD enemy = collision.GetComponent<EnemyLGD>();
        
        if (enemy != null)
        {
            int enemyId = enemy.GetInstanceID();
            
            // Check cooldown
            if (lastHitTimes.ContainsKey(enemyId))
            {
                if (Time.time < lastHitTimes[enemyId] + hitCooldown)
                {
                    return; // Too soon, ignore hit
                }
            }

            // Update hit time
            lastHitTimes[enemyId] = Time.time;

            float damageToDeal = 0f;

            // Kiem tra Instant Kill Mode tu GameManager hoac flag forceInstantKill
            if (forceInstantKill || (GameManagerGam105.Instance != null && GameManagerGam105.Instance.instantKillMode))
            {
                damageToDeal = 999999f;
            }
            else
            {
                // LOGIC CHINH: Sat thuong bang 1/2 HP hien tai cua Enemy
                // FIX: Removed Mathf.Max(1f) to allow fractional damage and prevents killing low HP units
                damageToDeal = enemy.currentHP / 2f;
                // Safety check for extremely small numbers
                if (damageToDeal < 0.001f) damageToDeal = 0f; 
            }

            // Gay damage va notify voi enemy la enemy vua bi hit
            enemy.TakeDamage(damageToDeal);
            // Hieu ung khi trung
            enemy.OnHitByBullet();
            
            Debug.Log($"Sword hit {enemy.name}. HP: {enemy.currentHP + damageToDeal} -> {enemy.currentHP} ( -{damageToDeal} )");
        }
    }
}
