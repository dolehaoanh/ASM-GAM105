using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject prefab;
        public int size;
    }

    #region Singleton
    public static ObjectPooler Instance;
    private void Awake()
    {
        Instance = this;
    }
    #endregion

    public List<Pool> pools;
    public Dictionary<string, Queue<GameObject>> poolDictionary;

    void Start()
    {
        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        foreach (Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            for (int i = 0; i < pool.size; i++)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }

            poolDictionary.Add(pool.tag, objectPool);
        }
    }

    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning("Pool với tag " + tag + " không tồn tại.");
            return null;
        }

        Queue<GameObject> poolQueue = poolDictionary[tag];

        // Nếu queue rỗng hoặc tất cả các đối tượng đều active --> tạo mới
        if (poolQueue.Count == 0 || poolQueue.Peek().activeInHierarchy)
        {
            // Tìm kiếm cài đặt pool gốc để lấy prefab
            Pool p = pools.Find(pool => pool.tag == tag);
            if (p != null)
            {
                Debug.LogWarning($"Pool '{tag}' is empty. Expanding pool size.");
                GameObject newObj = Instantiate(p.prefab);
                // Chú ý: Đối tượng mới sẽ được sử dụng ngay lập tức và không được thêm vào queue ở chỗ này
                // Nó sẽ được trả về pool khi bị deactivate.
                newObj.transform.position = position;
                newObj.transform.rotation = rotation;
                return newObj;
            }
            return null; // Không thể xảy ra, nhưng để an toàn thì vẫn giữ lại
        }

        // Dequeue đối tượng từ pool, cần làm vì queue có thể rỗng
        GameObject objectToSpawn = poolQueue.Dequeue();

        objectToSpawn.SetActive(true);
        objectToSpawn.transform.position = position;
        objectToSpawn.transform.rotation = rotation;

        return objectToSpawn;
    }

    // METHOD MỚI: Để trả đối tượng về pool
    public void ReturnToPool(string tag, GameObject objectToReturn)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning("Pool với tag " + tag + " không tồn tại.");
            Destroy(objectToReturn); // Huỷ nếu pool không tồn tại
            return;
        }

        objectToReturn.SetActive(false);
        poolDictionary[tag].Enqueue(objectToReturn);
    }
}