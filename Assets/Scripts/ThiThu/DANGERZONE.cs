using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class DangerZone : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float unlockTime = 10.0f;
    [SerializeField] private Collider2D pickupCollider; // Drag your PowerUp's collider here

    private Coroutine countdownCoroutine;
    private bool isUnlocked = false;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Start()
    {
        // If pickupCollider is not assigned manually, try to find it in children
        if (pickupCollider == null)
        {
            // Look for the first child that has a collider
            foreach (Transform child in transform)
            {
                Collider2D col = child.GetComponent<Collider2D>();
                if (col != null)
                {
                    pickupCollider = col;
                    break;
                }
            }
        }

        // Lock the powerup immediately
        if (pickupCollider != null)
        {
            pickupCollider.enabled = false;
        }
        else
        {
            Debug.LogWarning($"DangerZone '{name}' has no PowerUp collider assigned or found in children!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (isUnlocked) return;

            if (countdownCoroutine != null) StopCoroutine(countdownCoroutine);
            countdownCoroutine = StartCoroutine(CountdownRoutine());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (countdownCoroutine != null)
            {
                StopCoroutine(countdownCoroutine);
                countdownCoroutine = null;
            }

            if (GameManagerGam105.Instance != null)
            {
                GameManagerGam105.Instance.HideDangerWarning();
            }
        }
    }

    private IEnumerator CountdownRoutine()
    {
        float timer = unlockTime;

        while (timer > 0)
        {
            if (GameManagerGam105.Instance != null)
            {
                GameManagerGam105.Instance.ShowDangerTimer(timer);
            }
            
            timer -= Time.deltaTime;
            yield return null;
        }

        // Unlock sequence
        if (GameManagerGam105.Instance != null)
        {
            GameManagerGam105.Instance.ShowDangerTimer(0f);
            yield return new WaitForSeconds(0.2f);
            GameManagerGam105.Instance.HideDangerWarning();
        }

        if (pickupCollider != null)
        {
            pickupCollider.enabled = true;
            Debug.Log("Danger Zone Power-up unlocked!");
        }
        
        isUnlocked = true;
    }
}