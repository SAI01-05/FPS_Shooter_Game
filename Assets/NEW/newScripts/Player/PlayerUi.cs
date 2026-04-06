using UnityEngine;
using TMPro;

public class PlayerUi : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI promptText;

    void Start()
    {
        // Optional: clear text on start
        if (promptText != null)
            promptText.text = string.Empty;
    }

    /// <summary>
    /// Updates the on-screen prompt text for player interactions
    /// </summary>
    /// <param name="promptMessage">The message to display</param>
    public void UpdateText(string promptMessage)
    {
        if (promptText != null)
            promptText.text = promptMessage;
    }
}