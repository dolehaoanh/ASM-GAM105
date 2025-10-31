using UnityEngine;
using System.Collections;

public class BulletGam105 : MonoBehaviour
{
    [Tooltip("Toc do di chuyen cua dan.")]
    [SerializeField] private float speed = 25f;
    [Tooltip("Thoi gian ton tai (giay).")]
    [SerializeField] private float lifetime = 3f;

    private Vector3 moveDirection;

    //Piecring support
    [SerializeField] private bool canPierce;
    public bool CanPierce => canPierce;

    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color piercingColor = Color.deepSkyBlue;

    private SpriteRenderer sr;
    private WeaponDamage weaponDamage;
    private Camera mainCamera; // NEW: Cache the camera reference

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        weaponDamage = GetComponent<WeaponDamage>();
        mainCamera = Camera.main; // NEW: Find the camera once
    }

    // OnEnable is called when the object becomes active (including from the pool)
    private void OnEnable()
    {
        // --- FIX: The bullet now calculates its own direction ---
        if (mainCamera != null)
        {
            Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0; // Ensure we are working in 2D
            moveDirection = (mousePosition - transform.position).normalized;
        }

        // Start the deactivation timer
        StartCoroutine(DeactivateAfterTime(lifetime));
    }

    private void Update()
    {
        // The movement logic remains the same
        transform.Translate(moveDirection * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle") && !canPierce)
        {
            ObjectPooler.Instance.ReturnToPool("PlayerBullet", gameObject);
        }
    }

    private IEnumerator DeactivateAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        ObjectPooler.Instance.ReturnToPool("PlayerBullet", gameObject);
    }

    public void SetPiercing(bool piercingEnabled)
    {
        canPierce = piercingEnabled;
        if (sr != null) sr.color = piercingEnabled ? piercingColor : normalColor;
    }
}
