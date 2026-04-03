using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("音符設定")]
    public GameObject notePrefab;
    public RectTransform[] columns;
    public RectTransform judgeLineRect;

    [Header("音樂")]
    public AudioSource audioSource;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text comboText;
    public TMP_Text judgeText;
    public TMP_Text nowRankText;
    public TMP_Text TimeToEnd;
    public Slider TimeSlider;

    [Header("判定時間範圍（秒）")]
    public float perfectRange = 0.045f;
    public float goodRange    = 0.090f;
    public float badRange     = 0.135f;

    [Header("掉落設定")]
    public float fallSpeed = 700f;
    public float spawnY    = 600f;
    public float judgeY    = -320f;

    [Header("Key Setting")] 
    public TMP_Text[] what;

    private Beatmap beatmap;
    private List<Note> activeNotes = new List<Note>();
    private Queue<Note> notePool   = new Queue<Note>();
    private int noteIndex = 0;

    private int score      = 0;
    private int combo      = 0;
    private int Highcombo  = 0;
    private double gameStartTime;

    private int perfectCount = 0;
    private int goodCount    = 0;
    private int badCount     = 0;
    private int missCount    = 0;
    private bool isGameOver = false;
    private bool isStarted  = false;

    private int   totalNotes    = 0;
    private float noteScoreBase = 0f;

    private Note[] holdingNotes = new Note[4];
    private KeyCode[] keys = { KeyCode.D, KeyCode.F, KeyCode.J, KeyCode.K };

    void Start()
    {
        keys = new KeyCode[4];
        for (int i = 0; i < 4; i++)
            keys[i] = KeyBindingManager.GetKey(i);

        KeyCode[] defaults = { KeyCode.D, KeyCode.F, KeyCode.J, KeyCode.K };
        for (int i = 0; i < 4; i++)
        {
            string saved = PlayerPrefs.GetString("KeyBinding_" + i, defaults[i].ToString());
            what[i].text = saved;
        }

        fallSpeed = NoteSpeedManager.GetNoteSpeed();
        StartCoroutine(LoadBeatmapAndStart());
    }

    IEnumerator LoadBeatmapAndStart()
    {
        SongData song = SelectedSong.song;
        if (song == null) { Debug.LogError("沒有選擇歌曲！"); yield break; }

        string beatmapName = Path.GetFileNameWithoutExtension(song.fileName) + "_beatmap.json";
        string beatmapPath = "file://" + Path.Combine(Application.streamingAssetsPath, "Songs", beatmapName);

        using (UnityWebRequest req = UnityWebRequest.Get(beatmapPath))
        {
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
                beatmap = JsonUtility.FromJson<Beatmap>(req.downloadHandler.text);
            else { Debug.LogError("讀取 JSON 失敗：" + req.error); yield break; }
        }

        using (UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip("file://" + song.audioPath, AudioType.MPEG))
        {
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
                audioSource.clip = DownloadHandlerAudioClip.GetContent(req);
            else { Debug.LogError("讀取音訊失敗：" + req.error); yield break; }
        }

        totalNotes    = beatmap.notes.Count;
        noteScoreBase = totalNotes > 0 ? 1000000f / totalNotes : 0f;

        yield return new WaitForSeconds(1.5f);

        gameStartTime = AudioSettings.dspTime;
        audioSource.volume = VolumeManager.GetBGMVolume();
        audioSource.Play();
        isStarted = true;
    }

    void Update()
    {
        if (!isStarted || isGameOver || Time.timeScale == 0f) return;

        SpawnNotes();
        HandleInput();
        CheckMissed();
        UpdateNotePositions();
        CheckGameOver();

        nowRankText.text = GetRank();
        TimeToEnd.text   = ((audioSource.time / audioSource.clip.length) * 100).ToString("F0") + "%";
        TimeSlider.value = audioSource.time / audioSource.clip.length;
    }

    // ─────────────────── Note 生成 ───────────────────
    void SpawnNotes()
    {
        float currentTime = (float)(AudioSettings.dspTime - gameStartTime);
        float travelTime  = Mathf.Abs(spawnY - judgeY) / fallSpeed;

        while (noteIndex < beatmap.notes.Count)
        {
            NoteData data = beatmap.notes[noteIndex];
            if (currentTime + travelTime < data.time) break;

            Note note;
            if (notePool.Count > 0)
            {
                note = notePool.Dequeue();
                note.gameObject.SetActive(true);
            }
            else
            {
                note = Instantiate(notePrefab).GetComponent<Note>();
            }

            note.transform.SetParent(columns[data.column], false);
            note.column  = data.column;
            note.hitTime = data.time;
            note.endTime = (data.endTime > data.time) ? data.endTime : data.time;
            note.isHit     = false;
            note.isMissed  = false;
            note.isHolding = false;
            note.rt.anchoredPosition = new Vector2(0, spawnY);

            // ✅ 修正：只呼叫一次 SetupVisual
            note.SetupVisual(fallSpeed);

            activeNotes.Add(note);
            noteIndex++;
        }
    }

    // ─────────────────── 位置更新 ───────────────────
    void UpdateNotePositions()
    {
        float currentTime = (float)(AudioSettings.dspTime - gameStartTime);

        foreach (var note in activeNotes)
        {
            if (note == null) continue;

            if (note.isHolding)
            {
                note.rt.anchoredPosition = new Vector2(0, judgeY);
                float remainingTime = note.endTime - currentTime;
                note.rt.sizeDelta   = new Vector2(note.rt.sizeDelta.x, Mathf.Max(0, remainingTime * fallSpeed));
            }
            else
            {
                float timeUntilHit = note.hitTime - currentTime;
                note.rt.anchoredPosition = new Vector2(0, judgeY + timeUntilHit * fallSpeed);
            }
        }
    }

    // ─────────────────── 輸入處理 ───────────────────
    void HandleInput()
    {
        for (int i = 0; i < 4; i++)
        {
            KeyCode key = keys[i];

            if (Input.GetKeyDown(key))
                TryHit(i);

            if (Input.GetKeyUp(key) && holdingNotes[i] != null)
                CheckHoldEnd(i);
        }
    }

    // ─────────────────── 點擊判定（核心修正） ───────────────────
    void TryHit(int column)
    {
        float currentTime = (float)(AudioSettings.dspTime - gameStartTime);

        // ✅ 修正：找 hitTime 最小（最近）的 note，避免抓到後面的 note
        Note target = activeNotes
            .Where(n => n.column == column && !n.isHit && !n.isMissed && !n.isHolding)
            .OrderBy(n => n.hitTime)
            .FirstOrDefault();

        if (target == null) return;

        float timeDiff = currentTime - target.hitTime; // 正 = 按晚了，負 = 按早了
        float absDiff  = Mathf.Abs(timeDiff);

        // 在判定窗口外，完全忽略（不影響 combo）
        if (absDiff > badRange) return;

        // ✅ 修正：判定等級由此決定，不在 RegisterHit 裡重複計數
        string judge;
        float  multiplier;

        if (absDiff <= perfectRange)
        {
            judge = "PERFECT"; multiplier = 1.0f; perfectCount++;
        }
        else if (absDiff <= goodRange)
        {
            judge = "GOOD"; multiplier = 0.5f; goodCount++;
        }
        else
        {
            judge = "BAD"; multiplier = 0.25f; badCount++;
        }

        if (target.isLongNote)
        {
            // 長按：頭部判定
            target.isHit     = true;
            target.isHolding = true;
            holdingNotes[column] = target;

            combo++;
            if (combo > Highcombo) Highcombo = combo;
            score += Mathf.RoundToInt(noteScoreBase * multiplier * 0.5f);
            score  = Mathf.Clamp(score, 0, 1000000);
            UpdateUI(judge);
        }
        else
        {
            // 普通 note
            target.isHit = true;
            combo++;
            if (combo > Highcombo) Highcombo = combo;
            score += Mathf.RoundToInt(noteScoreBase * multiplier);
            score  = Mathf.Clamp(score, 0, 1000000);
            UpdateUI(judge);
            RecycleNote(target);
        }
    }

    // ─────────────────── 長按結尾判定 ───────────────────
    void CheckHoldEnd(int column)
    {
        Note note = holdingNotes[column];
        if (note == null) return;

        float currentTime = (float)(AudioSettings.dspTime - gameStartTime);
        float endDiff     = Mathf.Abs(currentTime - note.endTime);

        if (endDiff <= goodRange)
        {
            // 成功放開
            combo++;
            if (combo > Highcombo) Highcombo = combo;
            score += Mathf.RoundToInt(noteScoreBase * 0.5f);
            score  = Mathf.Clamp(score, 0, 1000000);
            perfectCount++;
            UpdateUI("PERFECT");
        }
        else
        {
            // 放早或放晚
            combo = 0;
            missCount++;
            UpdateUI("MISS");
        }

        note.isHolding = false;
        holdingNotes[column] = null;
        RecycleNote(note);
    }

    // ─────────────────── Miss 檢查 ───────────────────
    void CheckMissed()
    {
        float currentTime = (float)(AudioSettings.dspTime - gameStartTime);
        List<Note> missedList = new List<Note>();

        foreach (var note in activeNotes)
        {
            if (note.isHit || note.isMissed || note.isHolding) continue;

            // ✅ 音符已超過判定窗口（按晚了超過 badRange）才算 miss
            if (currentTime - note.hitTime > badRange)
            {
                note.isMissed = true;
                combo = 0;
                missCount++;
                UpdateUI("MISS");
                missedList.Add(note);
            }
        }

        foreach (var note in missedList) RecycleNote(note);
    }

    void RecycleNote(Note note)
    {
        note.gameObject.SetActive(false);
        activeNotes.Remove(note);
        notePool.Enqueue(note);
    }

    // ─────────────────── UI 更新 ───────────────────
    void UpdateUI(string judge)
    {
        scoreText.text = score.ToString("N0");

        if (missCount + badCount + goodCount == 0)
            comboText.color = Color.yellow;
        else if (missCount == 0)
            comboText.color = Color.blue;
        else
            comboText.color = Color.white;

        comboText.text = combo > 0 ? combo + "x" : "";
        judgeText.text = judge;

        judgeText.color = judge switch
        {
            "PERFECT" => Color.yellow,
            "GOOD"    => Color.green,
            "BAD"     => Color.red,
            _         => Color.white
        };

        CancelInvoke(nameof(HideJudge));
        Invoke(nameof(HideJudge), 0.5f);
    }

    void HideJudge() => judgeText.text = "";

    // ─────────────────── 排名 ───────────────────
    public string GetRank()
    {
        if (score >= 1000000 && missCount == 0)
        { nowRankText.color = new Color(1f, 0.73f, 0f); return "SSS"; }
        else if (score >= 950000)
        { nowRankText.color = new Color(1f, 0.73f, 0f); return "SS"; }
        else if (score >= 900000)
        { nowRankText.color = new Color(1f, 0.73f, 0f); return "S"; }
        else if (score >= 850000)
        { nowRankText.color = new Color(1f, 0.24f, 0f); return "AAA"; }
        else if (score >= 840000)
        { nowRankText.color = new Color(1f, 0.24f, 0f); return "AA"; }
        else if (score >= 800000)
        { nowRankText.color = new Color(1f, 0.24f, 0f); return "A"; }
        else if (score >= 780000)
        { nowRankText.color = new Color(0f, 0.67f, 1f); return "BBB"; }
        else if (score >= 750000)
        { nowRankText.color = new Color(0f, 0.67f, 1f); return "BB"; }
        else if (score >= 700000)
        { nowRankText.color = new Color(0f, 0.67f, 1f); return "B"; }
        else if (score >= 650000)
        { nowRankText.color = new Color(0f, 1f, 0.05f); return "C"; }
        else if (score >= 600000)
        { nowRankText.color = new Color(0f, 1f, 0.05f); return "D"; }
        else if (score >= 550000)
        { nowRankText.color = Color.white; return "E"; }
        else if (score >= 500000)
        { nowRankText.color = Color.white; return "F"; }
        else
        { nowRankText.color = Color.white; return "Z"; }
    }

    // ─────────────────── 遊戲結束 ───────────────────
    void CheckGameOver()
    {
        if (!audioSource.isPlaying && noteIndex >= beatmap.notes.Count && activeNotes.Count == 0)
        {
            isGameOver = true;
            SaveResults();
            Invoke(nameof(LoadResultScene), 1.5f);
        }
    }

    void SaveResults()
    {
        GameResult.rank         = GetRank();
        GameResult.score        = score;
        GameResult.combo        = Highcombo;
        GameResult.perfectCount = perfectCount;
        GameResult.goodCount    = goodCount;
        GameResult.badCount     = badCount;
        GameResult.missCount    = missCount;
        GameResult.songTitle    = SelectedSong.song != null ? SelectedSong.song.title : "";
    }

    void LoadResultScene() => UnityEngine.SceneManagement.SceneManager.LoadScene("ResultScene");
}