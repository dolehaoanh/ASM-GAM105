
// using Unity.VisualScripting;
// using UnityEngine;


// public class PlayerBullet : MonoBehaviour
// {
//     [SerializeField] private float moveSpeed = 25f;
//     [SerializeField] private float timeUntilDestroy = 0.5f;
//     private Vector3 _moveDirection;
//     private float damage = 5f; // Default value, can be set by PlayerController

//     public void SetDamage(float dmg)
//     {
//         damage = dmg;
//     }

//     void Start()
//     {
//         Destroy(gameObject, timeUntilDestroy);
//         // Convert the LookRotation result to the correct 2D direction
//         Vector3 forward = transform.rotation * Vector3.up;
//         _moveDirection = forward;

//         float angle = Mathf.Atan2(_moveDirection.y, _moveDirection.x) * Mathf.Rad2Deg;
//         transform.rotation = Quaternion.Euler(0, 0, angle); // -90 to align the sprite correctly
//     }

//     // Update is called once per frame
//     void Update()
//     {
//         MoveBullet();
//     }

//     void MoveBullet()
//     {
//         transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
//     }
//     public void OnTriggerEnter2D(Collider2D collision)
//     {
//         if (collision.CompareTag("Enemy"))
//         {
//             EnemyLGD enemy = collision.GetComponent<EnemyLGD>();
//             if (enemy != null)
//             {
//                 enemy.TakeDamage(damage); // Truyền giá trị damage vào đây
//             }
//             Destroy(gameObject);
//         }
//     }
// }