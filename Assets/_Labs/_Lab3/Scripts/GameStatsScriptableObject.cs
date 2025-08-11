using UnityEngine;

[CreateAssetMenu(fileName = "GameStatsScriptableObject", menuName = "Scriptable Objects/GameStatsScriptableObject")]
public class GameStatsScriptableObject : ScriptableObject
{
    public int totalDeaths; // Tổng số lần chết của người chơi
    public int displayTime; // Thời gian hoàn thành

    // Mảng lưu thời gian hoàn thành từng màn,
    // Có 6 màn nên: index 0 = Lab3, 1 = Lab4.1, 2 = Lab4.2, 3 = Lab5.1, 4 = Lab5.2, 5 = Lab5.3
    public float[] completionTimes = new float[6]; // Đơn vị: giây

    // Hàm lưu thời gian hoàn thành cho từng màn
    public void SetCompletionTime(int levelIndex, float time)
    {
        if (levelIndex >= 0 && levelIndex < completionTimes.Length)
            completionTimes[levelIndex] = time;
    }

    // Hàm lấy thời gian hoàn thành của từng màn
    public float GetCompletionTime(int levelIndex)
    {
        if (levelIndex >= 0 && levelIndex < completionTimes.Length)
            return completionTimes[levelIndex];
        return 0f;
    }
}
