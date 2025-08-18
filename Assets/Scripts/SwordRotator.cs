using UnityEngine;

public class SwordRotator : MonoBehaviour
{
    [Header("Visuals")]
    [Tooltip("Toc do quay quanh Player")]
    public float rotateSpeed = 555f;

    void Update()
    {
        // Giu lai logic quay kiem
        transform.rotation *= Quaternion.AngleAxis(rotateSpeed * Time.deltaTime, Vector3.back);
    }
}
