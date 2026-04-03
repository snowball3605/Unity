using System.Collections.Generic;

[System.Serializable]
public class NoteData {
    public int column;
    public float time;
    public float endTime; // 新增這行
}

[System.Serializable]
public class Beatmap
{
    public string songFileName;
    public float bpm;
    public List<NoteData> notes;
}