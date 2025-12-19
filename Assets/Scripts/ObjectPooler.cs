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

        GameObject objectToSpawn = null;

        // Loop cho den khi tim thay mot object hop le hoac queue rong
        while (poolQueue.Count > 0)
        {
            objectToSpawn = poolQueue.Dequeue();
            // Kiem tra neu object khong phai null (chua bi destroy ngoai y muon)
            if (objectToSpawn != null)
            {
                break;
            }
        }

        // Nếu queue rỗng hoặc tất cả object trong queue đã bị destroy -> tạo mới
        if (objectToSpawn == null)
        {
            Pool p = pools.Find(pool => pool.tag == tag);
            if (p != null)
            {
                // Debug.LogWarning($"Pool '{tag}' dang rong. Thuc hien mo rong kich thuoc pool.");
                GameObject newObj = Instantiate(p.prefab);
                newObj.transform.position = position;
                newObj.transform.rotation = rotation;
                newObj.SetActive(true);
                return newObj;
            }
            return null;
        }

        // Đảm bảo object chưa active (phòng trường hợp lỗi logic ở đâu đó)
        if (objectToSpawn.activeInHierarchy)
        {
             // Nếu object đang active mà lại nằm trong queue, có thể do lỗi logic. 
             // cứ dùng nó, nhưng reset lại.
             objectToSpawn.SetActive(false);
        }

        objectToSpawn.SetActive(true);
        objectToSpawn.transform.position = position;
        objectToSpawn.transform.rotation = rotation;

        return objectToSpawn;
    }

    public void ReturnToPool(string tag, GameObject objectToReturn)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning("Pool với tag " + tag + " không tồn tại.");
            Destroy(objectToReturn);
            return;
        }

        objectToReturn.SetActive(false);
        poolDictionary[tag].Enqueue(objectToReturn);
    }
}