using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Gameplay Stats")]
    public int maxLives = 3;
    public int scorePerEnemy = 10;
    public int speedUpScoreThreshold = 200;
    public float speedMultiplierWhenBoosted = 1.45f;

    [Header("UI References")]
    public Text scoreText;
    public Text livesText;
    public GameObject gameOverPanel;

    public int CurrentScore { get; private set; }
    public int CurrentLives { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsSpeedBoosted => CurrentScore >= speedUpScoreThreshold;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        Time.timeScale = 1f;
        CurrentScore = 0;
        CurrentLives = maxLives;
        IsGameOver = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateUI();
    }

    public void AddScore(int points)
    {
        if (IsGameOver) return;

        CurrentScore += points;
        UpdateUI();
    }

    public void LoseLife(int amount = 1)
    {
        if (IsGameOver) return;

        CurrentLives -= amount;
        if (CurrentLives < 0) CurrentLives = 0;

        UpdateUI();

        if (CurrentLives <= 0)
        {
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        IsGameOver = true;
        Time.timeScale = 0f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + CurrentScore;
        }

        if (livesText != null)
        {
            livesText.text = "Lives: " + CurrentLives + " / " + maxLives;
        }
    }
}
