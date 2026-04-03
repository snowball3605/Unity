using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SongSelectManager : MonoBehaviour
{
    public static SongSelectManager instance;

    [Header("UI")]
    public Transform cardContainer;
    public GameObject cardPrefab;
    public ScrollRect scrollRect;

    [Header("開始按鈕")]
    public GameObject startButton;      // 右下角的開始按鈕
    public CanvasGroup startButtonCG;   // 開始按鈕的 CanvasGroup

    private List<SongCard> cards = new List<SongCard>();
    private SongCard selectedCard;
    private SongData selectedSong;
    
    [Header("TopBar")]
    public TMP_Text topTitleText;
    public TMP_Text topArtistText;

    void Awake() => instance = this;

    void Start()
    {
        // 隱藏開始按鈕
        startButton.SetActive(false);
        StartCoroutine(WaitAndBuild());
    }
    
    public SongData GetSelectedSong()
    {
        return selectedSong;
    }

    IEnumerator WaitAndBuild()
    {
        yield return new WaitForSeconds(0.5f);
        BuildCards();
    }

    void BuildCards()
    {
        foreach (SongData song in SongLoader.songs)
        {
            GameObject obj = Instantiate(cardPrefab, cardContainer);
            SongCard card = obj.GetComponent<SongCard>();
            card.Setup(song);
            cards.Add(card);

            // 連接點擊事件
            Button btn = obj.GetComponent<Button>();
            if (btn != null)
            {
                SongCard captured = card;
                btn.onClick.AddListener(() => captured.OnClick());
            }
        }
    }

    [Header("預覽")]
    public PreviewManager previewManager;

    public void SelectSong(SongData song, SongCard card)
    {
        if (selectedCard != null)
            selectedCard.SetSelected(false);

        selectedCard = card;
        selectedSong = song;
        SelectedSong.song = song;
        card.SetSelected(true);

        // 更新 TopBar
        topTitleText.text = song.title;
        topArtistText.text = song.artist;

        if (previewManager != null)
            previewManager.PlayPreview(song);

        ShowStartButton();
        ScrollToCard(card);
    }

    void ShowStartButton()
    {
        startButton.SetActive(true);

        if (startButtonCG != null)
        {
            startButtonCG.alpha = 0;
            startButtonCG.DOFade(1f, 0.3f);
        }

        RectTransform rt = startButton.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchoredPosition = new Vector2(200, rt.anchoredPosition.y);
            rt.DOAnchorPosX(0, 0.3f).SetEase(Ease.OutCubic);
        }
    }

    public void StartGame()
    {
        if (selectedSong == null) return;

        // 儲存選中的歌曲
        SelectedSong.song = selectedSong;

        // 載入遊戲場景
        UnityEngine.SceneManagement.SceneManager.LoadScene("music");
    }
    public void EditSong()
    {
        if (selectedSong == null) return;

        // 儲存選中的歌曲
        SelectedSong.song = selectedSong;

        // 進入編輯場景
        UnityEngine.SceneManagement.SceneManager.LoadScene("EditorScene");
    }

    void ScrollToCard(SongCard card)
    {
        Canvas.ForceUpdateCanvases();
        Vector2 pos = scrollRect.transform.InverseTransformPoint(cardContainer.position)
                    - scrollRect.transform.InverseTransformPoint(card.transform.position);
        scrollRect.content.DOAnchorPosY(pos.y, 0.3f).SetEase(Ease.OutCubic);
    }
}
