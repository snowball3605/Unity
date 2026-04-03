using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class PasswordManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject passwordPanel;
    public TMP_InputField passwordInput;
    public TMP_Text errorText;
    public SongData test;
    
    
    private string correctPassword = "Raistey!";

    void Start()
    {
        passwordPanel.SetActive(false);
        errorText.gameObject.SetActive(false);
    }
    
    public void OpenPasswordPanel()
    {
        test = SelectedSong.song;
        if (SelectedSong.song == null)
        {
            return;
        }

        passwordPanel.SetActive(true);
        passwordInput.text = "";
        errorText.gameObject.SetActive(false);
        passwordInput.ActivateInputField();
    }
    
    public void Confirm()
    {
        if (passwordInput.text == correctPassword)
        {
            passwordPanel.SetActive(false);
            SelectedSong.song = SongSelectManager.instance.GetSelectedSong();
            UnityEngine.SceneManagement.SceneManager.LoadScene("EditorScene");
        }
        else
        {
            // 密碼錯誤
            errorText.gameObject.SetActive(true);
            passwordInput.text = "";
            passwordInput.ActivateInputField();
        }
    }

    // 取消按鈕
    public void Cancel()
    {
        passwordPanel.SetActive(false);
        errorText.gameObject.SetActive(false);
        passwordInput.text = "";
    }

    // 按 Enter 也可以確認
    void Update()
    {
        if (passwordPanel.activeSelf && Input.GetKeyDown(KeyCode.Return))
            Confirm();
    }
}
