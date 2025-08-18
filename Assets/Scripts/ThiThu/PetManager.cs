using UnityEngine;

public class PetManager : MonoBehaviour
{
    [Header("Pet Settings")]
    [Tooltip("Pet Prefab")]
    [SerializeField] private GameObject petPrefab;
    [Tooltip("Player's Transform")]
    [SerializeField] private Transform playerTransform;

    private GameObject activePetInstance;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SummonPet();
        }
    }

    void SummonPet()
    {
        // --- Kiem tra xem pet da ton tai chua ---
        // Neu pet da ton tai thi thoat khoi ham
        if (activePetInstance != null)
        {
            return;
        }
        
        // Neu pet chua ton tai thi tao moi
        if (petPrefab != null && playerTransform != null)
        {
            // Spawn pet o the player's position
            activePetInstance = Instantiate(petPrefab, playerTransform.position, Quaternion.identity);

            // Get PetController script tu pet vua tao
            PetController petController = activePetInstance.GetComponent<PetController>();
            if (petController != null)
            {
                // Tell pet to follow bang cach truyen target's transform sang ham SetTarget trong petController
                petController.SetTarget(playerTransform);
            }
        }
    }
}