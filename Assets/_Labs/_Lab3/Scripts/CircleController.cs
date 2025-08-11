using UnityEngine;

public class CircleController : MonoBehaviour
{
    private int direction = 1; // 1 for up, -1 for down
    private float moveSpeed = 2f;
    void Update()
    {
        //Calculate movement along Y axis
       Vector3 movement = new Vector3(0f, direction, 0f);
       transform.Translate(movement * moveSpeed * Time.deltaTime);

        //Check if the circle has reached the top or bottom of its movement range
        if (transform.position.y >= 1f || transform.position.y <= -1f)
        {
            //Reverse direction
            direction *= -1;
        }
    }
}
