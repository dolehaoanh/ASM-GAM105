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
}