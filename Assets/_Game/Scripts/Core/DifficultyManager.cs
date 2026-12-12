
using UnityEngine;
using System;

public class DifficultyManager : MonoBehaviour
{
    [Header("Difficulty Settings")]
    [SerializeField, Min(1)]
    private int secondsPerLevel = 60;

    [SerializeField, Min(1)]
    private int maxDifficultyLevel = 10;

    [Header("Spawn Progression")]
    [SerializeField, Min(0)]
    private int extraEnemiesPerLevel = 2;

    [SerializeField, Min(0f)]
    private float spawnIntervalReduction = 0.3f;

    [SerializeField, Min(0.1f)]
    private float minSpawnInterval = 0.5f;

    [Header("Enemy Progression")]
    [SerializeField, Min(0f)]
    private float speedIncreasePerLevel = 0.05f;

    [SerializeField, Min(0f)]
    private float damageIncreasePerLevel = 0.10f;

    private GameManager gameManager;

    public int CurrentLevel { get; private set; } = 1;

    public int ExtraEnemies =>
        (CurrentLevel - 1) * extraEnemiesPerLevel;

    public float SpawnIntervalReduction =>
        (CurrentLevel - 1) * spawnIntervalReduction;

    public float SpeedMultiplier =>
        1f + (CurrentLevel - 1) * speedIncreasePerLevel;

    public float DamageMultiplier =>
        1f + (CurrentLevel - 1) * damageIncreasePerLevel;

    public event Action<int> OnDifficultyChanged;

    private void Start()
    {
        gameManager = GameManager.Instance;

        if (gameManager == null)
        {
            Debug.LogError("GameManager not found.");
            return;
        }

        gameManager.OnSurvivalTimeChanged +=
            HandleSurvivalTimeChanged;

        HandleSurvivalTimeChanged(
            gameManager.SurvivalSeconds
        );

        LogDifficulty();
    }

    private void HandleSurvivalTimeChanged(int seconds)
    {
        int newLevel = Mathf.Clamp(
            1 + seconds / secondsPerLevel,
            1,
            maxDifficultyLevel
        );

        if (newLevel == CurrentLevel)
            return;

        CurrentLevel = newLevel;

        OnDifficultyChanged?.Invoke(CurrentLevel);

        LogDifficulty();
    }

    public int GetMaxEnemies(int baseMaxEnemies)
    {
        return Mathf.Max(
            1,
            baseMaxEnemies + ExtraEnemies
        );
    }

    public float GetSpawnInterval(float baseInterval)
    {
        return Mathf.Max(
            minSpawnInterval,
            baseInterval - SpawnIntervalReduction
        );
    }

    private void LogDifficulty()
    {
        Debug.Log(
            $"Difficulty Level: {CurrentLevel} | " +
            $"Extra Enemies: {ExtraEnemies} | " +
            $"Spawn Reduction: {SpawnIntervalReduction:F2}s | " +
            $"Speed: {SpeedMultiplier:P0} | " +
            $"Damage: {DamageMultiplier:P0}"
        );
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnSurvivalTimeChanged -=
                HandleSurvivalTimeChanged;
        }
    }
}
