using UnityEngine;

public class GhostBulletGam105 : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20f;
    private Vector3 moveDirection;

    public void SetHuong(Vector3 direction)
    {
        moveDirection = direction.normalized;
    }

    private void Update()
    {
        // Move the bullet in the assigned direction
        transform.position += moveDirection * (moveSpeed * Time.deltaTime);
    }
}
