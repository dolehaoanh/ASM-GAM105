using UnityEngine;

public class QuitGameButton : MonoBehaviour
{
    // Gọi method này nhấn Quit
    public void QuitGame()
    {
        Application.Quit();

        // Nếu đang chạy trong Editor thì ngừng lại
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}