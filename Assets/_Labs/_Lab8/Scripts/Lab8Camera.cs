using UnityEngine;

public class Lab8Camera : MonoBehaviour
{
    public Transform target; // Tham chieu den Transform cua nhan vat (RedSquare)
    public float smoothSpeed = 0.125f; // Do mem mai khi di chuyen cua Lab8Camera
    void LateUpdate()
    {
        //Tinh toan vi tri moi cua Lab8Camera
        Vector3 desiredPosition = target.position + new Vector3(0, 0, -10f); //Giu nhan vat trong view
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        //Cap nhat vi tri cua Lab8Camera
        transform.position = smoothedPosition;
    } 
}
