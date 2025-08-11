using UnityEngine;
public class Spawn : MonoBehaviour
{
    public GameObject square;

    //public float time = 2f; //Gia tri thoi gian co dinh (2s)
    public float time;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        // time = Random.Range(1,5); //Vi kieu du lieu la int nen ket qua tra ve chi den max-1(4), tuc 1,2,3,4
        time = Random.Range(1f,3f);
    }

    // Update is called once per frame
    void Update()
    {
        //BAI TAP 1: Sinh ra khi an phim H
        // if (Input.GetKeyDown(KeyCode.H))
        // {
        //     Instantiate(square, transform.position, Quaternion.identity);
        // }
        
        //BAI TAP 2: SINH RA THEO THOI GIAN
        // if (time > 0)
        // {
        //     time -= Time.deltaTime; //VD: 60FPS thi Time.deltaTime = 1giay/60
        // }
        // else
        // {
        //     Instantiate(square, transform.position, Quaternion.identity);
        //     time = 2f;
        //}
        //BAI TAP 3: SINH RA THEO THOI GIAN RANDOM
        if (time > 0)
        {
            time -= Time.deltaTime; //VD: 60FPS thi Time.deltaTime = 1giay/60
        }
        else
        {
            Instantiate(square, transform.position, Quaternion.identity);
            time = Random.Range(1f,3f);
        }
    }
}
