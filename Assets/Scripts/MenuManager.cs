using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;
    [SerializeField] private GameObject difficultyPanel;
    [SerializeField] private GameObject aboutPanel;
    [SerializeField] private GameObject settingPanel;

    private void Start()
    {
        difficultyPanel.SetActive(false);
        aboutPanel.SetActive(false);
        settingPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void Play()
    {
        difficultyPanel.SetActive(true);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("GamePlayScene");
        Time.timeScale = 1f;
    }

    public void Settings()
    {
        settingPanel.SetActive(true);
    }

    public void About()
    {
        aboutPanel.SetActive(true);
    }

    public void Back()
    {
        difficultyPanel.SetActive(false);
        aboutPanel.SetActive(false);
        settingPanel.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
