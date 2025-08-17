using UnityEditor;
using UnityEngine;

public class DebugTools
{
    // Thong tin phai match voi key trong GameManagerGAM105.cs
    private const string HIGH_SCORE_KEY = "HighScore";

    [MenuItem("Tools/Reset High Score")]
    public static void ResetHighScore()
    {
        // Confirmation dialog to prevent misclick
        if (EditorUtility.DisplayDialog("Reset High Score",
            "Dat highscore ve 0?",
            "Reset!", "Cancel"))
        {
            PlayerPrefs.SetInt(HIGH_SCORE_KEY, 0);
            PlayerPrefs.Save();
            Debug.Log("Da reset HighScore ve to 0.");
        }
    }

    // --- DEBUG METHOD - SET HP PLAYER VE 1, CHI HOAT DONG O PLAY MODE ---
    [MenuItem("Tools/Set Player Health to 1")]
    public static void SetPlayerHealthToOne()
    {
        // Chi hoat dong khi game dang chay trong Editor
        if (!Application.isPlaying)
        {
            Debug.LogError("Chi kha dung trong Play Mode.");
            return;
        }

        // Tim PlayerController thong qua Singleton pattern
        PlayerController player = PlayerController.Instance;
        if (player != null)
        {
            // Goi phuong thuc debug moi ma chung ta da them vao
            player.Debug_SetHealth(1f);
        }
        else
        {
            Debug.LogError("Ko tim thay PlayerController instance trong scene.");
        }
    }
}