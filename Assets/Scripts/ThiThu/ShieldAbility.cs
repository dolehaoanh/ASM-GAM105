using UnityEngine;
using System.Collections;

public class ShieldAbility : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private KeyCode activationKey = KeyCode.T;
    [SerializeField] private float shieldDuration = 2f;
    [SerializeField] private float shieldCooldown = 5f;

    [Header("Tham chieu den component")]
    [SerializeField] private GameObject shieldVisual;

    // Private state variables
    private PlayerController playerController;
    private bool isAbilityActive = false;
    private float lastActivationTime = -99f; 
    private void Start()
    {
        playerController = GetComponent<PlayerController>();

        // Dam bao shield tat khi bat dau game
        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(activationKey) && !isAbilityActive && Time.time >= lastActivationTime + shieldCooldown)
        {
            StartCoroutine(ActivateShield());
        }
    }

    private IEnumerator ActivateShield()
    {
        isAbilityActive = true;
        lastActivationTime = Time.time;
        if (playerController != null) playerController.SetInvincibility(true);
        if (shieldVisual != null) shieldVisual.SetActive(true);

        yield return new WaitForSeconds(shieldDuration);

        if (shieldVisual != null) shieldVisual.SetActive(false);
        if (playerController != null) playerController.SetInvincibility(false);
        isAbilityActive = false;
    }
}
