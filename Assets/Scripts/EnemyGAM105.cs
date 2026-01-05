using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyGAM105 : EnemyLGD
{
    [Header("Slime Stats")]
    public EnemyInfomationGAM105 slimeLv1;
    public EnemyInfomationGAM105 slimeLv2;
    public EnemyInfomationGAM105 slimeLv3;

    private NavMeshAgent agent;
    private EnemyInfomationGAM105 info;
    private Animator _animator;
    private AudioSource cuteDeathAudio;
    private float timer;
    private bool death;
    private bool isAttacking;
    private bool isHurting = false;
    private float levelChangeTimer = 0f;

    private void ApplyInfo(EnemyInfomationGAM105 newInfo)
    {
        info = newInfo;
        if (agent != null)
        {
            agent.speed = info.speed;
        }
        InitializeHealth(info.maxHealth);
    }

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.updateRotation = false;
            agent.updateUpAxis = false;
        }
    }

    public void SetInfo(EnemyInfomationGAM105 enemyInfo)
    {
        ApplyInfo(enemyInfo);
    }

    protected override void Start()
    {
        base.Start();
        // FIX: Su dung GetComponentInChildren de tim Animator o object con (Visuals)
        _animator = GetComponentInChildren<Animator>();
        cuteDeathAudio = GetComponent<AudioSource>();

        if (info == null && slimeLv1 != null)
        {
            ApplyInfo(slimeLv1);
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        // Reset internal state for pooling
        death = false;
        levelChangeTimer = 0f;
        isAttacking = false;
        isHurting = false;
        timer = 0f;
        
        // Ensure collider is enabled (redundant check if base does it, but good for safety if component caching differs)
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;
    }

    protected override void Update()
    {
        FlipEnemy();

        if (death || player == null || info == null) return;

        // FIX: Logic level-up duoc sua lai de chi goi mot lan khi level thay doi
        levelChangeTimer += Time.deltaTime;
        if (levelChangeTimer >= 60f && info != slimeLv3)
        {
            ApplyInfo(slimeLv3);
        }
        else if (levelChangeTimer >= 30f && info != slimeLv2 && levelChangeTimer < 60f)
        {
            ApplyInfo(slimeLv2);
        }

        if (isHurting) return;

        if (Vector2.Distance(transform.position, player.transform.position) > info.atkRange)
        {
            if (agent != null) agent.SetDestination(player.transform.position);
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
        
        if (currentHP <= 0f)
        {
            // FIX: An toan bo object cha cua thanh HP (bao gom ca border)
            if (hpBarImage != null && hpBarImage.transform.parent != null)
            {
                hpBarImage.transform.parent.gameObject.SetActive(false);
            }
            StartCoroutine(DelayBeforeDeath(true));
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
        _animator.Play("SlimeHurt");
        yield return new WaitForSeconds(0.25f);
        isHurting = false;
    }

    IEnumerator DelayForAtk()
    {
        _animator.Play("SlimeAttack");
        yield return new WaitForSeconds(0.5f);
        PlayerController pc = player.GetComponent<PlayerController>(); if (pc) pc.TakeDamage(info.atkDmg);
        timer = info.atkCd;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (death) return; // Neu dang trong qua trinh chet thi khong lam gi
        if (collision.CompareTag("Player"))
        {
            PlayerController pc = collision.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.TakeDamage(info.atkDmg);
            }
            // FIX: Goi coroutine chet va KHONG tinh diem (tu sat)
            StartCoroutine(DelayBeforeDeath(false));
        }
    }

    // Khi bi trung dan: quay visual va phat am thanh de bao
    public override void OnHitByBullet()
    {
        base.OnHitByBullet();
        if (cuteDeathAudio != null)
        {
            cuteDeathAudio.Play();
        }
    }

    // Coroutine chet duoc cai tien de xu ly viec co tinh diem hay khong
    IEnumerator DelayBeforeDeath(bool shouldAddScore)
    {
        death = true;
        gameObject.GetComponent<Collider2D>().enabled = false;
        if (agent != null)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
        _animator.Play("SlimeDeath");
        if (cuteDeathAudio != null)
        {
            cuteDeathAudio.Play();
        }
        yield return new WaitForSeconds(0.5f);
        
        // Goi base.Die() va truyen thong tin co cong diem hay khong
        base.Die(shouldAddScore);
    }
}