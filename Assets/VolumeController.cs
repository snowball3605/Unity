using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    [Header("UI")] 
    public Slider volumeSlider;
    public TextMeshProUGUI volumeText;
    void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        
        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        volumeSlider.value = savedVolume;
        
        AudioListener.volume = savedVolume;
        UpdateText(savedVolume);
        
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
        UpdateText(value);
    }

    void UpdateText(float value)
    {
        if (volumeText != null)
        {
            volumeText.text = "Volume: " + Mathf.RoundToInt(value * 100) + "%";
        }
    }
}
