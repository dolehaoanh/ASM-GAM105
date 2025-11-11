using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SHRINKZONE : MonoBehaviour
{
    float shrinkDuration = 3f; // Thời gian để thu nhỏ
    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true; //Dam bao Collider duoc set dang Trigger
    }


    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            collider.transform.localScale *= 0.5f;
            GetComponent<Collider2D>().enabled = false; // Tắt collider để không bị kích hoạt lại
            StartCoroutine(ShrinkPlayerTimer(collider));
        }
    }

    private IEnumerator ShrinkPlayerTimer(Collider2D collider)
    {
        yield return new WaitForSeconds(shrinkDuration);
        collider.transform.localScale *= 2f;
        GetComponent<Collider2D>().enabled = true; // Bật lại collider sau khi hoàn thành
    }
}