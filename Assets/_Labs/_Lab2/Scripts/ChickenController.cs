using UnityEngine;

public class ChickenController : MonoBehaviour
{
    public GameObject egg;
    private float nextSpawnTime;
    private Animator animator;

    //Store thoi diem bat dau game 
    // (de reset Time.time ve default moi khi trigger reloading the Scene (nhan nut Replay)
    private static float gameStartTime;
    void Start()
    {
        //Reset time Khi scene reload
        gameStartTime = Time.time;
        nextSpawnTime = Time.time + Random.Range(1f, 5f);
        animator = GetComponent<Animator>();
    }
    void Update()
    {
        //Calculate elapsed time ke tu khi game bat dau (thay vi dung using Time.time truc tiep)
        float elapsed = Time.time - gameStartTime; // Time since game started

        // Tính giá trị thời gian chuẩn hóa 't' cho tiến triển của trò chơi trong 1 phút.
        // Chia cho 60f (tức là 1 phút = 60 giây) sẽ cho ra giá trị từ 0 (lúc bắt đầu) đến 1 (sau 2 phút).
        // Hàm Mathf.Clamp01 đảm bảo giá trị 't' luôn nằm trong khoảng từ 0 đến 1, 
        float t = Mathf.Clamp01(elapsed / 60f); // 0 khi mới bắt đầu, 1 khi đã đủ 1 phút

        // Sử dụng hàm nội suy tuyến tính Lerp để giảm dần khoảng thời gian tối thiểu giữa các lần sinh trứng theo thời gian.
        // Khi t = 0 (bắt đầu trò chơi), minInterval là 1 giây. Khi t = 1 (sau 1 phút), minInterval là 0.05 giây.
        // Khi giá trị 't' tăng từ 0 đến 1, minInterval sẽ chuyển dần từ 1 xuống 0.05 một cách mượt mà.
        float minInterval = Mathf.Lerp(1f, 0.05f, t);

        // Tương tự, sử dụng Lerp để giảm dần khoảng thời gian tối đa giữa các lần sinh trứng.
        // Khi t = 0, maxInterval là 5 giây. Khi t = 1, maxInterval là 0.2 giây.
        // Điều này giúp cho tốc độ sinh trứng tăng dần, trò chơi trở nên khó hơn khi thời gian trôi qua.
        float maxInterval = Mathf.Lerp(5f, 0.2f, t);

        if (Time.time >= nextSpawnTime)
        {
            GameObject newEgg = Instantiate(egg, transform.position, Quaternion.identity);

            // After instantiating the egg, add random spin and a small horizontal velocity to prevent stacking
            Rigidbody2D rb = newEgg.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.angularVelocity = Random.Range(-999f, 999f); // Random spin
            }
            // Set next spawn time to a random interval that gets faster over time
            nextSpawnTime = Time.time + Random.Range(minInterval, maxInterval);
            if (animator != null)
            {
                animator.SetTrigger("LayEgg");
            }
        }
    }
}
