using System;

[Serializable]
public class GameData
{
    public int totalCoins;
    public HighScores highScores;

    // Constructor để tạo dữ liệu mặc định khi không có file save
    public GameData()
    {
        totalCoins = 0;
        highScores = new HighScores();
    }
}