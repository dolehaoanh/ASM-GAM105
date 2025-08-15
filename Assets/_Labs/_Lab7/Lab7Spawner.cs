using System.Collections;
using UnityEngine;
using TMPro;

public class Lab7Spawner : MonoBehaviour
{

    // CODE MOI: Tao singleton instance cuar Lab7Spawner
    public static Lab7Spawner instance;


    public GameObject spherePrefab; // Prefab cua qua cau
    public Sprite[] ballSprites; // Mang chua cac sprite cua ball
    public TMP_Text ballCountText; // Kéo TMP Text từ Canvas vào đây


    // CODE MOI: Spawner se quan ly luon diem so thay vi Lab7Ball.cs
    private int ballClickCount = 0;
    void Awake()
    {
        //Thiet lap singleton instance
        instance = this;
    }


    void Start()
    {
        // Reset biến đếm khi bắt đầu game
        ballClickCount = 0;
        ballCountText.text = "0";

        //Bat dau Coroutine de lien tuc tao qua cau
        StartCoroutine(SpawnSpheres());
    }


    //HAM MOI: De script khac (Lab7Ball) co the bao cho Spawner tang Score
    public void IncrementScore()
    {
        ballClickCount++;
        ballCountText.text = ballClickCount.ToString();
    }


    IEnumerator SpawnSpheres()
    {
        float waitTime = 1f; // Thời gian chờ ban đầu - 1 giây
        float minWaitTime = 1f / 3.33f; // Thời gian chờ nhỏ nhất, tối đa nhanh hơn 3.33 lần
        float decreasePercent = 0.99f; // Mỗi lần giảm 5% (giá trị từ 0 đến 1, càng nhỏ càng giảm nhanh)

        while (true)
        {
            // Tạo ra một quả cầu ở vị trí ngẫu nhiên
            float randomX = Random.Range(-5f, 5f);
            Vector3 spawnPosition = new Vector3(randomX, -5f, 0f);
            GameObject sphere = Instantiate(spherePrefab, spawnPosition, Quaternion.identity);

            // CACH QUAN LY ARRAY BALL SPRITES CU:
            //  //Gửi các sprite ngẫu nhiên vào quả cầu được tạo ra
            //    Lab7Ball ballScript = sphere.GetComponent<Lab7Ball>();
            //    if (ballScript != null)
            //    ballScript.ballSprites = ballSprites;

            // LOGIC MOI: Spawner se quan ly sprite của quả cầu
            SpriteRenderer sr = sphere.GetComponent<SpriteRenderer>();
            int randomIndex = Random.Range(0, ballSprites.Length);
            sr.sprite = ballSprites[randomIndex];


            // Đợi trước khi tạo quả cầu tiếp theo
            yield return new WaitForSeconds(waitTime);

            // Giảm thời gian chờ theo tỷ lệ phần trăm để mượt mà
            if (waitTime > minWaitTime)
                waitTime = Mathf.Max(waitTime * decreasePercent, minWaitTime);
        }
    }
}
