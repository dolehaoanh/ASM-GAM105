using System.Collections.Generic;
using UnityEngine;

public class DangerZoneManager : MonoBehaviour
{
    [Header("Thiet lap")]
    [Tooltip("Kéo 6 prefab Power-Up khác nhau vào đây.")]
    [SerializeField] private List<GameObject> powerUpPrefabs;

    private void Start()
    {
        DistributePowerUps();
    }

    private void DistributePowerUps()
    {
        // 1. Tìm tất cả các Danger Zone trong Scene
        DangerZone[] zones = FindObjectsByType<DangerZone>(FindObjectsSortMode.None);

        if (zones.Length == 0) return;
        if (powerUpPrefabs == null || powerUpPrefabs.Count == 0)
        {
            Debug.LogWarning("DangerZoneManager: Khong co power-up prefabs nao duoc gan trong Inspector!");
            return;
        }

        // 2. Tạo một bản sao của danh sách và xáo trộn nó (Thuật toán Fisher-Yates)
        // --> đảm bảo thứ tự ngẫu nhiên mỗi khi chơi
        List<GameObject> availablePowerUps = new List<GameObject>(powerUpPrefabs);
        Shuffle(availablePowerUps);

        // 3. Gán power-up cho moi~ vùng danger zone
        // dừng lại khi hết vùng hoặc hết power-up
        int limit = Mathf.Min(zones.Length, availablePowerUps.Count); // Giới hạn số lượng vùng hoặc power-up có sẵn, tuc la neu co lay gia tri min cua zones.Length va availablePowerUps.Count, de tranh viec truy cap vuot qua gioi han mang zones hoac danh sach availablePowerUps.

        for (int i = 0; i < limit; i++)
        {
            DangerZone zone = zones[i];
            GameObject prefabToSpawn = availablePowerUps[i];

            if (zone != null && prefabToSpawn != null)
            {
                // Tạo power-up là con của Danger Zone
                GameObject powerUpInstance = Instantiate(prefabToSpawn, zone.transform);
                
                // Đặt lại vị trí để nó nằm chính xác ở trung tâm của zone
                powerUpInstance.transform.localPosition = Vector3.zero;

                // Tìm collider để truyền vào logic của vùng
                Collider2D col = powerUpInstance.GetComponent<Collider2D>();
                if (col == null) col = powerUpInstance.GetComponentInChildren<Collider2D>();

                // Inject power-up vao zone
                zone.SetupPowerUp(col);
            }
        }
        
        // CHU Y: Neu so luong zone lon hon so luong power-up, cac zone thua se van con trong tinh trang bi khoa cho den khi trien khai logic cho cac zone thua (sau nay) 
    }

    // Ham Shuffle su dung Thuat toan Fisher-Yates Shuffle dang chuan
    private void Shuffle<T>(List<T> list) // method duoc dinh nghia la generic method, co the su dung voi bat ky kieu du lieu nao
    {
        int n = list.Count; // Lay so luong phan tu trong danh sach
        while (n > 1) // Lap cho den khi con 1 phan tu
        {
            n--; // Giam so luong phan tu con lai
            int k = Random.Range(0, n + 1); // Chon ngau nhien mot chi so tu 0 den n
            T value = list[k]; // Luu gia tri tai chi so k
            list[k] = list[n]; // Gan gia tri tai chi so n vao chi so k
            list[n] = value; // Gan gia tri luu tru vao chi so n
        }
    }
}