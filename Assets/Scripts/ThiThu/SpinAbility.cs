using UnityEngine;
using System.Collections;

public class SpinAbility : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Phim de kich hoat xoay.")]
    [SerializeField] private KeyCode activationKey = KeyCode.R;
    [Tooltip("Thoi gian de hoan thanh mot vong xoay (giay).")]
    [SerializeField] private float spinDuration = 1f;

    [Header("Am thanh")]
    [Tooltip("Am thanh se phat khi xoay.")]
    [SerializeField] private AudioClip spinSfx;
    [Tooltip("AudioSource de phat am thanh. Neu de trong, se tu tim.")]
    [SerializeField] private AudioSource audioSource;

    // Bien de luu trang thai
    private bool isSpinning = false;

    void Start()
    {
        // Tu dong tim AudioSource neu chua duoc gan
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        // Kiem tra input va dam bao khong dang xoay
        if (Input.GetKeyDown(activationKey) && !isSpinning)
        {
            StartCoroutine(SpinSequence());
        }
    }

    private IEnumerator SpinSequence()
    {
        isSpinning = true;

        // Phat am thanh (neu khong bi mute)
        if (audioSource != null && spinSfx != null)
        {
            audioSource.PlayOneShot(spinSfx);
        }

        float elapsedTime = 0f;
        float degreesPerSecond = 360f / spinDuration;
        Quaternion startRotation = transform.rotation;

        while (elapsedTime < spinDuration)
        {
            // Xoay player quanh truc Z
            transform.Rotate(0, 0, -degreesPerSecond * Time.deltaTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Dam bao player quay ve dung huong ban dau de tranh sai so
        transform.rotation = startRotation;

        isSpinning = false;
    }
}