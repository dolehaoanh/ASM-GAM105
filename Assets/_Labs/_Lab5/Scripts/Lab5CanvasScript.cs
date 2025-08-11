using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Rendering;

public class Lab5CanvasScript : MonoBehaviour
{
    public Button playGameButton; // Assign trong Inspector
    public Button levelSelectButton; // Assign trong Inspector
    public GameObject levelSelectPanel; // Assign trong Inspector
    public AudioSource buttonAudio; // Assign trong Inspector

    //Buttons to load each Lab level
    public Button lab3Button; // Assign trong Inspector
    public Button lab4_1Button; // Assign trong Inspector
    public Button lab4_2Button; // Assign trong Inspector
    public Button lab5_1Button; // Assign trong Inspector
    public Button lab5_2Button; // Assign trong Inspector
    public Button lab5_3Button; // Assign trong Inspector

    void Start()
    {
        levelSelectPanel.SetActive(false); // Ẩn panel khi bắt đầu

        playGameButton.onClick.AddListener(OnPlayGameButtonClicked);
        levelSelectButton.onClick.AddListener(OnLevelSelectButtonClicked);

        // Assign listeners for each lab button to play audio and load scene after sound
        lab3Button.onClick.AddListener(() => OnLabButtonClicked("Lab3"));
        lab4_1Button.onClick.AddListener(() => OnLabButtonClicked("Lab4.1"));
        lab4_2Button.onClick.AddListener(() => OnLabButtonClicked("Lab4.2"));
        lab5_1Button.onClick.AddListener(() => OnLabButtonClicked("Lab5.1"));
        lab5_2Button.onClick.AddListener(() => OnLabButtonClicked("Lab5.2"));
        lab5_3Button.onClick.AddListener(() => OnLabButtonClicked("Lab5.3"));
    }

    void OnPlayGameButtonClicked()
    {
        if (buttonAudio != null)
            buttonAudio.Play();

        // Only use the coroutine to load the scene after the sound
        StartCoroutine(LoadSceneAfterSound("Lab3"));
    }
    void OnLevelSelectButtonClicked()
    {
        if (buttonAudio != null)
            buttonAudio.Play();

        ShowPanel();
    }
    void ShowPanel()
    {
        if (levelSelectPanel != null)
            levelSelectPanel.SetActive(true);
    }
    void OnLabButtonClicked(string sceneName)
    {
        if (buttonAudio != null)
            buttonAudio.Play();

        StartCoroutine(LoadSceneAfterSound(sceneName));
    }

    IEnumerator LoadSceneAfterSound(string sceneName)
    {
        if (buttonAudio != null)
            yield return new WaitWhile(() => buttonAudio.isPlaying);

        SceneManager.LoadScene(sceneName);
    }
}