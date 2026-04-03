using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SongCard : MonoBehaviour
{
    [Header("UI")]
    public Image coverImage;
    public TMP_Text titleText;
    public TMP_Text artistText;
    public TMP_Text difficultyText;
    public TMP_Text highScoreText;
    public Image difficultyFill;
    public Image cardBackground;
    public TMP_Text HighComboText;
    public TMP_Text HighRank;

    public string test;

    private SongData data;

    public void Setup(SongData song)
    {
        data = song;
        titleText.text = song.title;
        artistText.text = song.artist;
        difficultyText.text = $"Lv {song.difficulty:F1}";

        string HighRanks = song.GetHighRank();
        Debug.Log(HighRanks + "?");
        test = HighRanks;
        switch (HighRanks)
        {
            case "SSS": case "SS": case "S":
                HighRank.color = new Color(255, 187, 0);
                HighRank.text = HighRanks;
                break;
            case "AAA": case "AA": case "A":
                HighRank.color = new Color(255, 60, 0);
                HighRank.text = HighRanks;
                break;
            case "BBB": case "BB": case "B":
                HighRank.color = new Color(0, 170, 255);
                HighRank.text = HighRanks;
                break;
            case "C": case "D":
                HighRank.color = new Color(0, 255, 13);
                HighRank.text = HighRanks;
                break;
            case "E": case "F":
                HighRank.text = HighRanks;
                break;
            default:
                HighRank.text = " ??? ";
                break;
        }
        int combo = song.Combo();
        HighComboText.text = combo > 0 ? "high combo: " + combo.ToString("N0"): "high combo: ---";
        int hs = song.GetHighScore();
        highScoreText.text = hs > 0 ? hs.ToString("N0") : "---";

        if (song.coverArt != null)
            coverImage.sprite = song.coverArt;

        difficultyFill.fillAmount = song.difficulty / 15f;
        difficultyFill.color = DifficultyColor(song.difficulty);
    }

    public void OnClick()
    {
        SongSelectManager.instance.SelectSong(data, this);
    }

    public void SetSelected(bool selected)
    {
        if (selected)
        {
            transform.DOScaleX(1.05f, 0.2f).SetEase(Ease.OutBack);
            cardBackground.DOColor(new Color(1f, 1f, 1f, 0.15f), 0.2f);
        }
        else
        {
            transform.DOScaleX(1f, 0.15f);
            cardBackground.DOColor(new Color(0f, 0f, 0f, 0.4f), 0.2f);
        }
    }

    Color DifficultyColor(float diff)
    {
        if (diff < 4f)  return new Color(0.4f, 0.8f, 0.4f);
        if (diff < 7f)  return new Color(0.9f, 0.8f, 0.2f); 
        if (diff < 10f) return new Color(0.9f, 0.5f, 0.2f);  
        if (diff < 14.9f) return new Color(0.9f, 0.3f, 0.2f);
        return new Color(255, 0,170);                    
    }
}
