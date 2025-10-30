using UnityEngine;

public class StoreManager : MonoBehaviour
{
    #region Singleton
    private static StoreManager _instance;
    public static StoreManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<StoreManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("StoreManager");
                    _instance = go.AddComponent<StoreManager>();
                }
            }
            return _instance;
        }
    }
    #endregion

    public GameData gameData;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        LoadFromFile();
    }

    // Hàm SaveToFile để lưu dữ liệu game hiện tại vào file
    public void SaveToFile()
    {
        // Cập nhật đối tượng gameData từ GameManager trước khi lưu
        if (GameManagerGam105.Instance != null)
        {
            gameData.totalCoins = GameManagerGam105.Instance.TotalCoins;
            gameData.highScores = GameManagerGam105.Instance.HighScores;
        }

        string jsonString = JsonUtility.ToJson(gameData, true);
        StorageHelper.SaveData(jsonString);
    }

    // Hàm LoadFromFile để đọc dữ liệu từ file
    public string LoadFromFile()
    {
        string jsonString = StorageHelper.LoadData();
        if (!string.IsNullOrEmpty(jsonString))
        {
            gameData = JsonUtility.FromJson<GameData>(jsonString);
            return jsonString;
        }
        else
        {
            // Nếu không có file save, tạo dữ liệu mới
            Debug.Log("Tạo dữ liệu game mới.");
            gameData = new GameData();
            return null;
        }
    }
}