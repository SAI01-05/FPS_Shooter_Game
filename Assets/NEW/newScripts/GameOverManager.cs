using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    // Global flag to check if game is over
    public static bool isGameOver = false;

    // =========================
    // UI REFERENCES
    // =========================

    [Header("UI")]
    public GameObject gameOverPanel;
    public GameObject healthBarUI;
    public GameObject crosshair;
    public GameObject vignetteUI;

    // =========================
    // UNITY METHODS
    // =========================

    void Start()
    {
        // Reset game over state at start
        isGameOver = false;

        // Hide game over panel initially
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // Ensure normal gameplay state
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // =========================
    // GAME OVER LOGIC
    // =========================

    public void ShowGameOver()
    {
        isGameOver = true;

        // Show game over UI
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Hide gameplay UI
        if (healthBarUI != null)
            healthBarUI.SetActive(false);

        if (crosshair != null)
            crosshair.SetActive(false);

        if (vignetteUI != null)
            vignetteUI.SetActive(false);

        // Freeze game time
        Time.timeScale = 0f;

        // Unlock cursor for menu interaction
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // =========================
    // RESTART LOGIC
    // =========================

    public void RestartGame()
    {
        isGameOver = false;

        // Reset time and cursor
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Restart scene with slight delay
        StartCoroutine(RestartScene());
    }

    IEnumerator RestartScene()
    {
        // Wait one frame to avoid issues during reload
        yield return null;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // =========================
    // MAIN MENU
    // =========================

    public void GoToMainMenu()
    {
        isGameOver = false;

        // Reset time and cursor for menu
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("MainMenu");
    }
}