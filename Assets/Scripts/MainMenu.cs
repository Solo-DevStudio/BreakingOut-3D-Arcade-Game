using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Menu Panels")]
    // NEW: We create a slot for your Level Menu so the script knows what to turn on
    public GameObject levelSelectionPanel;

    public void PlayGame()
    {
        // Instead of loading a scene, turn on the Level Menu UI!
        if (levelSelectionPanel != null)
        {
            levelSelectionPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("You forgot to assign the Level Selection Panel in the inspector!");
        }
    }

    public void QuitGame()
    {
        Debug.Log("Game is exiting...");
        Application.Quit();
    }
}