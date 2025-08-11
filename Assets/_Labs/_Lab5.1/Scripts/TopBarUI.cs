using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI; // Them de su dung Button

public class TopBarUI : MonoBehaviour
{
    public TMP_Text levelText;
    public TMP_Text deathText;
    public Button menuButton; // Assign trong Inspector

    void Start()
    {
        levelText.text = "Current Level: " + SceneManager.GetActiveScene().name;
        // UpdateDeaths(0); // Set bo dem deaths = 0 khi bat dau <-- khong dung nua vi chuyen sang luu bang Scriptable Object

        if (menuButton != null)
            menuButton.onClick.AddListener(OnMenuButtonClicked);
    }

    public void UpdateDeaths(int deaths)
    {
        deathText.text = "Deaths: " + deaths;
    }

    void OnMenuButtonClicked()
    {
        SceneManager.LoadScene("Lab5Menu");
    }
}