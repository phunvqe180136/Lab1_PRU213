using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GameObject guidePanel;

    void Start()
    {
        if (guidePanel != null)
        {
            guidePanel.SetActive(false);
        }

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayMainMenuMusic();
        }
    }

    public void PlayGame()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayClickSound();
        }
        SceneManager.LoadScene("Gameplay");
    }

    public void ShowGuide()
    {
        if (guidePanel != null)
        {
            guidePanel.SetActive(true);
        }
    }

    public void HideGuide()
    {
        if (guidePanel != null)
        {
            guidePanel.SetActive(false);
        }
    }

    public void QuitGame()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayClickSound();
        }
        Application.Quit();
        Debug.Log("Da thoat game!");
    }
}
