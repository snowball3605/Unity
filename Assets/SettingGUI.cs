using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PanelController : MonoBehaviour
{
    public RectTransform panel;
    public CanvasGroup canvasGroup;
    public float animDuration = 0.3f;

    void Start()
    {
        panel.localScale = Vector3.zero;
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    void Update()
    {
        KeyCode ESC = KeyCode.Escape;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (canvasGroup.interactable == true || canvasGroup.blocksRaycasts == true)
            {
                panel.DOScale(Vector3.zero, animDuration).SetEase(Ease.InBack);
                canvasGroup.DOFade(0f, animDuration).OnComplete(() =>
                {
                    canvasGroup.interactable = false;
                    canvasGroup.blocksRaycasts = false;
                });
            }
            else
            {
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
                panel.DOScale(Vector3.one, animDuration).SetEase(Ease.OutBack);
                canvasGroup.DOFade(1f, animDuration);
            }
        }
    }

    public void OpenPanel()
    {
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        panel.DOScale(Vector3.one, animDuration).SetEase(Ease.OutBack);
        canvasGroup.DOFade(1f, animDuration);
    }

    public void ClosePanel()
    {
        panel.DOScale(Vector3.zero, animDuration).SetEase(Ease.InBack);
        canvasGroup.DOFade(0f, animDuration).OnComplete(() =>
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        });
    }
}
