using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeyBindingManager : MonoBehaviour
{
    [Header("按鍵顯示按鈕")]
    public Button[] keyButtons;        // 4 個按鈕
    public TMP_Text[] keyButtonTexts;  // 4 個按鈕的文字

    private KeyCode[] defaultKeys = { KeyCode.D, KeyCode.F, KeyCode.J, KeyCode.K, KeyCode.S, KeyCode.R};
    private KeyCode[] currentKeys = new KeyCode[6];
    private int listeningIndex = -1;  // 正在等待哪個按鍵輸入，-1 = 沒有

    void Start()
    {
        LoadKeys();
        UpdateButtonTexts();

        // 每個按鈕點擊後開始監聽
        for (int i = 0; i < keyButtons.Length; i++)
        {
            int index = i;
            keyButtons[i].onClick.AddListener(() => StartListening(index));
        }
    }

    void LoadKeys()
    {
        for (int i = 0; i < 6; i++)
        {
            string saved = PlayerPrefs.GetString("KeyBinding_" + i, defaultKeys[i].ToString());
            currentKeys[i] = (KeyCode)System.Enum.Parse(typeof(KeyCode), saved);
        }
    }

    void SaveKeys()
    {
        for (int i = 0; i < 6; i++)
            PlayerPrefs.SetString("KeyBinding_" + i, currentKeys[i].ToString());
        PlayerPrefs.Save();
    }

    void StartListening(int index)
    {
        listeningIndex = index;
        keyButtonTexts[index].text = "...";  // 提示玩家按鍵
    }

    void OnGUI()
    {
        if (listeningIndex == -1) return;

        Event e = Event.current;
        if (e.type == EventType.KeyDown && e.keyCode != KeyCode.None)
        {
            // 檢查有沒有跟其他按鍵重複
            for (int i = 0; i < 6; i++)
            {
                if (i != listeningIndex && currentKeys[i] == e.keyCode)
                {
                    // 重複了，交換兩個按鍵
                    currentKeys[i] = currentKeys[listeningIndex];
                    break;
                }
            }

            currentKeys[listeningIndex] = e.keyCode;
            listeningIndex = -1;
            SaveKeys();
            UpdateButtonTexts();
        }
    }

    void UpdateButtonTexts()
    {
        for (int i = 0; i < 6; i++)
            keyButtonTexts[i].text = currentKeys[i].ToString();
    }

    // 給 GameManager 讀取按鍵用
    public static KeyCode GetKey(int index)
    {
        KeyCode[] defaults = { KeyCode.D, KeyCode.F, KeyCode.J, KeyCode.K, KeyCode.S, KeyCode.R};
        string saved = PlayerPrefs.GetString("KeyBinding_" + index, defaults[index].ToString());
        return (KeyCode)System.Enum.Parse(typeof(KeyCode), saved);
    }
}

