using System.Collections;
using UnityEngine;

public class SpawnEnemyAfter1Second : MonoBehaviour
{
    [Header("LOAI ENEMY SE SPAWN")]
    [SerializeField] GameObject enemyPrefab; // Prefab cua Enemy can spawn
    float timer = 1f;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(SpawnEnemy());
        }
    }

    private IEnumerator SpawnEnemy()
    {
        yield return new WaitForSeconds(timer);
        Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        Debug.Log("Enemy spawned at: " + transform.position);
    }
}
