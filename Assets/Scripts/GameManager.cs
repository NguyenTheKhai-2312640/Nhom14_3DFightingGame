using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject gameOverPanel;

    private bool gameEnded = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Ẩn các panel khi bắt đầu game
        victoryPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    // Gọi khi Player chết
    public void GameOver()
    {
        if (gameEnded) return;

        gameEnded = true;

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;

        // Dừng toàn bộ âm thanh
        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
    }

    // Gọi khi Enemy chết
    public void Victory()
    {
        if (gameEnded) return;

        gameEnded = true;

        victoryPanel.SetActive(true);

        Time.timeScale = 0f;

        // Dừng toàn bộ âm thanh
        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
    }

    // Chơi lại game
    public void RestartGame()
    {
        Time.timeScale = 1f;

        // Phát lại âm thanh
        AudioListener.pause = false;

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Thoát game
    public void QuitGame()
    {
        Time.timeScale = 1f;
        // Phát lại âm thanh
        AudioListener.pause = false;
        SceneManager.LoadScene("MainMenuScene");
        Cursor.lockState = CursorLockMode.None;
    }
}

