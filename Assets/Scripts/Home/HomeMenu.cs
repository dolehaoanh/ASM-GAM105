using UnityEngine;
using System.Collections; // Cần cho Coroutines

public class HomeMenu : MonoBehaviour
{
    [Header("SFX")]
    [Tooltip("Âm thanh khi ấn nút ở menu")]
    [SerializeField] private AudioClip buttonClickSound;

    private AudioSource audioSource;
    private bool isTransitioning = false; // Chống spam click

    private void Awake()
    {
        Time.timeScale = 1f; // QUAN TRỌNG: Đảm bảo thời gian game trôi bình thường khi vào menu - nếu không các nút sẽ mất tác dụng do chết trong game set timeScale về 0 và ngừng các Coroutine vô tận

        // Lấy hoặc thêm AudioSource component vào đối tượng này
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    // Chạy Galaxy Gunner
    public void OnGunnerClick()
    {
        StartSceneTransition("Map1");
    }

    // Chạy Bubble Pops
    public void OnBubbleClick()
    {
        StartSceneTransition("Lab7");
    }

    // Chạy World's Hardest Game
    public void OnHardestClick()
    {
        StartSceneTransition("Lab5Menu");
    }

    // Click QUIT
    public void OnQuitClick()
    {
        if (isTransitioning) // Nếu đang transition --> không làm gì cả

        {
            return;
        }
        isTransitioning = true;

        StartCoroutine(QuitAfterSound());
    }

    // helper method để bắt đầu Scene transition
    private void StartSceneTransition(string sceneName)
    {
        if (isTransitioning) // Nếu đang transition --> không làm gì
        {
            return;
        }
        isTransitioning = true;

        // Chạy Coroutine để load scene sau sfx
        StartCoroutine(LoadSceneAfterSound(sceneName));
    }

    private IEnumerator LoadSceneAfterSound(string sceneName)
    {
        // Kiểm tra sound clip xem đã assign sound clip chưa
        if (buttonClickSound != null && audioSource != null)
        {
            // Play sfx
            audioSource.PlayOneShot(buttonClickSound);

            // Đợi sfx chạy hết - dung WaitForSecondsRealtime để không bị ảnh hưởng bởi timeScale
            yield return new WaitForSecondsRealtime(buttonClickSound.length);
        }
        else
        {
            // Nếu không có sfx, trả về null để tiếp tục
            yield return null;
        }

        // Load scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    private IEnumerator QuitAfterSound()
    {
        if (buttonClickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(buttonClickSound);

            yield return new WaitForSecondsRealtime(buttonClickSound.length);
        }
        else
        {
            yield return null;
        }

        Debug.Log("Đang thoát game...");
        Application.Quit();

        // Nếu đang chạy trong Unity Editor --> dừng Play
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}