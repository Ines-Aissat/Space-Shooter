
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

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

    [Header("Health Bar")]
    public Image healthBarImage;
    public Sprite[] healthBarSprites;
    public float frameDelay = 0.08f;

    private Coroutine healthAnimation;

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

        if (healthBarImage != null && healthBarSprites != null && healthBarSprites.Length > 0)
        {
            healthBarImage.sprite = healthBarSprites[0];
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

        int previousLives = CurrentLives;

        CurrentLives -= amount;
        CurrentLives = Mathf.Clamp(CurrentLives, 0, maxLives);

        if (CurrentLives < previousLives && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDamage();
        }
        
        if (healthAnimation != null)
        {
            StopCoroutine(healthAnimation);
        }

        healthAnimation = StartCoroutine(PlayHealthAnimation(previousLives));

        UpdateUI();

        if (CurrentLives <= 0)
        {
            TriggerGameOver();
        }
    }

    IEnumerator PlayHealthAnimation(int previousLives)
    {
        if (healthBarImage == null || healthBarSprites == null) yield break;

        int startFrame = (maxLives - previousLives) * 2;

        int endFrame = (maxLives - CurrentLives) * 2;

        for (int i = startFrame + 1; i <= endFrame; i++)
        {
            if (i >= healthBarSprites.Length) break;

            healthBarImage.sprite = healthBarSprites[i];

            yield return new WaitForSecondsRealtime(frameDelay);
        }

        healthAnimation = null;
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
