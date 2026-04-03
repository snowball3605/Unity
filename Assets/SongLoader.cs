using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class SongLoader : MonoBehaviour
{
    public static List<SongData> songs = new List<SongData>();

    void Start()
    {
        StartCoroutine(LoadFromJson());
    }

    IEnumerator LoadFromJson()
    {
        string jsonPath = "file://" + Application.streamingAssetsPath + "/Songs/songs.json";

        using (UnityWebRequest req = UnityWebRequest.Get(jsonPath))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("讀取 songs.json 失敗：" + req.error);
                yield break;
            }

            // 解析 JSON
            SongDatabase db = JsonUtility.FromJson<SongDatabase>(req.downloadHandler.text);
            songs = db.songs;

            // 填入音樂路徑和封面
            foreach (SongData song in songs)
            {
                song.audioPath = Application.streamingAssetsPath + "/Songs/" + song.fileName;

                // 讀取同名封面圖
                string coverPath = Application.streamingAssetsPath + "/Songs/" 
                                                                   + Path.GetFileNameWithoutExtension(song.fileName) + ".jpg";
                StartCoroutine(LoadCoverArt(song, coverPath));
            }
        }
    }

    IEnumerator LoadCoverArt(SongData song, string imagePath)
    {
        if (!File.Exists(imagePath)) yield break;

        using (UnityWebRequest req = UnityWebRequestTexture.GetTexture("file://" + imagePath))
        {
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
            {
                Texture2D tex = DownloadHandlerTexture.GetContent(req);
                song.coverArt = Sprite.Create(tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f));
            }
        }
    }
}