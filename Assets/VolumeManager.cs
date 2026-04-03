using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{
    [Header("Master 音量")]
    public Slider masterSlider;
    public TMP_Text masterText;

    [Header("BGM 音量")]
    public Slider bgmSlider;
    public TMP_Text bgmText;

    void Start()
    {
        // 讀取儲存的音量
        float master = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float bgm = PlayerPrefs.GetFloat("BGMVolume", 0.3f);

        masterSlider.value = master;
        bgmSlider.value = bgm;

        UpdateMaster(master);
        UpdateBGM(bgm);

        // 監聽滑桿變化
        masterSlider.onValueChanged.AddListener(UpdateMaster);
        bgmSlider.onValueChanged.AddListener(UpdateBGM);
    }

    void UpdateMaster(float value)
    {
        AudioListener.volume = value;
        masterText.text = Mathf.RoundToInt(value * 100) + "%";
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    void UpdateBGM(float value)
    {
        // 儲存 BGM 音量，GameManager 讀取時使用
        PlayerPrefs.SetFloat("BGMVolume", value);
        bgmText.text = Mathf.RoundToInt(value * 100) + "%";

        // 如果選歌畫面有音樂在播，即時更新
        AudioSource[] sources = FindObjectsOfType<AudioSource>();
        foreach (AudioSource source in sources)
            source.volume = value;
    }

    void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    // 給 GameManager 讀取 BGM 音量
    public static float GetBGMVolume()
    {
        return PlayerPrefs.GetFloat("BGMVolume", 1f);
    }
}