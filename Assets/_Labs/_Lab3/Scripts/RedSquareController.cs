using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class RedSquareController : MonoBehaviour
{
    public TMP_Text finishTimeText;
    public GameObject youWinPanel;
    public AudioSource backgroundMusic;
    public AudioSource happyWinTune;
    public AudioSource boinkWhenHit;
    public int totalYellowDots = 3;
    private int collectedYellowDots = 0;

    public GameStatsScriptableObject gameStatsSO; // Kéo asset dùng chung vào đây
    public TopBarUI topBarUI;

    void Start()
    {
        // Cập nhật số lần chết lên UI ngay khi bắt đầu scene
        if (topBarUI != null && gameStatsSO != null)
            topBarUI.UpdateDeaths(gameStatsSO.totalDeaths);
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(horizontal, vertical, 0).normalized;
        transform.Translate(movement * 5f * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.name.StartsWith("YellowDot"))
        {
            collectedYellowDots++;
            Debug.Log("RedSquareController: Yellow Dot Collected");
            Destroy(col.gameObject);
        }
        if (col.gameObject.name.StartsWith("circle") || col.gameObject.name.StartsWith("Chaser") || col.gameObject.name.StartsWith("SpinningFan"))
        {
            // Tăng số lần chết toàn cục
            if (gameStatsSO != null)
            {
                gameStatsSO.totalDeaths++;
                if (topBarUI != null)
                    topBarUI.UpdateDeaths(gameStatsSO.totalDeaths);
            }

            Debug.Log("RedSquareController: Circle Triggered");
            Vector2 firstPosition = new Vector2(-6, 0);
            transform.position = firstPosition;
            if (boinkWhenHit != null)
                boinkWhenHit.Play();
        }

        if (col.gameObject.name.Equals("box"))
        {
            Debug.Log("RedSquareController: Box Triggered");
            if (collectedYellowDots >= totalYellowDots)
            {
                int displayTime = Mathf.FloorToInt(Time.time);
                if (gameStatsSO != null)
                {
                    int levelIndex = GetLevelIndexBySceneName(SceneManager.GetActiveScene().name);
                    gameStatsSO.SetCompletionTime(levelIndex, Time.timeSinceLevelLoad);
                    gameStatsSO.displayTime = displayTime;
                    Debug.Log("RedSquareController: Game Timer Updated to " + displayTime);
                }
                else
                {
                    Debug.LogError("RedSquareController: GameStatsScriptableObject is not assigned!");
                }
                if (finishTimeText != null && gameStatsSO != null)
                    finishTimeText.text = "Time: " + gameStatsSO.displayTime + " seconds";

                Debug.Log("RedSquareController: You Win!");
                youWinPanel.SetActive(true);
                if (backgroundMusic != null)
                    backgroundMusic.Stop();
                if (happyWinTune != null)
                    happyWinTune.Play();

                Time.timeScale = 0f;
            }
            else
            {
                Debug.Log("RedSquareController: Not enough yellow dots collected!");
                return;
            }
        }
    }

    public void LoadSceneByName(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    int GetLevelIndexBySceneName(string sceneName)
    {
        switch (sceneName)
        {
            case "Lab3": return 0;
            case "Lab4.1": return 1;
            case "Lab4.2": return 2;
            case "Lab5.1": return 3;
            case "Lab5.2": return 4;
            case "Lab5.3": return 5;
            default: return -1;
        }
    }
}
