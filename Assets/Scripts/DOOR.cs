using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class DOOR : MonoBehaviour
{
    [Header("Door Settings")]
    [Tooltip("Phim de Player tuong tac voi Door")]
    [SerializeField] private KeyCode interactionKey = KeyCode.E;
    [Tooltip("Ten Trigger trong Animator de mo cua")]
    [SerializeField] private string openTriggerName = "Open";
    [Tooltip("Ten Trigger trong Animator de dong cua")]
    [SerializeField] private string closeTriggerName = "Close";

    [Header("Scene Loading")]
    [Tooltip("Ten cua scene se duoc load khi mo cua")]
    [SerializeField] private string sceneToLoad = "Map2";
    [Tooltip("Thoi gian cho truoc khi load scene moi (de animation kip chay)")]
    [SerializeField] private float sceneLoadDelay = 1f;

    [Header("SFX")]
    [Tooltip("Am thanh phat khi cua mo")]
    [SerializeField] private AudioClip doorOpenSFX;

    //Variables de luu cac component va trang thai
    private Animator doorAnimator;
    private AudioSource audioSource;
    private bool isPlayerInRange = false;
    private bool isOpened = false;
    // --- CHUC NANG BO SUNG : TU DONG CUA
    private Coroutine closeCoroutine = null; //Bien de luu coroutine dong cua

    void Start ()
    {
        // Tu dong lay cac components can thiet tu object nay
        doorAnimator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        // Kiem tra va tu dong them AudioSource neu chua co
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }
    void Update ()
    {
        // Chi kiem tra input neu player dang o trong vung va cham va cua chua mo
        if (isPlayerInRange && !isOpened && Input.GetKeyDown(interactionKey))
        {
            OpenTheDoor();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiem tra collision co phai la Player khong
        if(collision.CompareTag("Player"))
        {
            isPlayerInRange = true; // Dat trang thai la Player dang trong range
            // Debug.Log ("Player in range of Door")

            // -- NEU PLAYER QUAY LAI = HUY COROUTINE DONG CUA
            if (closeCoroutine != null)
            {
                StopCoroutine(closeCoroutine); // Dung coroutine dong cua neu dang chay
                closeCoroutine = null; // Reset bien de tranh loi
            }

        } 
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            isPlayerInRange = false; // Dat trang thai la Player khong con trong range
            // Debug.Log ("Player exited range of Door")

            // -- NEU CUA DA MO, BAT DAU DEM NGUOC DE DONG CUA SAU 1.5 GIAY BANG COROUTINE
            if (isOpened)
            {
                closeCoroutine = StartCoroutine(CloseDoorAfterDelay(1.5f));
            }
        }
    }
    private void OpenTheDoor()
    {
        isOpened = true; //Danh dau la cua da mo de tranh kich hoat lai
        // Chay animation mo cua
        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger(openTriggerName);
        }
        //Phat am thanh mo cua
        if (audioSource != null && doorOpenSFX != null)
        {
            audioSource.PlayOneShot(doorOpenSFX);
        }
        // Bat dau coroutine de load scene sau mot khoang thoi gian
        StartCoroutine(LoadSceneAfterDelay(sceneLoadDelay));
    }
    private IEnumerator CloseDoorAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        // Sau khi doi het duration cua delay, kich hoat animation dong cua
        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger(closeTriggerName);
        }
        //Reset trang thai de co the mo lai
        isOpened = false;
        closeCoroutine = null;
    }

    private IEnumerator LoadSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneToLoad);
    }
}
