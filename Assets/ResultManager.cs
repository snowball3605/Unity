using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class ResultManager : MonoBehaviour
{
    public TMP_Text songTitleText;
    public TMP_Text scoreText;
    public TMP_Text perfectText;
    public TMP_Text goodText;
    public TMP_Text badText;
    public TMP_Text missText;
    public TMP_Text rankText;
    public TMP_Text rankPlus;
    public TMP_Text status;
    
    [Header("影片")]
    public VideoPlayer videoPlayer;
    public RawImage videoDisplay;
    
    public PieChartShader pieChart;

    void Start()
    {
        // 儲存最高分數
        videoPlayer.targetTexture = videoDisplay.texture as RenderTexture;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
        if (SelectedSong.song != null)
            SelectedSong.song.SaveHighScore(GameResult.score);
            SelectedSong.song.SaveHighCombo(GameResult.combo);
            SelectedSong.song.SaveHighRank(GameResult.rank, GameResult.score);
            
        string rank = GetRank();

        // 顯示結算資料
        songTitleText.text = GameResult.songTitle;
        scoreText.text = GameResult.score.ToString();
        perfectText.text = $"PERFECT  {GameResult.perfectCount}";
        goodText.text = $"GOOD     {GameResult.goodCount}";
        badText.text = $"BAD      {GameResult.badCount}";
        missText.text = $"MISS     {GameResult.missCount}";
        rankText.text  = rank;
        rankPlus.text = PlusRank(rank);

        if (GameResult.missCount + GameResult.badCount + GameResult.goodCount == 0)
        {
            status.color = Color.yellow;
            status.text = "ALL PERFECT";
        } else if (GameResult.missCount == 0)
        {
            status.color = Color.cyan;
            status.text = "FULL COMBO";
        } else if (GameResult.score >= 800000)
        {
            status.color = Color.green;
            status.text = "CLEAR";
        }
        else
        {
            status.color = Color.gray;
            status.text = "FAILED";
        }

        pieChart.slices[0].value = GameResult.perfectCount;
        pieChart.slices[0].color = Color.yellow;
        pieChart.slices[0].label = "PERFECT";
        
        pieChart.slices[1].value = GameResult.goodCount;
        pieChart.slices[1].color = Color.green;
        pieChart.slices[1].label = "GOOD";
        
        pieChart.slices[2].value = GameResult.badCount;
        pieChart.slices[2].color = Color.red;
        pieChart.slices[2].label = "BAD";
        
        pieChart.slices[3].value = GameResult.missCount;
        pieChart.slices[3].color = Color.gray;
        pieChart.slices[3].label = "MISS";
        
        pieChart.UpdateChart(); 
        
        videoPlayer.enabled = false;
        videoPlayer.Prepare();
        LoadAndPlay(SelectedSong.song.fileName.Replace(".mp3", ""));
        
    }
    
    void LoadAndPlay(string SongTitle)
    {
        videoPlayer.Stop();
        videoPlayer.enabled = true;
        Debug.Log(SongTitle);
        if (!string.IsNullOrEmpty(SongTitle))
        {
            string videoPath = "file://" + Application.streamingAssetsPath 
                                         + "/Songs/" + SongTitle + ".mp4";
            videoPlayer.url = videoPath;
            videoPlayer.Play();
        }
        else
        {
            Debug.Log("videoFileName 是空的！");
        }
    }

    public string GetRank()
    {
        
        int total = GameResult.perfectCount + GameResult.goodCount 
                                            + GameResult.badCount + GameResult.missCount;
        if (total == 0) return "??";

        float perfectRate = (float)GameResult.perfectCount / total;

        // if (GameResult.missCount == 0 && GameResult.badCount == 0)
        //     return "S";
        // else if (perfectRate >= 0.9f)
        //     return "A";
        // else if (perfectRate >= 0.7f)
        //     return "B";
        // else
        //     return "C";
        if (GameResult.score >= 1000000 && GameResult.missCount == 0)
        {
            rankText.color = ColorManager.YELLO;
            rankText.autoSizeTextContainer = true;
            return "SSS";
        }
        else if (GameResult.score >= 950000)
        {
            rankText.color = ColorManager.YELLO;
            return "SS";
        }
        else if (GameResult.score >= 900000)
        {
            rankText.color = ColorManager.YELLO;
            return "S";
        }
        else if (GameResult.score >= 850000)
        {
            rankText.color = ColorManager.RED;
            rankText.autoSizeTextContainer = true;
            return "AAA";
        }
        else if (GameResult.score >= 840000)
        {
            rankText.color = ColorManager.RED;
            return "AA";
        }
        else if (GameResult.score >= 800000)
        {
            rankText.color = ColorManager.RED;
            return "A";
        }
        else if (GameResult.score >= 780000)
        {
            rankText.color = ColorManager.BLUE;
            rankText.autoSizeTextContainer = true;
            return "BBB";
        }
        else if (GameResult.score >= 750000)
        {
            rankText.color = ColorManager.BLUE;
            return "BB";
        }
        else if (GameResult.score >= 700000)
        {
            rankText.color = ColorManager.BLUE;
            return "B";
        }
        else if (GameResult.score >= 650000)
        {
            rankText.color = ColorManager.GREEN;
            return "C";
        }
        else if (GameResult.score >= 600000)
        {
            rankText.color = ColorManager.GREEN;
            return "D";
        }
        else if (GameResult.score >= 550000)
        {
            rankText.color = ColorManager.WHITE;
            return "E";
        }
        else if (GameResult.score >= 500000)
        {
            rankText.color = ColorManager.WHITE;
            return "F";
        }
        else
        {
            rankText.color = ColorManager.WHITE;
            return "Z";
        }

    }

    public string PlusRank(string rank)
    {
        switch (rank)
        {
            case "SSS":
                if (GameResult.score >= 1067000) 
                    return "+";
                if (GameResult.score <= 1030000)
                    return "-";
                break;
            case "SS":
                if (GameResult.score >= 970000)
                    return "+";
                if (GameResult.score <= 960000)
                    return "-";
                break;
            case "S":
                if (GameResult.score >= 921500)
                    return "+";
                if (GameResult.score <= 910000)
                    return "-";
                break;
            case "AAA":
                if (GameResult.score >= 873000)
                    return "+";
                if (GameResult.score <= 860000)
                    return "-";
                break;
            case "AA":
                if (GameResult.score >= 844500)
                    return "+";
                if (GameResult.score <= 843000)
                    return "-";
                break;
            case "A":
                if (GameResult.score >= 824800)
                    return "+";
                if (GameResult.score <= 815000)
                    return "-";
                break;
            case "BBB":
                if (GameResult.score >= 790000)
                    return "+";
                if (GameResult.score <= 785000)
                    return "-";
                break;
            case "BB":
                if (GameResult.score >= 765000)
                    return "+";
                if (GameResult.score <= 760000)
                    return "-";
                break;
            case "B":
                if (GameResult.score >= 737500)
                    return "+";
                if (GameResult.score <= 710000)
                    return "-";
                break;
        }
        return "";
    }

    public void BackToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Inside");
    }
}
