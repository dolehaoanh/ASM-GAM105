using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class OrcEnemy : EnemyLGD
{
    public EnemyInfomationGAM105 orcLv1;
    public EnemyInfomationGAM105 orcLv2;
    public EnemyInfomationGAM105 orcLv3;
    private EnemyInfomationGAM105 info;
    private Animator _animator;
    private float timer;
    private bool death;
    private bool isAttacking;
    private bool isHurting = false;
    private float levelChangeTimer = 0f;

    protected override void Start()
    {
        base.Start();
        _animator = GetComponent<Animator>();
        info = orcLv1;
    maxHP = (float)info.maxHealth;
    currentHP = maxHP;
        UpdateHpBar();
    }

    protected override void Update()
    {
        FlipEnemy(); //Goi ham nay de dam bao facing cua sprite luon dung huong

        if (death || player == null || info == null)
            return;
        levelChangeTimer += Time.deltaTime;
        if (levelChangeTimer >= 60f && info != orcLv3)
        {
            info = orcLv3;
            maxHP = (float)info.maxHealth;
            currentHP = maxHP;
            UpdateHpBar();
        }
        else if (levelChangeTimer >= 30f && info != orcLv2 && levelChangeTimer < 60f)
        {
            info = orcLv2;
            maxHP = (float)info.maxHealth;
            currentHP = maxHP;
            UpdateHpBar();
        }
        if (isHurting) return;

        if (Vector2.Distance(transform.position, player.transform.position) > info.atkRange)
        {
            Vector3 directionToPlayer = player.transform.position - transform.position;
            directionToPlayer.Normalize();
            transform.Translate(directionToPlayer * (info.speed * Time.deltaTime));
            _animator.Play("OrcMove");
        }
        else
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
                _animator.Play("OrcIdle");
                isAttacking = false;
            }
            else if (!isAttacking)
            {
                StartCoroutine(DelayForAtk());
                isAttacking = true;
            }
        }
    }

    public void SetInfo(EnemyInfomationGAM105 enemyInfo)
    {
        info = enemyInfo;
        maxHP = info.maxHealth;
        currentHP = maxHP;
        UpdateHpBar();
    }

    public override void TakeDamage(float damage)
    {
        if (death) return;
        float finalDamage = Mathf.Max(1f, damage - info.def);
        currentHP -= finalDamage;
        currentHP = Mathf.Max(currentHP, 0f);
        UpdateHpBar();
        Debug.Log($"Orc nhan {finalDamage} damage (goc: {damage}, def: {info.def})");
        if (currentHP <= 0f)
        {
            StartCoroutine(DelayBeforeDeath());
        }
        else
        {
            if (!isHurting)
                StartCoroutine(HurtCoroutine());
        }
    }

    private IEnumerator HurtCoroutine()
    {
        isHurting = true;
        _animator.Play("OrcHurt");
        yield return new WaitForSeconds(0.25f);
        isHurting = false;
    }

    IEnumerator DelayForAtk()
    {
    _animator.Play("OrcAttack");
    yield return new WaitForSeconds(0.5f);
    Debug.Log($"OrcEnemy tan cong Player, gay {info.atkDmg} damage");
    player.TakeDamage(info.atkDmg);
    timer = info.atkCd;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            float dmg = player != null ? player.atk : 1f;
            TakeDamage(dmg);
        }
    // Orc khong gay damage khi cham vao Player
    }

    IEnumerator DelayBeforeDeath()
    {
        death = true;
        gameObject.GetComponent<Collider2D>().enabled = false;
        _animator.Play("OrcDeath");
        yield return new WaitForSeconds(0.33f);
        GameManagerGAM105.gm.AddScore();
        Destroy(gameObject);
    }
}
