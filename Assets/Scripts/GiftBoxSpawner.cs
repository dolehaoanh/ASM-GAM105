using UnityEngine;
using System.Collections;

public class GiftBoxSpawner : MonoBehaviour
{
    [Header("Thiet lap Spawner")]
    [SerializeField] private GameObject giftBoxPrefab;
    [SerializeField] private float minSpawnTime = 33f;
    [SerializeField] private float maxSpawnTime = 177f;
    [SerializeField] private LayerMask obstacleLayer; // Layer cua tuong/chuong ngai vat

    private GameObject activeGiftBox; // Track gift box da duoc spawn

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

            // Chi spawn neu ko co box nao va player dang alive
            if (giftBoxPrefab != null && PlayerController.Instance != null && !PlayerController.Instance.Dead && activeGiftBox == null)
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

        Vector3 spawnPosition = Vector3.zero;
        bool validPositionFound = false;
        int attempts = 0;

        // Thu tim vi tri hop le toi da 10 lan
        while (!validPositionFound && attempts < 10)
        {
            attempts++;
            float randomX = Random.Range(bottomLeft.x, topRight.x);
            float randomY = Random.Range(bottomLeft.y, topRight.y);
            Vector3 candidatePos = new Vector3(randomX, randomY, 0);

            // Kiem tra xem co va cham voi obstacle khong (ban kinh 0.5f)
            // Neu obstacleLayer chua duoc set, no se check tat ca cac layer (mac dinh)
            Collider2D hit = Physics2D.OverlapCircle(candidatePos, 0.5f, obstacleLayer);
            
            if (hit == null)
            {
                spawnPosition = candidatePos;
                validPositionFound = true;
            }
        }

        if (validPositionFound)
        {
            // Spawn and track the box
            activeGiftBox = Instantiate(giftBoxPrefab, spawnPosition, Quaternion.identity);

            // Listen for box destruction (de clear reference)
            GiftBox giftBoxScript = activeGiftBox.GetComponent<GiftBox>();
            if (giftBoxScript != null)
            {
                giftBoxScript.OnPickedUp += HandleGiftBoxPickedUp;
            }
        }
        else
        {
            Debug.LogWarning("GiftBoxSpawner: Khong tim thay vi tri spawn hop le sau 10 lan thu!");
        }
    }

    // Callback to clear reference when box is picked up
    private void HandleGiftBoxPickedUp()
    {
        activeGiftBox = null;
    }
}