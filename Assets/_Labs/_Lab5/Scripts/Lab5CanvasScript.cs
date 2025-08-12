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

    // them co bao de chan double click gay tre load
    // isNavigating = true khi da bam mot nut dan den chuyen scene
    private bool isNavigating = false; // ngan user spam click lam reset am thanh

    void Start()
    {
        levelSelectPanel.SetActive(false); // An panel khi bat dau

        playGameButton.onClick.AddListener(OnPlayGameButtonClicked);
        levelSelectButton.onClick.AddListener(OnLevelSelectButtonClicked);

        // Assign listeners for each lab button to play audio and load scene after sound
        lab3Button.onClick.AddListener(()   => OnLabButtonClicked("Lab3"));
        lab4_1Button.onClick.AddListener(() => OnLabButtonClicked("Lab4.1"));
        lab4_2Button.onClick.AddListener(() => OnLabButtonClicked("Lab4.2"));
        lab5_1Button.onClick.AddListener(() => OnLabButtonClicked("Lab5.1"));
        lab5_2Button.onClick.AddListener(() => OnLabButtonClicked("Lab5.2"));
        lab5_3Button.onClick.AddListener(() => OnLabButtonClicked("Lab5.3"));
    }

    void OnPlayGameButtonClicked()
    {
        // tranh double click: neu dang di chuyen scene thi bo qua
        if (isNavigating) return;
        isNavigating = true; // danh dau dang chuan bi chuyen scene
        SetAllButtonsInteractable(false); // tat tat ca button de khong bi spam

        // chi play audio neu chua dang phat
        if (buttonAudio != null && !buttonAudio.isPlaying)
            buttonAudio.Play();

        // chi dung cho het am thanh roi moi load scene
        StartCoroutine(LoadSceneAfterSound("Lab3"));
    }
    void OnLevelSelectButtonClicked()
    {
        // nut nay chi mo panel nen co the khong can khoa dieu huong
        if (buttonAudio != null && !buttonAudio.isPlaying)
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
        // tranh double click: neu dang di chuyen scene thi bo qua
        if (isNavigating) return;
        isNavigating = true; // danh dau dang chuan bi chuyen scene
        SetAllButtonsInteractable(false); // tat tat ca button de khong bi spam

        if (buttonAudio != null && !buttonAudio.isPlaying)
            buttonAudio.Play();

        StartCoroutine(LoadSceneAfterSound(sceneName));
    }

    IEnumerator LoadSceneAfterSound(string sceneName)
    {
        // doi am thanh ket thuc (khong bi reset vi da chan double click)
        if (buttonAudio != null)
            yield return new WaitWhile(() => buttonAudio.isPlaying);

        SceneManager.LoadScene(sceneName);
    }

    // helper: bat/tat kha nang bam tat ca button tren UI nay
    private void SetAllButtonsInteractable(bool interactable)
    {
        // method nay giup tranh user spam click lam reset am thanh
        if (playGameButton) playGameButton.interactable = interactable;
        if (levelSelectButton) levelSelectButton.interactable = interactable;
        if (lab3Button) lab3Button.interactable = interactable;
        if (lab4_1Button) lab4_1Button.interactable = interactable;
        if (lab4_2Button) lab4_2Button.interactable = interactable;
        if (lab5_1Button) lab5_1Button.interactable = interactable;
        if (lab5_2Button) lab5_2Button.interactable = interactable;
        if (lab5_3Button) lab5_3Button.interactable = interactable;
    }
}