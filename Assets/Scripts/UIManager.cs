using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class UIManager : MonoBehaviour
{
    [Header("UI Elements")] //hien thi cac thanh phan hien thi trong inpector thanh nhom

    [Tooltip("Text hien thi so mau cua Player")] // Hien thi tooltip khi hover chuot vao
    public TextMeshProUGUI health_Text;
    [Tooltip("Text hien thi atk cua Player")]
    public TextMeshProUGUI atk_Text;
    [Tooltip("Text hien thi def cua Player")]
    public TextMeshProUGUI score_Text;
    public TextMeshProUGUI def_Text;
    public TextMeshProUGUI speed_Text;

    // THEM SAU NAY:
    // public TextMeshProUGUI level_Text;
    // public TextMeshProUGUI gameLevel_Text;

    [Header("Settings Panel")]
    [Tooltip("Settings UI panel (assign o Inspector)")]
    public GameObject settingsPanel; // <-- Keo DOI TUONG CHUA COMPONENT SCRIPT UIMANANGER VAO CHU KO PHAI KEO SCRIPT UIMANAGER.CS VAO !!
    [Header("High Score Board")] // Nhom cac thanh phan trong inspector theo de muc
    [Tooltip("Bang highscore xuat hien khi Player chet")] // Hien thi tooltip khi hover chuot vao
    public GameObject highScore_Board_Panel;
    [Tooltip("Phan tieu de, se hien thi your score hoac highscore tuy vao diem so nguoi choi dat duoc")]
    public TextMeshProUGUI highScore__Board_Title; // Hien thi highscore
    [Tooltip("Diem so cua nguoi choi hien thi trong bang highscore khi nguoi choi chet")]
    public TextMeshProUGUI highScore__Board_Score;


    //Test slider thu nghiem (ko lien quan den code game)
    [Range(0f, 1f)]
    public float testslider;


    // 1. Chi hien thi HP la so nguyen khong co thap phan
    // 2. Cap nhat text va lam flash icon mau khi thay doi
    // (Goi FlashIcon de lam icon mo di mot chut roi hien lai)
    public void SetUIHealthText(string health)
    {
        health_Text.text = health;
        FlashIcon(healthIcon, ref healthFlashRoutine);
    }
    public void SetUIAtkDmgText(string atk)
    {
        atk_Text.text = atk;
        FlashIcon(attackIcon, ref attackFlashRoutine);
    }
    public void SetUIDefText(string def)
    {
        def_Text.text = def;
        FlashIcon(defenseIcon, ref defenseFlashRoutine);
    }
    public void SetUISpeedText(string speed)
    {
        speed_Text.text = speed;
        FlashIcon(speedIcon, ref speedFlashRoutine);
    }

    //CODE HIGHSCOREBOARD TIEP:
    //2 nut cua baong highscore:
    public void Home_Button()
    {
        SceneManager.LoadScene(0); // Load scene Home co index la 0
    }
    public void Replay_Button()
    {
        // CODE LOAD SCENE HIEN TAI :SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Load lai scene hien tai
        SceneManager.LoadScene(1); //Cach don gian neu biet ro chi load scene nay trong truong hop nay

    }
    //Khi nguoi choi chet -> hien thi bang highscore
    public void Open_HighScoreBoard()
    {
        highScore_Board_Panel.SetActive(true);
    }

    // Goi ham nay khi SCORE UI element duoc click de mo Settings panel
    public void OpenSettingsPanel()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }


    // TOAN BO CODE MOI DE FLASH ICON:
    // Icon cua cac chi so (keo tu Inspector vao day)
    [Header("Stat Icons")]
    public Image healthIcon;
    public Image attackIcon;
    public Image defenseIcon;
    public Image speedIcon;
    public Image scoreIcon; // Icon hien thi diem so

    // Thoi gian va mau sac flash
    private readonly float flashDuration = 0.2f;
    private readonly float flashAlpha = 0.3f; // Alpha khi flash (0 = trong suot, 1 = binh thuong)


    // Coroutine cho tung icon
    private Coroutine healthFlashRoutine;
    private Coroutine attackFlashRoutine;
    private Coroutine defenseFlashRoutine;
    private Coroutine speedFlashRoutine;
    private Coroutine scoreFlashRoutine;
    // Cap nhat text va lam flash icon diem so khi thay doi
    public void SetUIScoreText(string score)
    {
        score_Text.text = score;
        FlashIcon(scoreIcon, ref scoreFlashRoutine);
    }

    // Luu lai alpha goc cua moi icon de dam bao tra ve dung gia tri
    private readonly System.Collections.Generic.Dictionary<Image, float> originalAlphas = new System.Collections.Generic.Dictionary<Image, float>();

    // Ham nay duoc goi moi khi chi so tuong ung thay doi
    // icon: hinh anh can flash
    // routine: bien luu tru coroutine de dam bao chi co 1 flash chay cung luc tren moi icon
    private void FlashIcon(Image icon, ref Coroutine routine)
    {
        if (icon == null) return; // Neu chua gan icon thi bo qua
        // Luu lai alpha goc neu chua co
        if (!originalAlphas.ContainsKey(icon))
    // Luon cap nhat alpha goc moi lan flash (neu icon co the bi thay doi tu ngoai)
    originalAlphas[icon] = icon.color.a;
        if (routine != null) StopCoroutine(routine); // Neu dang co flash chay thi dung lai de khong bi xung dot
        routine = StartCoroutine(FlashCoroutine(icon)); // Bat coroutine moi de flash icon
    }

    // Coroutine nay se lam icon mo di mot chut roi tra ve trang thai cu
    // icon: hinh anh se bi mo di tam thoi
    // Flash icon 2 lan (2 blink) moi lan cap nhat
    private IEnumerator FlashCoroutine(Image icon)
    {
        float originalAlpha = originalAlphas.ContainsKey(icon) ? originalAlphas[icon] : 1f;
        Color c = icon.color;
        for (int i = 0; i < 2; i++)
        {
            icon.color = new Color(c.r, c.g, c.b, flashAlpha); // Lam mo icon
            yield return new WaitForSeconds(flashDuration);
            icon.color = new Color(c.r, c.g, c.b, originalAlpha); // Hien lai
            yield return new WaitForSeconds(flashDuration);
        }
    }
} 
