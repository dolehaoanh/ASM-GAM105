using UnityEngine;

public class PlayerSword : MonoBehaviour
{

    public float speed; //Set trong Inspector
    void Update()
    {
        transform.rotation *= Quaternion.AngleAxis(speed * Time.deltaTime, Vector3.back);
        // QUAY CHIEU NGUOC LAI: transform.rotation *= Quaternion.AngleAxis(speed * Time.deltaTime, Vector3.forward);
    }
}
