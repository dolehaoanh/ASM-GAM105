using UnityEngine;

public class BulletGAM105 : MonoBehaviour
{
    [Tooltip("Toc do di chuyen cua dan.")]
    [SerializeField] private float speed = 25f;
    [Tooltip("Thoi gian ton tai (giay).")]
    [SerializeField] private float lifetime = 3f;

    private Vector3 moveDirection;

    private void Start()
    {
        // Tu huy sau mot khoang thoi gian de toi uu
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Di chuyen dan theo huong da duoc gan
        transform.Translate(moveDirection * speed * Time.deltaTime);
    }

    // Ham nay duoc goi tu PlayerGun de gan huong
    public void SetHuong(Vector3 direction)
    {
        moveDirection = direction.normalized;
    }
}
