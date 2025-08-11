using UnityEngine;

public class Vuong : MonoBehaviour
{
    public GameObject circle;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("matdat"))
        {
            Instantiate(circle, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
