using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BasicEnemy : EnemyLGD
{
    private NavMeshAgent agent; // NavMeshPlus 2D agent
    [Header("Stats cua Enemy")]
    public EnemyInfomationGAM105[] levelStats;
    private int currentLevel = 0;
    private Animator _animator;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.updateRotation = false; // 2D flags
            agent.updateUpAxis = false;
        }
    }

    protected override void Start()
    {
        base.Start();
        // Lay Animator tu object con (Visuals) hoac chinh no
        _animator = GetComponentInChildren<Animator>();
        maxHP = levelStats[currentLevel].maxHealth;
        currentHP = maxHP;
        UpdateHpBar();
        if (agent != null)
        {
            agent.speed = levelStats[currentLevel].speed;
        }
    }

    protected override void Update()
    {
        // Di chuyen ve transform.position cua player
        if (player != null && levelStats.Length > 0)
        {
            float speed = levelStats[currentLevel].speed;
            if (agent != null)
            {
                agent.speed = speed;
                agent.SetDestination(player.transform.position);
            }
            else
            {
                transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
            }
            FlipEnemy();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(levelStats[currentLevel].atkDmg);
            }
            StartCoroutine(ExplodeAndDestroy(false)); //Quai tu huy, nen ko tinh Score
        }
    }

    private IEnumerator ExplodeAndDestroy(bool shouldAddScore)
    {
        if (_animator != null)
        {
            _animator.Play("BasicEnemyExplode");
            yield return new WaitForSeconds(0.5f);
        }
        if (agent != null) agent.isStopped = true; //dung NavMesh de enemy dung tai cho khi chet

        if (shouldAddScore)
        {
            GameManagerGAM105.gm.AddScore();
        }
        // Goi base.Die() de kich hoat logic drop item va log
        base.Die();
    }

    public override void TakeDamage(float damage)
    {
    float def = levelStats.Length > 0 ? levelStats[currentLevel].def : 0f;
        float finalDamage = Mathf.Max(1, damage - def);
        currentHP -= finalDamage;
        currentHP = Mathf.Max(currentHP, 0);
        UpdateHpBar();
        if (currentHP <= 0)
        {
            hpBar.gameObject.SetActive(false); // An HPBar ngay lap tuc!
            StartCoroutine(ExplodeAndDestroy(true)); //Neu quai bi giet boi Player thi co tinh Score
        }
    }
}
