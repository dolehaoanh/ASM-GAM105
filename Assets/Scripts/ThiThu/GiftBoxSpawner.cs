using UnityEngine;
using System.Collections;

public class GiftBoxSpawner : MonoBehaviour
{
    [Header("Thiet lap Spawner")]
    [SerializeField] private GameObject giftBoxPrefab;
    [SerializeField] private float minSpawnTime = 0f;
    [SerializeField] private float maxSpawnTime = 10f;

    void Start()
    {
        // chay spawn loop khi game bat dau
        StartCoroutine(SpawnGiftBoxRoutine());
    }

    private IEnumerator SpawnGiftBoxRoutine()
    {
        // Vong lap vo tan - chay ngam trong suot game
        while (true)
        {
            // Doi mot khoang thoi gian ngau nhien
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);

            // Chi spawn neu co prefab va player con song
            if (giftBoxPrefab != null && PlayerController.Instance != null && !PlayerController.Instance.dead)
            {
                SpawnBoxInView();
            }
        }
    }

    private void SpawnBoxInView()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return; // An toan neu khong tim thay camera

        // Tinh toan bien cua man hinh voi mot khoang dem nho
        Vector3 bottomLeft = mainCamera.ViewportToWorldPoint(new Vector3(0.1f, 0.1f, mainCamera.nearClipPlane));
        Vector3 topRight = mainCamera.ViewportToWorldPoint(new Vector3(0.9f, 0.9f, mainCamera.nearClipPlane));

        float randomX = Random.Range(bottomLeft.x, topRight.x);
        float randomY = Random.Range(bottomLeft.y, topRight.y);

        Vector3 spawnPosition = new Vector3(randomX, randomY, 0);

        // Tao hop qua tai vi tri da tinh
        Instantiate(giftBoxPrefab, spawnPosition, Quaternion.identity);
    }
}