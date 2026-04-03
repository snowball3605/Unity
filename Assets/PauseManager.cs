using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel;
    public CanvasGroup pauseCanvasGroup;

    private bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;        // 暫停所有物理和動畫
        AudioListener.pause = true; // 暫停音樂

        // 顯示暫停面板
        pausePanel.SetActive(true);
        pauseCanvasGroup.alpha = 0;
        pauseCanvasGroup.DOFade(1f, 0.2f).SetUpdate(true); // SetUpdate 讓 timeScale=0 時也能執行
    }

    public void Resume()
    {
        pauseCanvasGroup.DOFade(0f, 0.2f).SetUpdate(true).OnComplete(() =>
        {
            isPaused = false;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            pausePanel.SetActive(false);
        });
    }

    public void Restart()
    {
        // 恢復時間再重載場景
        Time.timeScale = 1f;
        AudioListener.pause = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Inside");
    }
}