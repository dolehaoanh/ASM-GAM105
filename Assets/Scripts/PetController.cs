using UnityEngine;

public class PetController : MonoBehaviour
{
    [Header("Follow Settings")]
    [SerializeField] private Transform targetToFollow;
    [SerializeField] private float followSpeed = 5f;
    [SerializeField] private float followDistance = 1.5f;

    private SpriteRenderer spriteRenderer; // SpriteRenderer để thay đổi hướng

    private void Awake()
    {
        // Lấy SpriteRenderer để có thể flip X khi cần
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (targetToFollow == null)
        {
            // Neu target de de theo (Player) khong ton tai, huy pet
            Destroy(gameObject);
            return;
        }

        // Tinh toan khoang cach voi target
        float distance = Vector3.Distance(transform.position, targetToFollow.position);

        // Khi xa hon followDistance thi di chuyen ve phia target
        if (distance > followDistance)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetToFollow.position, followSpeed * Time.deltaTime);
        }

        // FLIP X CHO PET
        Vector3 directionToTarget = targetToFollow.position - transform.position;
        if (directionToTarget.x < 0)
        {
            spriteRenderer.flipX = true;
            // Debug.Log($"FlipX: true");
        }
        if (directionToTarget.x > 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    // public method nay cho phep spawner chi dinh doi tuong cho pet di theo
    public void SetTarget(Transform newTarget)
    {
        targetToFollow = newTarget;
    }
}
