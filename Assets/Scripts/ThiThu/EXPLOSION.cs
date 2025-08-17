using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    [Tooltip("lifetime - in seconds.")]
    [SerializeField] private float lifetime = 0.2f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
