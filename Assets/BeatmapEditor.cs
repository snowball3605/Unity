using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class BeatmapEditor : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text timeText;
    public TMP_Text statusText;
    public TMP_Text noteCountText;
    public TMP_Text Noteing;
    public TMP_Text Noteing1;

    [Header("音樂")]
    public AudioSource audioSource;

    private List<NoteData> recordedNotes = new List<NoteData>();
    private KeyCode[] keys = { KeyCode.D, KeyCode.F, KeyCode.J, KeyCode.K};
    
    // 用來記錄每一軌「目前正在被按住」的開始時間，-1 表示沒被按住
    private float[] holdStartTimes = new float[] { -1f, -1f, -1f, -1f }; 
    
    private bool isRecording = false;
    private string currentSongFileName = "";

    void Start()
    {
        
        keys = new KeyCode[4];
        for (int i = 0; i < 4; i++)
        {
            keys[i] = KeyBindingManager.GetKey(i);
        }
        Noteing.text = keys[0].ToString() + " "  + keys[1].ToString() + " " + keys[2].ToString() + " " + keys[3].ToString() + " → 放音符（對應欄位 1 2 3 4）";
        if (SelectedSong.song != null)
        {
            currentSongFileName = SelectedSong.song.fileName;
            StartCoroutine(LoadAudio());
        }
        audioSource.volume = 0.1f;
    }

    IEnumerator LoadAudio()
    {
        string path = "file://" + SelectedSong.song.audioPath;
        using (UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(path, AudioType.MPEG))
        {
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
            {
                audioSource.clip = DownloadHandlerAudioClip.GetContent(req);
                statusText.text = "音樂載入完成，按 Space 開始錄製";
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!isRecording) StartRecording();
            else PauseRecording();
        }

        if (Input.GetKeyDown(KeyBindingManager.GetKey(4)) && !isRecording) SaveBeatmap();
        if (Input.GetKeyDown(KeyBindingManager.GetKey(5))) ResetRecording();

        Noteing1.text = KeyBindingManager.GetKey(4) + " -> 保存 \n" + KeyBindingManager.GetKey(5) + " -> 重來";
        if (!isRecording) return;

        timeText.text = $"{audioSource.time:F2}s";

        // 核心錄製邏輯
        for (int i = 0; i < keys.Length; i++)
        {
            // 1. 按下按鍵：記錄開始點
            if (Input.GetKeyDown(keys[i]))
            {
                holdStartTimes[i] = audioSource.time;
            }

            // 2. 放開按鍵：計算長度並存檔
            if (Input.GetKeyUp(keys[i]) && holdStartTimes[i] != -1f)
            {
                float startTime = holdStartTimes[i];
                float endTime = audioSource.time;
                float duration = endTime - startTime;

                NoteData note = new NoteData { column = i, time = startTime };

                // 如果按住超過 0.2 秒，就視為長按 (Long Note)
                if (duration > 0.2f)
                {
                    note.endTime = endTime; // 確保你的 NoteData 類別有這個欄位
                }
                else
                {
                    note.endTime = startTime; // 普通音符，結尾等於開始
                }

                recordedNotes.Add(note);
                holdStartTimes[i] = -1f; // 重置該軌道狀態
                UpdateNoteCount();
            }
        }
    }

    void UpdateNoteCount() => noteCountText.text = $"音符數量：{recordedNotes.Count}";

    void StartRecording()
    {
        isRecording = true;
        audioSource.Play();
        statusText.text = "錄製中... Space 暫停";
    }

    void PauseRecording()
    {
        isRecording = false;
        audioSource.Pause();
        statusText.text = "暫停中，按 Space 繼續";
    }

    void ResetRecording()
    {
        isRecording = false;
        audioSource.Stop();
        audioSource.time = 0;
        recordedNotes.Clear();
        for (int i = 0; i < 4; i++) holdStartTimes[i] = -1f;
        UpdateNoteCount();
        statusText.text = "已重置，按 Space 重新開始";
    }

    void SaveBeatmap()
    {
        recordedNotes.Sort((a, b) => a.time.CompareTo(b.time));

        Beatmap beatmap = new Beatmap
        {
            songFileName = currentSongFileName,
            notes = recordedNotes
        };

        string json = JsonUtility.ToJson(beatmap, true);
        string fileName = Path.GetFileNameWithoutExtension(currentSongFileName) + "_beatmap.json";
        string savePath = Path.Combine(Application.streamingAssetsPath, "Songs", fileName);

        File.WriteAllText(savePath, json);
        statusText.text = $"已儲存！{recordedNotes.Count} 個音符 → {fileName}";
    }

    public void BackToMenu()
    {
        if (isRecording) PauseRecording();
        UnityEngine.SceneManagement.SceneManager.LoadScene("Inside");
    }
}
