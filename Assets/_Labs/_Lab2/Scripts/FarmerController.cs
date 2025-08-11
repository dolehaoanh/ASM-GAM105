using UnityEngine;

public class FarmerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;
    private float speed = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal"); // -1 (left), 0 (none), 1 (right)
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        // Flip Farmer based on movement direction
        if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);

        // Clamp Farmer's position between boundaries
        float minX = -7.5f; // LeftBoundary's X position
        float maxX = 7.5f;  // RightBoundary's X position

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;

        //Switch Farmer's animations
        if (moveInput != 0)
        {
            animator.SetBool("Walk", true);
        }

    }
}
