using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class EndGameManager : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI finalTimeText;

    void Start()
    {
        // Hien thi diem va thoi gian
        if (finalScoreText != null)
        {
            int score = PlayerPrefs.GetInt("FinalScore", 0);
            finalScoreText.text = "Score: " + score;
        }

        if (finalTimeText != null)
        {
            float time = PlayerPrefs.GetFloat("FinalTime", 0f);
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            finalTimeText.text = "Time: " + string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        // Phat am thanh game over
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayGameOverSound();
        }
    }

    public void PlayAgain()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayClickSound();
        }
        SceneManager.LoadScene("Gameplay");
    }

    public void MainMenu()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayClickSound();
        }
        SceneManager.LoadScene("MainMenu");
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
