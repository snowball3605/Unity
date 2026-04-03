using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NoteSpeedManager : MonoBehaviour
{
    [Header("Note 速度")]
    public Slider speedSlider;
    public TMP_Text speedText;

    private float minSpeed = 100f;
    private float maxSpeed = 4000f;

    void Start()
    {
        float saved = PlayerPrefs.GetFloat("NoteSpeed", 500f);

        speedSlider.minValue = minSpeed;
        speedSlider.maxValue = maxSpeed;
        speedSlider.value = saved;

        UpdateSpeed(saved);
        speedSlider.onValueChanged.AddListener(UpdateSpeed);
    }

    void UpdateSpeed(float value)
    {
        // 四捨五入到 10 的倍數，避免小數
        float rounded = Mathf.Round(value / 10f) * 10f;
        speedText.text = rounded.ToString();
        PlayerPrefs.SetFloat("NoteSpeed", rounded);
    }

    public static float GetNoteSpeed()
    {
        return PlayerPrefs.GetFloat("NoteSpeed", 500f);
    }
}
