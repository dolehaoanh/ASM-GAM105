using UnityEngine;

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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Tim kiem enemy component tren object vua hit
        EnemyLGD enemy = collision.GetComponent<EnemyLGD>();
        
        if (enemy != null)
        {
            float damageToDeal = 0f;

            // Kiem tra Instant Kill Mode tu GameManager hoac flag forceInstantKill
            if (forceInstantKill || (GameManagerGam105.Instance != null && GameManagerGam105.Instance.instantKillMode))
            {
                damageToDeal = 999999f;
            }
            else
            {
                // LOGIC CHINH: Sat thuong bang 1/2 HP hien tai cua Enemy
                // Dam bao it nhat la 1 damage neu HP > 0
                damageToDeal = Mathf.Max(1f, enemy.currentHP / 2f);
            }

            // Gay damage va notify voi enemy la enemy vua bi hit
            enemy.TakeDamage(damageToDeal);
            // Hieu ung khi trung
            enemy.OnHitByBullet();
        }
    }
}
