using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PressAnyButtonStart : MonoBehaviour
{
    [Header("UI")]
    public CanvasGroup fadePanel;
    public Canvas fadePanelCanvas;
    
    [Header("設定")] 
    public string insideScene = "Inside";
    public float fadeDuration = 2.0f;
    
    [Header("音效")]
    public AudioSource audioSource;
    public AudioClip startSound;
    
    private bool isTransitioning = false;

    [Header("tester")] 
    public string start = "No";
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown && !isTransitioning)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            StartCoroutine(pass());

        }
    }

    IEnumerator pass()
    {
        start = "Yes";
        isTransitioning = true;

        if (audioSource != null && startSound != null)
            
        audioSource.PlayOneShot(startSound);
        
        yield return new WaitForSeconds(0.2f);

        float elapsed = 0f;
        fadePanelCanvas.sortingOrder = 1;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadePanel.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }
        SceneManager.LoadScene(insideScene);
    }
}
