using UnityEngine;

public class Lab1Controller : MonoBehaviour
{
    void Start()
    {
        Debug.Log(message: "Start");   
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            Debug.Log(message: "Button A pressed");
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            Debug.Log(message: " Button D pressed");
        }
        if (Input.GetKey(KeyCode.D))
        {
            Debug.Log(message: "GeyKey D");
        }
    }
}
