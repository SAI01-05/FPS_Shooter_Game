using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitch : MonoBehaviour
{
    // Call this to load a scene by its build index
    public void OpenScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    // Call this to quit the game (works in build, not editor)
    public void QuitGame()
    {
        Application.Quit();
    }
}