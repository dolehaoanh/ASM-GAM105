using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BasicEnemy : EnemyLGD
{
    [Header("Stats cua Enemy")]
    public EnemyInfomationGAM105[] levelStats;
    private int currentLevel = 0;
    private Animator _animator;

    protected override void Start()
    {
        base.Start();
        _animator = GetComponent<Animator>();
        maxHP = levelStats[currentLevel].maxHealth;
        currentHP = maxHP;
        UpdateHpBar();
    }

    protected override void Update()
    {
        // Di chuyen ve transform.position cua player
        if (player != null && levelStats.Length > 0)
        {
            float speed = levelStats[currentLevel].speed;
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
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
            StartCoroutine(ExplodeAndDestroy());
        }
    }

    private IEnumerator ExplodeAndDestroy()
    {
        if (_animator != null)
        {
            _animator.Play("BasicEnemyExplode");
            yield return new WaitForSeconds(0.5f);
        }
        GameManagerGAM105.gm.AddScore();
        Debug.Log("BasicEnemy killed. Score: " + GameManagerGAM105.gm.GetScore());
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
        Debug.Log($"BasicEnemy nhan {finalDamage} damage (goc: {damage}, def: {def})");
        if (currentHP <= 0)
        {
            StartCoroutine(ExplodeAndDestroy());
        }
    }
}
