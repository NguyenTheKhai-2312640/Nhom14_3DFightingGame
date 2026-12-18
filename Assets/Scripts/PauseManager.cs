using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;

    [Header("Pause Settings")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingPanel;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        Time.timeScale = 1f;
        IsPaused = false;
    }

    private void Update()
    {
        // Nhấn P để Pause / Resume
        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    public void PauseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;

        // Dừng toàn bộ âm thanh
        AudioListener.pause = true;

        if (pausePanel != null)
        {
            Cursor.lockState = CursorLockMode.None;
            pausePanel.SetActive(true);
        }
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        // Phát lại âm thanh
        AudioListener.pause = false;

        if (pausePanel != null)
        {
            Cursor.lockState = CursorLockMode.Locked;
            pausePanel.SetActive(false);
        }
    }

    public void TogglePause()
    {
        if (IsPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        IsPaused = false;

        // Phát lại âm thanh
        AudioListener.pause = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void Settings()
    {
        settingPanel.SetActive(true);
        pausePanel.SetActive(false);
    }

    public void Back()
    {
        settingPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        // Phát lại âm thanh
        AudioListener.pause = false;
        SceneManager.LoadScene("MainMenuScene");
        Cursor.lockState = CursorLockMode.None;
    }
}

