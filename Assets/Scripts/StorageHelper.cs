using UnityEngine;
using System.IO;

public static class StorageHelper
{
    // file save tren MacOS tại: /Users/username/Library/Application Support/DefaultCompany/ASM-GAM105/gamedata.json
    private static readonly string fileName = "gamedata.json";

    // Hàm SaveData dùng để lưu chuỗi JSON vào file
    public static void SaveData(string jsonString)
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);
        try
        {
            File.WriteAllText(path, jsonString);
            Debug.Log($"Lưu dữ liệu thành công vào: {path}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Lỗi khi lưu file: {e.Message}");
        }
    }

    // Hàm LoadData dùng để đọc file và trả về chuỗi JSON
    public static string LoadData()
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);
        if (File.Exists(path))
        {
            try
            {
                string jsonString = File.ReadAllText(path);
                Debug.Log($"Tải dữ liệu thành công từ: {path}");
                return jsonString;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Lỗi khi đọc file: {e.Message}");
                return null;
            }
        }
        else
        {
            Debug.LogWarning($"Không tìm thấy file save tại: {path}");
            return null;
        }
    }
}