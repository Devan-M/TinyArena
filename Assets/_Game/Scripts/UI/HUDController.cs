using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private TMP_Text timerText;

    [Header("Stats")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text killsText;
    [SerializeField] private TMP_Text levelText;

    [Header("Manager References")]
    [SerializeField] private DifficultyManager difficultyManager;

    private GameManager gameManager;

    private void Start()
    {
        gameManager = GameManager.Instance;

        if (gameManager == null)
        {
            Debug.LogError("HUDController: GameManager not found.");
            return;
        }

        gameManager.OnSurvivalTimeChanged += UpdateTimer;
        gameManager.OnScoreChanged += UpdateScore;
        gameManager.OnEnemiesKilledChanged += UpdateKills;

        if (difficultyManager != null)
        {
            difficultyManager.OnDifficultyChanged += UpdateLevel;
        }
        else
        {
            Debug.LogWarning(
                "HUDController: DifficultyManager not configured."
            );
        }

        RefreshHUD();
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnSurvivalTimeChanged -= UpdateTimer;
            gameManager.OnScoreChanged -= UpdateScore;
            gameManager.OnEnemiesKilledChanged -= UpdateKills;
        }

        if (difficultyManager != null)
        {
            difficultyManager.OnDifficultyChanged -= UpdateLevel;
        }
    }

    private void RefreshHUD()
    {
        RefreshTimer();

        UpdateScore(gameManager.Score);
        UpdateKills(gameManager.EnemiesKilled);

        if (difficultyManager != null)
        {
            UpdateLevel(difficultyManager.CurrentLevel);
        }
    }

    private void UpdateTimer(int seconds)
    {
        RefreshTimer();
    }

    private void RefreshTimer()
    {
        if (timerText != null && gameManager != null)
        {
            timerText.text =
                gameManager.GetFormattedSurvivalTime();
        }
    }

    private void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    private void UpdateKills(int kills)
    {
        if (killsText != null)
        {
            killsText.text = kills.ToString();
        }
    }

    private void UpdateLevel(int level)
    {
        if (levelText != null)
        {
            levelText.text = level.ToString();
        }
    }
}