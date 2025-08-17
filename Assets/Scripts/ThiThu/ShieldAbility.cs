using UnityEngine;
using System.Collections;

public class ShieldAbility : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Activation key")]
    [SerializeField] private KeyCode activationKey = KeyCode.T;
    [SerializeField] private float shieldDuration = 2f;

    [Header("Component References")]
    [Tooltip("visual GameObject - assign in Inspector")]
    [SerializeField] private GameObject shieldVisual;

    // Private state variables
    private PlayerController playerController;
    private bool isAbilityActive = false;

    private void Start()
    {
        // Get a reference to the PlayerController to set invincibility
        playerController = GetComponent<PlayerController>();

        // Dam bao shield tat khi bat dau game
        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }
    }

    private void Update()
    {
        // 1.Check for input 2. ensure ability isn't already running
        if (Input.GetKeyDown(activationKey) && !isAbilityActive)
        {
            StartCoroutine(ActivateShield());
        }
    }

    private IEnumerator ActivateShield()
    {
        // Ability activated
        isAbilityActive = true;
        if (playerController != null) playerController.SetInvincibility(true);
        if (shieldVisual != null) shieldVisual.SetActive(true);

        // Wait duration
        yield return new WaitForSeconds(shieldDuration);

        // End of Ability
        if (shieldVisual != null) shieldVisual.SetActive(false);
        if (playerController != null) playerController.SetInvincibility(false);
        isAbilityActive = false;
    }
}
