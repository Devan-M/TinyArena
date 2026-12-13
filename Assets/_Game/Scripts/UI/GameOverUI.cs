using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("Panel Reference")]
    [SerializeField] private GameObject overlay;

    [Header("Game References")]
    [SerializeField] private DifficultyManager difficultyManager;
    [SerializeField] private ResourceInventory playerInventory;

    [Header("Result Texts")]
    [SerializeField] private TMP_Text survivalText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text killsText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text woodText;
    [SerializeField] private TMP_Text goldText;

    private GameManager gameManager;

    private void Awake()
    {
        overlay.SetActive(false);
    }

    private void Start()
    {
        gameManager = GameManager.Instance;

        if (gameManager == null)
        {
            Debug.LogError("GameManager not found.");
            return;
        }

        gameManager.OnGameStateChanged += HandleGameStateChanged;

        HandleGameStateChanged(gameManager.CurrentState);
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (state == GameState.GameOver)
        {
            RefreshResults();
            overlay.SetActive(true);
        }
        else
        {
            overlay.SetActive(false);
        }
    }

    private void RefreshResults()
    {
        survivalText.text =
            gameManager.GetFormattedSurvivalTime();

        scoreText.text =
            gameManager.Score.ToString();

        killsText.text =
            gameManager.EnemiesKilled.ToString();

        levelText.text = difficultyManager != null
            ? difficultyManager.CurrentLevel.ToString()
            : "1";

        woodText.text = playerInventory != null
            ? playerInventory.GetAmount(ResourceType.Wood).ToString()
            : "0";

        goldText.text = playerInventory != null
            ? playerInventory.GetAmount(ResourceType.Gold).ToString()
            : "0";
    }

    public void OnPlayAgainClicked()
    {
        if (gameManager == null)
            return;

        gameManager.RestartGame();
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnGameStateChanged -=
                HandleGameStateChanged;
        }
    }

    public void OnMainMenuClicked()
    {
        gameManager?.ReturnToMainMenu();
    }
}