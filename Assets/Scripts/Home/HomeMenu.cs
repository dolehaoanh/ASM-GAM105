using UnityEngine;
using System.Collections; // Required for using Coroutines

public class HomeMenu : MonoBehaviour
{
    [Header("Sound Effect")]
    [Tooltip("The sound to play when a button is clicked.")]
    [SerializeField] private AudioClip buttonClickSound;

    private AudioSource audioSource;
    private bool isTransitioning = false; // Prevents spam-clicking

    private void Awake()
    {
        // Get or add an AudioSource component to this GameObject
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    // This method will be called by the "Gunner" button
    public void OnGunnerClick()
    {
        StartSceneTransition("Map1");
    }

    // This method will be called by the "Bubble" button
    public void OnBubbleClick()
    {
        StartSceneTransition("Lab7");
    }

    // This method will be called by the "Hardest" button
    public void OnHardestClick()
    {
        StartSceneTransition("Lab5Menu");
    }

    // A helper method to start the transition process
    private void StartSceneTransition(string sceneName)
    {
        // If a transition is already in progress, do nothing.
        if (isTransitioning)
        {
            return;
        }
        isTransitioning = true;

        // Start the coroutine to play sound and then load the scene
        StartCoroutine(LoadSceneAfterSound(sceneName));
    }

    private IEnumerator LoadSceneAfterSound(string sceneName)
    {
        // Check if a sound clip is assigned
        if (buttonClickSound != null && audioSource != null)
        {
            // Play the sound effect
            audioSource.PlayOneShot(buttonClickSound);

            // Wait for the duration of the sound clip before proceeding
            yield return new WaitForSeconds(buttonClickSound.length);
        }
        else
        {
            // If no sound, just wait a very short moment as a fallback
            yield return null;
        }

        // Load the new scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}