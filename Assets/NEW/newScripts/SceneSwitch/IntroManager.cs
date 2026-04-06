using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    [Header("UI References")]
    public Image fadePanel;   // Black panel for fade in/out
    public Transform logo;    // Logo to animate (zoom in)

    private float time = 0f;  // Timer for intro sequence

    void Update()
    {
        // Update timer every frame
        time += Time.deltaTime;

        // =========================
        // FADE IN: 0–1 seconds
        // =========================
        if (time < 1f)
        {
            // Alpha from 1 → 0 (fade panel transparent)
            fadePanel.color = new Color(0, 0, 0, 1 - time);
        }

        // =========================
        // LOGO ZOOM: 0.5–2 seconds
        // =========================
        if (time > 0.5f && time < 2f)
        {
            // Scale logo smoothly from 0.85 → 1
            logo.localScale = Vector3.Lerp(
                new Vector3(0.85f, 0.85f, 0.85f),
                Vector3.one,
                (time - 0.5f) / 1.5f
            );
        }

        // =========================
        // FADE OUT: 4–5 seconds
        // =========================
        if (time > 4f && time < 5f)
        {
            // Alpha from 0 → 1 (fade panel opaque)
            fadePanel.color = new Color(0, 0, 0, time - 4f);
        }

        // =========================
        // LOAD MAIN MENU: 6 seconds
        // =========================
        if (time > 6f)
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}