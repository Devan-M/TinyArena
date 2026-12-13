using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private bool startAutomatically = true;

    [Header("Player References")]
    [SerializeField] private ResourceInventory playerInventory;
    [SerializeField] private Health playerHealth;

    [Header("Score Settings")]
    [SerializeField, Min(0)] private int pointsPerKill = 100;
    [SerializeField, Min(0)] private int pointsPerSecond = 1;
    [SerializeField, Min(0)] private int pointsPerWood = 10;
    [SerializeField, Min(0)] private int pointsPerGold = 50;

    [Header("Player Death Settings")]
    [SerializeField] private GameObject deathEffectPrefab;
    [SerializeField, Min(0.1f)]
    private float deathEffectDuration = 1.8f;

    public GameState CurrentState { get; private set; }
        = GameState.Ready;

    public bool IsPlaying =>
        CurrentState == GameState.Playing;

    public int EnemiesKilled { get; private set; }

    public float SurvivalTime { get; private set; }

    public int SurvivalSeconds =>
        Mathf.FloorToInt(SurvivalTime);

    public event Action<int> OnSurvivalTimeChanged;

    private int lastReportedSecond;

    public event Action<int> OnEnemiesKilledChanged;

    public event Action<GameState> OnGameStateChanged;

    public int Score { get; private set; }

    public event Action<int> OnScoreChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (Instance != this)
            return;

        if (playerInventory != null)
        {
            playerInventory.OnResourceCollected += HandleResourceCollected;
        }
        else
        {
            Debug.LogWarning("Player Inventory not configured.");
        }

        if (playerHealth != null)
        {
            playerHealth.OnDeath += HandlePlayerDeath;
        }
        else
        {
            Debug.LogWarning("Player Health not configured.");
        }

        if (startAutomatically)
            StartGame();
    }

    private void Update()
    {
        if (!IsPlaying)
            return;

        SurvivalTime += Time.deltaTime;

        int currentSecond = SurvivalSeconds;

        if (currentSecond != lastReportedSecond)
        {
            int elapsedSeconds =
                currentSecond - lastReportedSecond;

            lastReportedSecond = currentSecond;

            AddScore(elapsedSeconds * pointsPerSecond);

            OnSurvivalTimeChanged?.Invoke(currentSecond);

            Debug.Log($"Survival Time: {GetFormattedSurvivalTime()}");
        }
    }

    public void StartGame()
    {
        if (CurrentState != GameState.Ready)
            return;

        Time.timeScale = 1f;
        EnemiesKilled = 0;
        SurvivalTime = 0f;
        lastReportedSecond = 0;
        Score = 0;
        SetState(GameState.Playing);
    }

    public void RegisterEnemyKill()
    {
        if (!IsPlaying)
            return;

        EnemiesKilled++;

        AddScore(pointsPerKill);

        Debug.Log($"Enemies Killed: {EnemiesKilled}");

        OnEnemiesKilledChanged?.Invoke(EnemiesKilled);
    }

    public string GetFormattedSurvivalTime()
    {
        int totalSeconds = SurvivalSeconds;

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        return $"{minutes:00}:{seconds:00}";
    }

    private void HandleResourceCollected(
    ResourceType type,
    int amount)
    {
        if (!IsPlaying || amount <= 0)
            return;

        int points = type switch
        {
            ResourceType.Wood => pointsPerWood * amount,
            ResourceType.Gold => pointsPerGold * amount,
            _ => 0
        };

        AddScore(points);
    }

    private void AddScore(int points)
    {
        if (!IsPlaying || points <= 0)
            return;

        Score += points;

        OnScoreChanged?.Invoke(Score);

        Debug.Log($"Score: {Score}");
    }

    private void HandlePlayerDeath()
    {
        if (!IsPlaying)
            return;

        StartCoroutine(PlayerDeathSequence());
    }

    private IEnumerator PlayerDeathSequence()
    {
        Time.timeScale = 0f;

        SetState(GameState.Dying);

        if (playerHealth != null)
        {
            Transform player = playerHealth.transform;

            if (deathEffectPrefab != null)
            {
                Instantiate(
                    deathEffectPrefab,
                    player.position,
                    Quaternion.identity
                );
            }

            SpriteRenderer[] renderers =
                player.GetComponentsInChildren<SpriteRenderer>();

            foreach (SpriteRenderer renderer in renderers)
            {
                renderer.enabled = false;
            }

            Collider2D[] colliders =
                player.GetComponentsInChildren<Collider2D>();

            foreach (Collider2D collider in colliders)
            {
                collider.enabled = false;
            }

            Rigidbody2D rb =
                player.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }
        }

        yield return new WaitForSecondsRealtime(
            deathEffectDuration
        );

        EndGame();
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing)
            return;

        AudioManager.Instance?.PlayPause();

        Time.timeScale = 0f;

        SetState(GameState.Paused);
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused)
            return;

        AudioManager.Instance?.PlayResume();

        Time.timeScale = 1f;

        SetState(GameState.Playing);
    }

    public void TogglePause()
    {
        if (CurrentState == GameState.Playing)
            PauseGame();
        else if (CurrentState == GameState.Paused)
            ResumeGame();
    }

    public void EndGame()
    {
        if (CurrentState != GameState.Playing &&
            CurrentState != GameState.Dying)
            return;

        AudioManager.Instance?.PlayGameOver();

        Time.timeScale = 0f;

        SetState(GameState.GameOver);
    }

    public void RestartGame()
    {
        if (CurrentState != GameState.GameOver &&
            CurrentState != GameState.Paused)
            return;

        AudioManager.Instance?.PlayButtonClick();

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMainMenu()
    {
        AudioManager.Instance?.PlayButtonClick();

        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    private void SetState(GameState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;

        bool reduceMusic =
    newState == GameState.Paused ||
    newState == GameState.Dying ||
    newState == GameState.GameOver;

        AudioManager.Instance?.SetMusicReduced(
            reduceMusic
        );

        Debug.Log($"Game State: {CurrentState}");

        OnGameStateChanged?.Invoke(CurrentState);
    }

    private void OnDestroy()
    {
        if (playerInventory != null)
        {
            playerInventory.OnResourceCollected -= HandleResourceCollected;
        }

        if (playerHealth != null)
        {
            playerHealth.OnDeath -= HandlePlayerDeath;
        }

        if (Instance == this)
            Instance = null;
    }
}
