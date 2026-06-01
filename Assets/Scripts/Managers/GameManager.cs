using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int lives = 3;
    public int maxLives = 3;
    public int gunLevel = 1;
    public int maxGunLevel = 5;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI livesText;
    public Image[] livesImages;
    public GameObject playerPrefab;
    public Transform playerSpawnPoint;

    private float gameTime = 0f;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        score = 0;
        lives = maxLives;
        gunLevel = 1;
        gameTime = 0f;
        UpdateUI();

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayGameplayMusic();
        }
    }

    void Update()
    {
        gameTime += Time.deltaTime;
        UpdateTimeDisplay();
    }

    void UpdateTimeDisplay()
    {
        if (timeText != null)
        {
            int minutes = Mathf.FloorToInt(gameTime / 60f);
            int seconds = Mathf.FloorToInt(gameTime % 60f);
            timeText.text = $"{minutes:00}:{seconds:00}";
        }
    }

    public void AddScore(int points)
    {
        score += points;
        CheckGunLevelUp();
        UpdateUI();
    }

    void CheckGunLevelUp()
    {
        int newLevel = (score / 100) + 1;
        newLevel = Mathf.Clamp(newLevel, 1, maxGunLevel);

        if (newLevel > gunLevel)
        {
            gunLevel = newLevel;
            Debug.Log("Gun Level Up! Level: " + gunLevel);
        }
    }

    public void TakeDamage()
    {
        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"{score}";
        }

        if (timeText != null)
        {
            int minutes = Mathf.FloorToInt(gameTime / 60f);
            int seconds = Mathf.FloorToInt(gameTime % 60f);
            timeText.text = $"{minutes:00}:{seconds:00}";
        }

        if (livesText != null)
        {
            livesText.text = "";
        }

        if (livesImages != null)
        {
            for (int i = 0; i < livesImages.Length; i++)
            {
                if (livesImages[i] != null)
                {
                    livesImages[i].enabled = i < lives;
                }
            }
        }
    }

    public float GetDifficultyMultiplier()
    {
        float multiplier = 1f + (gameTime / 30f) * 0.5f;
        return Mathf.Clamp(multiplier, 1f, 3f);
    }

    public void GameOver()
    {
        PlayerPrefs.SetInt("FinalScore", score);
        PlayerPrefs.SetFloat("FinalTime", gameTime);

        if (AudioManager.instance != null)
        {
            AudioManager.instance.StopMusic();
            AudioManager.instance.PlayGameOverSound();
        }

        SceneManager.LoadScene("EndGame");
    }

    public void RestartGame()
    {
        score = 0;
        lives = maxLives;
        gunLevel = 1;
        gameTime = 0f;
        SceneManager.LoadScene("Gameplay");
    }

    public void LoadMainMenu()
    {
        score = 0;
        lives = maxLives;
        gunLevel = 1;
        gameTime = 0f;

        if (AudioManager.instance != null)
        {
            AudioManager.instance.StopMusic();
            AudioManager.instance.PlayMainMenuMusic();
        }

        SceneManager.LoadScene("MainMenu");
    }
}
