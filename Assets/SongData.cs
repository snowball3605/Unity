using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SongData
{
    public string title;
    public string artist;
    public float difficulty;
    public string fileName;
    public string videoFileName;
    public string audioPath;

    [System.NonSerialized]
    public UnityEngine.Sprite coverArt;

    // 最高分數用 PlayerPrefs 儲存
    public int GetHighScore()
    {
        return PlayerPrefs.GetInt("HighScore_" + fileName, 0);
    }

    public void SaveHighScore(int score)
    {
        if (score > GetHighScore())
            PlayerPrefs.SetInt("HighScore_" + fileName, score);
    }

    public int Combo()
    {
        return PlayerPrefs.GetInt("Combo_" + fileName, 0);
    }

    public void SaveHighCombo(int combo)
    {
        if  (combo > Combo())
            PlayerPrefs.SetInt("Combo_" + fileName, combo);
    }

    public string GetHighRank()
    {
        return PlayerPrefs.GetString("HighRank_" + fileName, "---");
    }

    public void SaveHighRank(string rank, int score)
    {
        if (GetHighRankInt(rank) > GetHighRankInt(GetHighRank()))
            PlayerPrefs.SetString("HighRank_" + fileName, rank);
    }

    public int GetHighRankInt(string  rankID)
    {
        switch (rankID)
        {
            case "Z":
                return 0;
            case "F":
                return 1;
            case "E":
                return 2;
            case "D":
                return 3;
            case "C":
                return 4;
            case "B":
                return 5;
            case "BB":
                return 6;
            case "BBB":
                return 7;
            case "A":
                return 8;
            case "AA":
                return 9;
            case "AAA":
                return 10;
            case "S":
                return 11;
            case "SS":
                return 12;
            case "SSS":
                return 13;
            default:
                return -1;
        }
    }
}

[System.Serializable]
public class SongDatabase
{
    public List<SongData> songs;
}