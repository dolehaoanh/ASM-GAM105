using UnityEngine;

public class FanController : MonoBehaviour
{
    public float fanRotationSpeed = 100f; // Speed of the fan rotation
    void Update()
    {
        //CACH XOAY THAY LAP DAY:
        //transform.rotation *= Quaternion.AngleAxis(fanRotationSpeed * Time.deltaTime, Vector3.forward);

        //CACH XOAY THEO SLIDE LAB4:
        //Tao quaternion xoay theo truc x, y, hoac z
        //Dao dau + hoac - de doi chieu xoay
        Quaternion incrementalRotation = Quaternion.Euler(0f, 0f, -fanRotationSpeed * Time.deltaTime);

        //Tich luy quaternion moi vao hien tai
        transform.localRotation *= incrementalRotation;
    }
}
