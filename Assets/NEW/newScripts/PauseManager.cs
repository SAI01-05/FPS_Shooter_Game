using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    // Global pause flag (used by other scripts like Gun, Enemy, etc.)
    public static bool isPausedGlobal = false;

    // =========================
    // UI REFERENCES
    // =========================

    public GameObject pauseMenuUI;
    public GameObject crosshair;

    // Internal pause state
    private bool isPaused = false;

    // =========================
    // UNITY METHODS
    // =========================

    void Start()
    {
        // Ensure pause menu is hidden at start
        pauseMenuUI.SetActive(false);

        // Ensure normal game state
        Time.timeScale = 1f;
        isPausedGlobal = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Do not allow pause if game is already over
        if (GameOverManager.isGameOver) return;

        // Toggle pause on Escape key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    // =========================
    // PAUSE LOGIC
    // =========================

    void Pause()
    {
        // Extra safety check
        if (GameOverManager.isGameOver) return;

        // Show pause UI
        pauseMenuUI.SetActive(true);

        // Hide crosshair during pause
        if (crosshair != null)
            crosshair.SetActive(false);

        // Freeze game time
        Time.timeScale = 0f;

        isPaused = true;
        isPausedGlobal = true;

        // Unlock cursor for UI interaction
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // =========================
    // RESUME LOGIC
    // =========================

    public void Resume()
    {
        // Extra safety check
        if (GameOverManager.isGameOver) return;

        // Hide pause UI
        pauseMenuUI.SetActive(false);

        // Show crosshair again
        if (crosshair != null)
            crosshair.SetActive(true);

        // Resume game time
        Time.timeScale = 1f;

        isPaused = false;
        isPausedGlobal = false;

        // Lock cursor back to game
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // =========================
    // MAIN MENU
    // =========================

    public void GoToMainMenu()
    {
        // Reset pause state
        isPaused = false;
        isPausedGlobal = false;

        // Ensure time is running
        Time.timeScale = 1f;

        // Load main menu scene
        SceneManager.LoadScene("MainMenu");
    }
}