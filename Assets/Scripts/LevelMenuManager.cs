using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelMenuManager : MonoBehaviour
{
    [Header("Menu UI Components")]
    // NEW: We add slots for the master folder and the blur so the script can turn them off
    public GameObject levelMenuMaster;
    public GameObject blurVolume;

    [Header("Level Buttons")]
    public Button[] levelButtons;

    void Start()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (i + 1 > unlockedLevel)
            {
                levelButtons[i].interactable = false;
            }
            else
            {
                levelButtons[i].interactable = true;
            }
        }
    }

    public void LoadLevel(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }

    // NEW: This is the function your Back button will use!
    public void CloseMenu()
    {
        // Turn off the whole menu folder
        if (levelMenuMaster != null)
        {
            levelMenuMaster.SetActive(false);
        }

        // Turn off the blur background
        if (blurVolume != null)
        {
            blurVolume.SetActive(false);
        }
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("UnlockedLevel");
        Debug.Log("Progress Reset!");
    }
}