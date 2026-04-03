using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SettingsManager : MonoBehaviour
{
    [Header("UI 元件")]
    public TMP_Dropdown screenModeDropdown;
    public TMP_Dropdown resolutionDropdown;
    public Toggle vsyncToggle;

    [Header("視窗模式預設大小")]
    public int windowedWidth = 1920;
    public int windowedHeight = 1080;

    private Resolution[] availableResolutions;
    private bool isLoading = false; // 防止讀取時觸發事件

    void Start()
    {
        screenModeDropdown.ClearOptions();
        screenModeDropdown.AddOptions(new List<string>
        {
            "Fullscreen Window",
            "Exclusive Fullscreen",
            "Windowed"
        });

        LoadResolutions();
        LoadSavedSettings();

        // 每個選項改變時自動套用
        screenModeDropdown.onValueChanged.AddListener(_ => ApplyScreenMode());
        resolutionDropdown.onValueChanged.AddListener(_ => ApplyResolution());
        vsyncToggle.onValueChanged.AddListener(_ => ApplyVSync());
    }

    void LoadResolutions()
    {
        availableResolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        var options = new List<string>();
        int currentIndex = 0;

        for (int i = 0; i < availableResolutions.Length; i++)
        {
            options.Add($"{availableResolutions[i].width} × {availableResolutions[i].height}");
            if (availableResolutions[i].width == Screen.currentResolution.width &&
                availableResolutions[i].height == Screen.currentResolution.height)
                currentIndex = i;
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentIndex;
        resolutionDropdown.RefreshShownValue();
    }

    void LoadSavedSettings()
    {
        isLoading = true; // 讀取時不觸發事件

        screenModeDropdown.value = PlayerPrefs.GetInt("ScreenMode", 0);
        resolutionDropdown.value = PlayerPrefs.GetInt("Resolution", resolutionDropdown.value);
        vsyncToggle.isOn = PlayerPrefs.GetInt("VSync", 1) == 1;

        isLoading = false;

        // 讀取完才套用
        ApplyScreenMode();
        ApplyResolution();
        ApplyVSync();
    }

    void ApplyScreenMode()
    {
        if (isLoading) return;

        FullScreenMode mode = screenModeDropdown.value switch
        {
            0 => FullScreenMode.FullScreenWindow,
            1 => FullScreenMode.ExclusiveFullScreen,
            2 => FullScreenMode.Windowed,
            _ => FullScreenMode.FullScreenWindow
        };

        if (mode == FullScreenMode.Windowed)
            Screen.SetResolution(windowedWidth, windowedHeight, mode);
        else
        {
            Resolution selected = availableResolutions[resolutionDropdown.value];
            Screen.SetResolution(selected.width, selected.height, mode);
        }

        PlayerPrefs.SetInt("ScreenMode", screenModeDropdown.value);
        PlayerPrefs.Save();
    }

    void ApplyResolution()
    {
        if (isLoading) return;

        Resolution selected = availableResolutions[resolutionDropdown.value];
        FullScreenMode mode = screenModeDropdown.value switch
        {
            0 => FullScreenMode.FullScreenWindow,
            1 => FullScreenMode.ExclusiveFullScreen,
            2 => FullScreenMode.Windowed,
            _ => FullScreenMode.FullScreenWindow
        };

        Screen.SetResolution(selected.width, selected.height, mode);

        PlayerPrefs.SetInt("Resolution", resolutionDropdown.value);
        PlayerPrefs.Save();
    }

    void ApplyVSync()
    {
        if (isLoading) return;

        QualitySettings.vSyncCount = vsyncToggle.isOn ? 1 : 0;

        PlayerPrefs.SetInt("VSync", vsyncToggle.isOn ? 1 : 0);
        PlayerPrefs.Save();
    }
}