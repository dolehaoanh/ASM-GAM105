using Unity.VisualScripting;
using UnityEngine;

public class EggController : MonoBehaviour
{
    public GameObject EggBroken;
    private void OnCollisionEnter2D(Collision2D col)
    {
        // Nếu quả trứng va chạm với một quả trứng khác thì:
        // Áp dụng vận tốc ngang ngẫu nhiên để trứng trượt sang trái hoặc phải, tránh bị xếp chồng

        if (col.gameObject.name.StartsWith("Egg"))
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(Random.Range(-2f, 2f), rb.linearVelocity.y);
            }
        }

        if (col.gameObject.name.Equals("platform"))
        {
            AudioSource crackAudio = col.gameObject.GetComponent<AudioSource>();
            if (crackAudio != null)
            {
                crackAudio.Play();
            }
            EggCounter counter = FindFirstObjectByType<EggCounter>();
            if (counter != null)
            {
                counter.IncrementBroken();
            }
            Instantiate(EggBroken, transform.position, Quaternion.identity);
            Destroy(obj: this);
        }
        if (col.gameObject.name.Equals("box"))
        {
            AudioSource boxAudio = col.gameObject.GetComponent<AudioSource>();
            if (boxAudio != null)
            {
                boxAudio.Play();
            }
            EggCounter counter = FindFirstObjectByType<EggCounter>();
            if (counter != null)
            {
                counter.Increment();
            }
            Destroy(gameObject);
        }
        // Nếu quả trứng va chạm với EggDestroyZone thì xóa trứng
        if (col.gameObject.name.Equals("EggDestroyZone"))
        {
            Debug.Log("Va cham voi: " + col.gameObject.name);
            Destroy(gameObject);
        }
    }

    //Delete eggs when they fall off the platform to save performance
    // (THE METHOD BELOW IS INEFFICIENT - BACKUP CODE FOR REFERENCE ONLY)
    // void OnCollisionExit2D(Collision2D col)
    // {
    //     // Nếu quả trứng vừa rời khỏi va chạm với nền (platform) thì xóa trứng
    //     if (col.gameObject.name.Equals("platform"))
    //     {
    //         Destroy(gameObject); // Hủy đối tượng trứng này
    //     }
    // }

    // SOMEHOW THIS DOES NOT WORK - ASK THAY LAP? :
    // void OnTriggerEnter2D(Collider2D other)
    // {
    //     Debug.Log("Trigger entered: " + other.gameObject.name);
    // }
}
