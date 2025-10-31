using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Ladder : MonoBehaviour
{
    [Tooltip("Tốc độ leo thang")]
    public float climbSpeed = 4f;

    private void Awake()
    {
        // Đảm bảo collider luôn là trigger
        GetComponent<Collider2D>().isTrigger = true;
    }
}