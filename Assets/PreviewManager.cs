using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class PreviewManager : MonoBehaviour
{
    [Header("影片")]
    public VideoPlayer videoPlayer;
    public RawImage videoDisplay;

    [Header("音樂")]
    public AudioSource audioSource;

    public SongData test;

    private RenderTexture renderTexture;
    private Coroutine currentCoroutine;

    void Start()
    {
        audioSource.volume = 0.06f;
        videoPlayer.targetTexture = videoDisplay.texture as RenderTexture;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
    }

    public void PlayPreview(SongData song)
    {

        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(LoadAndPlay(song));
    }

    IEnumerator LoadAndPlay(SongData song)
    {
        videoPlayer.Stop();
        audioSource.Stop();

        if (!string.IsNullOrEmpty(song.videoFileName))
        {
            string videoPath = "file://" + Application.streamingAssetsPath 
                                         + "/Songs/" + song.videoFileName;
            videoPlayer.url = videoPath;
            videoPlayer.Play();
        }
        else
        {
            Debug.Log("videoFileName 是空的！");
        }

        // 載入音樂
        string audioPath = "file://" + song.audioPath;
        using (var req = UnityEngine.Networking.UnityWebRequestMultimedia
                   .GetAudioClip(audioPath, AudioType.MPEG))
        {
            yield return req.SendWebRequest();
            if (req.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                audioSource.clip = UnityEngine.Networking
                    .DownloadHandlerAudioClip.GetContent(req);
                audioSource.Play();
            }
        }
    }

    public void StopPreview()
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        videoPlayer.Stop();
        audioSource.Stop();
    }
}
