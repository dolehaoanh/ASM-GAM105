using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject prefabToSpawn;
    public GameObject redSquare;
    private float spawnTimer = 0f;
    private float spawnInterval = 3f; // Start slow (seconds)
    private float minInterval = 0.5f; // Fastest spawn rate
    private float rampUpDuration = 60f; // Time in seconds to reach fastest rate

    void Start()
    {
        // Spawn the first chaser immediately
        GameObject newChaser = Instantiate(prefabToSpawn, transform.position, Quaternion.identity);
        if (redSquare != null)
        {
            Vector3 direction = (redSquare.transform.position - newChaser.transform.position).normalized;
            Rigidbody2D rb = newChaser.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = direction * 2f;
            }
        }
        spawnTimer = 0f; // Reset timer after first spawn
    }

    void Update()
    {
        spawnTimer += Time.deltaTime;

        // Gradually decrease spawnInterval over time
        float t = Mathf.Clamp01(Time.timeSinceLevelLoad / rampUpDuration);
        spawnInterval = Mathf.Lerp(3f, minInterval, t);

        if (spawnTimer >= spawnInterval)
        {
            GameObject newChaser = Instantiate(prefabToSpawn, transform.position, Quaternion.identity);

            if (redSquare != null)
            {
                Vector3 direction = (redSquare.transform.position - newChaser.transform.position).normalized;
                Rigidbody2D rb = newChaser.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = direction * 2f;
                }
            }

            spawnTimer = 0f; // Reset timer
        }
    }
}
