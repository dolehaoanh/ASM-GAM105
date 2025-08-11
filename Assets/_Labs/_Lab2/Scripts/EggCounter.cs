using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System; // Them de dieu khien HP bar
public class EggCounter : MonoBehaviour
{
    //Cac fields can thiet de dieu khien hpBar
    public Slider hpBar; //Drag va assign qua inspector
    public Slider hpBar2; //Drag va assign qua inspector

    public int maxHP = 100; //Max HP
    public int currentHP = 50; //HP hien tai


    public TMP_Text counterText;
    public TMP_Text brokenCounterText;
    // Keo + tha cac truong chua cac elemnt cho GameOver va YouWin UI
    public GameObject gameOverPanel;
    public GameObject youWinPanel;

    public AudioSource backgroundMusic; //Drag and assign qua inspector
    public AudioSource sadEndingTune; //Drag and assign qua inspector
    public AudioSource happyWinTune; //Drag and assign qua inspector

    public int count = 0;
    private int brokenCount = 0;

    void Start()
    {
        currentHP = maxHP/2; // Khoi tao HP hien tai bang maxHP/2 (tuc 50)
        if (hpBar != null)
        {
            hpBar.maxValue = maxHP; // Dat gia tri max value cho HP bar
            hpBar.value = currentHP; // dat gia tri hien tai cho HP bar
        }
        if (hpBar2 != null)
        {
            hpBar2.maxValue = maxHP; // Dat gia tri max value cho HP bar 2
            hpBar2.value = currentHP; // dat gia tri hien tai cho HP bar 2
        }
    }
    public void Increment()
    {
        count++;
        counterText.text = "Eggs: " + count + "/100";
        //Them 1 vao HP moi lan nhat duoc trung, nhung dam bao ko vuot qua maxHP
        currentHP = Mathf.Min(maxHP, currentHP + 1);
        if (hpBar != null)
        {
            hpBar.value = currentHP; // Cap nhat gia tri HP bar
        }
        if (hpBar2 != null)
        {
            hpBar2.value = currentHP; // Cap nhat gia tri HP bar 2 (hinh trai tim)
        }

        //Hien thi YouWinPanel khi 100 eggs da collected
        if (currentHP >= maxHP)
        {
            if (youWinPanel != null)
            {
                //Enble YouWinPanel
                youWinPanel.SetActive(true);
            }
            if (backgroundMusic != null)
                backgroundMusic.Stop();
            if (happyWinTune != null)
                happyWinTune.Play();

            //Stop game bang cach dat setting timescale ve 0
            Time.timeScale = 0f;
        }
    }
    public void IncrementBroken()
    {
        brokenCount++;
        brokenCounterText.text = "Broken Eggs: " + brokenCount + "/100";

        currentHP = Mathf.Max(0, currentHP - 1); // Giam HP hien tai dong thoi dam bao HP khong am
        if (hpBar != null)
        {
            hpBar.value = currentHP; // Cap nhat gia tri HP bar
        }
        if (hpBar2 != null)
        {
            hpBar2.value = currentHP; // Cap nhat gia tri HP bar 2 (hinh trai tim)
        }
        //GameOver khi so broken eggs dat 100
        if (brokenCount >= 100 || currentHP == 0)
        {
            //Enable (tick) GameOverPanel chua GameOver image
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);
            if (backgroundMusic != null)
                backgroundMusic.Stop();
            if (sadEndingTune != null)
                sadEndingTune.Play();

            //Stop game bang cach dat setting timescale ve 0
            Time.timeScale = 0f;
        }
    }
    public void ReplayGame()
    {
        //Restore time scale ve normal
        Time.timeScale = 1f;
        //Reload scene de choi lay tu dau
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
