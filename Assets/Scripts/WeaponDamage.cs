using UnityEngine;
/// <summary>
/// Script don gian de deal damage len tat ca EnemyLGD va ke thua
/// Dung chung duoc cho projectiles va melee weapons (swords,etc.)         
/// </summary>
public class WeaponDamage : MonoBehaviour
{
    [Tooltip("Damage value on hit. Set at runtime by the weapon's (PlayerController).")]
    public float damage; // FIX: Khong gan gia tri mac dinh o day

    [Tooltip("Bat (true) cho projectile de destroy on Hit")]
    public bool destroyOnHit = false;

    [Tooltip("Neu duoc gan, object se duoc tra ve pool thay vi destroy.")]
    public string poolTag;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Tim kiem enemy component tren object vua hit
        EnemyLGD enemy = collision.GetComponent<EnemyLGD>();
        if (enemy != null)
        {
            //Gay damage va notify voi enemy la enemy vua bi hit
            enemy.TakeDamage(damage);
            enemy.OnHitByBullet();

            //Xoa neu la projectile (Ticked box destroyOnHit)
            if (destroyOnHit)
            {
                if (!string.IsNullOrEmpty(poolTag) && ObjectPooler.Instance != null)
                {
                    ObjectPooler.Instance.ReturnToPool(poolTag, gameObject);
                }
                else
                {
                    Destroy(gameObject);
                }
            }
            // else: khong lam gi ca, dan tiep tuc xuyen qua
        }
    }
}
