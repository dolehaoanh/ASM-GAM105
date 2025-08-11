using UnityEngine;

public class CircleControllerLab4 : MonoBehaviour
{
    private int direction;
    private float moveSpeed;
    private float range = 1f; // How far up/down from the start position
    private float startY;

    void Start()
    {
        startY = transform.position.y;
        // Randomize initial direction (up or down)
        direction = Random.value > 0.5f ? 1 : -1;
        // Randomize speed between 1.5 and 3.5
        moveSpeed = Random.Range(1.5f, 3.5f);
    }

    void Update()
    {
        Vector3 movement = new Vector3(0f, direction, 0f);
        transform.Translate(movement * moveSpeed * Time.deltaTime);

        // Move relative to the starting position
        if (transform.position.y >= startY + range)
        {
            direction = -1;
            // Snap back inside the range
            transform.position = new Vector3(transform.position.x, startY + range, transform.position.z);
        }
        else if (transform.position.y <= startY - range)
        {
            direction = 1;
            // Snap back inside the range
            transform.position = new Vector3(transform.position.x, startY - range, transform.position.z);
        }
    }
}
