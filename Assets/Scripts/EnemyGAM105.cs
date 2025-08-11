
using System.Collections;
using UnityEngine;
// Ke thua tu EnemyLGD cho hpBar, TakeDamage, Die, va shared logic
public class EnemyGAM105 : EnemyLGD
{
    public void SetInfo(EnemyInfomationGAM105 enemyInfo)
    {
        info = enemyInfo;
    maxHP = (float)info.maxHealth;
    currentHP = maxHP;
        UpdateHpBar();
    }
    public EnemyInfomationGAM105 slimeLv1;
    public EnemyInfomationGAM105 slimeLv2;
    public EnemyInfomationGAM105 slimeLv3;
    private EnemyInfomationGAM105 info;
    private Animator _animator;
    private bool isHurting = false;
    private float timer;
    private bool death;
    private bool isAttacking;
    public AudioSource cuteDeathAudio;
    private float levelChangeTimer = 0f;

    protected override void Start()
    {
        base.Start();
        _animator = GetComponent<Animator>();
        GetComponent<SpriteRenderer>().flipX = true;
        info = slimeLv1;
        maxHP = info.maxHealth;
        currentHP = maxHP;
        UpdateHpBar();
    }

    protected override void Update()
    {
        if (death || player == null || info == null)
            return;
        // Level up logic
        levelChangeTimer += Time.deltaTime;
        if (levelChangeTimer >= 60f && info != slimeLv3)
        {
            info = slimeLv3;
            maxHP = (float)info.maxHealth;
            currentHP = maxHP;
            UpdateHpBar();
        }
        else if (levelChangeTimer >= 30f && info != slimeLv2 && levelChangeTimer < 60f)
        {
            info = slimeLv2;
            maxHP = (float)info.maxHealth;
            currentHP = maxHP;
            UpdateHpBar();
        }
        if (isHurting) return;
        // Logic cua Move/attack
        if (Vector2.Distance(transform.position, player.transform.position) > info.atkRange)
        {
            Vector3 directionToPlayer = player.transform.position - transform.position;
            directionToPlayer.Normalize();
            transform.Translate(directionToPlayer * (info.speed * Time.deltaTime));
            _animator.Play("SlimeMove");
        }
        else
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
                _animator.Play("SlimeIdle");
                isAttacking = false;
            }
            else if (!isAttacking)
            {
                StartCoroutine(DelayForAtk());
                isAttacking = true;
            }
        }
    }

    public override void TakeDamage(float damage)
    {
        if (death) return;
        float finalDamage = Mathf.Max(1f, damage - info.def);
        currentHP -= finalDamage;
        currentHP = Mathf.Max(currentHP, 0f);
        UpdateHpBar();
        Debug.Log($"Slime {gameObject.name} nhan {finalDamage} damage (goc: {damage}, def: {info.def})");
        if (currentHP <= 0f)
        {
            StartCoroutine(DelayBeforeDeath());
        }
        else
        {
            Debug.Log($"Slime {gameObject.name} nhan damage va dang chay SlimeHurt animation.");
            if (!isHurting)
                StartCoroutine(HurtCoroutine());
        }
    }

    private IEnumerator HurtCoroutine()
    {
        isHurting = true;
        _animator.Play("SlimeHurt");
        // Doi SlimeHurt animation chay xong (!kiem thu va dieu chinh!)
        yield return new WaitForSeconds(0.25f);
        isHurting = false;
    }

    IEnumerator DelayForAtk()
    {
        _animator.Play("SlimeAttack");
        yield return new WaitForSeconds(0.5f);
    player.TakeDamage(info.atkDmg);
        timer = info.atkCd;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            // Su dung attack value hien tai cua Player de tinh dam, neu ko available thi set = 1
            float dmg = player != null ? player.atk : 1f;
            TakeDamage(dmg);
            if (cuteDeathAudio != null)
                cuteDeathAudio.Play();
        }
        else if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(info.atkDmg);
            }
            Destroy(gameObject);
        }
    }

    IEnumerator DelayBeforeDeath()
    {
        death = true;
        gameObject.GetComponent<Collider2D>().enabled = false;
        _animator.Play("SlimeDeath");
        yield return new WaitForSeconds(0.33f);
        GameManagerGAM105.gm.AddScore();
        Destroy(gameObject);
    }
}

