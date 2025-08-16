using System.Collections;
using UnityEngine;
using UnityEngine.AI; // THEM VAO DE DUNG DUOC NAVMESH AI + 2D PLUGIN FROM GITHUB (H8MAN)

// Ke thua tu EnemyLGD cho hpBar, TakeDamage, Die, va shared logic
public class EnemyGAM105 : EnemyLGD
{
    NavMeshAgent agent; // NAVMESH!!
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

    void Awake()
    {
        // Lay NavMeshAgent som de SetInfo() co the su dung truoc Start()
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.updateRotation = false; // NavMesh khong tu xoay root (2D)
            agent.updateUpAxis = false;   // Dat truc Z lam up axis (2D)
        }
    }

    public void SetInfo(EnemyInfomationGAM105 enemyInfo)
    {
        // Ap dung thong tin stats tu ScriptableObject
        ApplyInfo(enemyInfo);
    }

    // Helper gom logic cap nhat stats vao 1 method de tai su dung
    private void ApplyInfo(EnemyInfomationGAM105 newInfo)
    {
        info = newInfo;

        // Gan speed cho NavMeshAgent o runtime
        if (agent == null) agent = GetComponent<NavMeshAgent>(); // phong truong hop null
        if (agent != null)
        {
            agent.speed = info.speed;
        }

        // Cap nhat HP tu info
        maxHP = info.maxHealth;         // su dung float trong he thong HP
        currentHP = maxHP;              // co the thay doi neu muon giu HP hien tai khi len level
        UpdateHpBar();                  // cap nhat UI hpBar
    }

    protected override void Start()
    {
        base.Start();

        // Lay Animator tu object con (Visuals) hoac chinh no
        _animator = GetComponentInChildren<Animator>();

        // Neu Spawner chua goi SetInfo thi dung mac dinh slimeLv1
        if (info == null && slimeLv1 != null)
        {
            ApplyInfo(slimeLv1);
        }
    }

    protected override void Update()
    {
        // Dam bao huong facing dung huong (ke thua tu base)
        FlipEnemy();

        if (death || player == null || info == null) return;

        // Level up logic -> su dung ApplyInfo de dam bao speed duoc cap nhat
        levelChangeTimer += Time.deltaTime;
        if (levelChangeTimer >= 60f && info != slimeLv3)
        {
            ApplyInfo(slimeLv3); // cap nhat speed + HP + hpBar
        }
        else if (levelChangeTimer >= 30f && info != slimeLv2 && levelChangeTimer < 60f)
        {
            ApplyInfo(slimeLv2); // cap nhat speed + HP + hpBar
        }

        if (isHurting) return;

        // Move / Attack
        if (Vector2.Distance(transform.position, player.transform.position) > info.atkRange)
        {
            // Di chuyen bang NavMesh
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
        // Debug.Log($"Slime {gameObject.name} nhan {finalDamage} damage (goc: {damage}, def: {info.def})");
        if (currentHP <= 0f)
        {

            hpBar.SetActive(false); // An HPBar ngay lap tuc!
            Debug.Log($"Slime {gameObject.name} chet, an HPBar!");

            StartCoroutine(DelayBeforeDeath());
        }
        else
        {
            // Debug.Log($"Slime {gameObject.name} nhan damage va dang chay SlimeHurt animation.");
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
        if (collision.CompareTag("Player"))
        {
            // Doi ten bien de tranh shadow field 'player' tu base
            PlayerController pc = collision.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.TakeDamage(info.atkDmg);
            }
            base.Die();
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

    IEnumerator DelayBeforeDeath()
    {
        death = true;
        gameObject.GetComponent<Collider2D>().enabled = false;

        // Khong chay animation khi chet (chet luong + tao vu no bang base.Die())
        // _animator.Play("SlimeDeath");
        
        yield return new WaitForSeconds(0.33f);

        GameManagerGAM105.gm.AddScore();
        base.Die();
    }
}