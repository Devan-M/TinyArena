using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private WarriorAppearance player;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private WorldGenerator worldGenerator;
    [SerializeField] private DifficultyManager difficultyManager;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxEnemies = 10;

    [Header("Camera Settings")]
    [SerializeField] private float spawnMargin = 2f;
    [SerializeField] private float spawnExtraDistance = 2f;

    [Header("Collision Settings")]
    [SerializeField] private LayerMask blockedLayers;
    [SerializeField] private float spawnCheckRadius = 0.5f;
    [SerializeField] private int maxSpawnAttempts = 30;

    [Header("Despawn Settings")]
    [SerializeField] private float despawnDistance = 35f;

    private float timer;
    private Health playerHealth;

    private readonly List<GameObject> enemies = new();

    public int CurrentMaxEnemies =>
    difficultyManager != null
        ? difficultyManager.GetMaxEnemies(maxEnemies)
        : maxEnemies;

    public float CurrentSpawnInterval =>
        difficultyManager != null
            ? difficultyManager.GetSpawnInterval(spawnInterval)
            : spawnInterval;

    public int ActiveEnemyCount => enemies.Count;

    private void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (player != null)
            playerHealth = player.GetComponent<Health>();

        if (difficultyManager != null)
        {
            difficultyManager.OnDifficultyChanged +=
                HandleDifficultyChanged;
        }
    }

    private void LateUpdate()
    {
        if (GameManager.Instance != null &&
    !GameManager.Instance.IsPlaying)
            return;

        if (player == null ||
            playerHealth == null ||
            playerHealth.IsDead ||
            mainCamera == null ||
            worldGenerator == null ||
            enemyPrefab == null)
        {
            return;
        }

        enemies.RemoveAll(enemy => enemy == null);

        RemoveDistantEnemies();

        timer += Time.deltaTime;

        if (timer >= CurrentSpawnInterval &&
            enemies.Count < CurrentMaxEnemies)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    private void ApplyEnemyDifficulty(GameObject enemy)
    {
        if (enemy == null)
            return;

        float speedMultiplier = difficultyManager != null
            ? difficultyManager.SpeedMultiplier
            : 1f;

        float damageMultiplier = difficultyManager != null
            ? difficultyManager.DamageMultiplier
            : 1f;

        EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

        WarriorCombat combat =
            enemy.GetComponent<WarriorCombat>();

        if (enemyAI != null)
        {
            enemyAI.SetSpeedMultiplier(speedMultiplier);
        }

        if (combat != null)
        {
            combat.SetDamageMultiplier(damageMultiplier);
        }
    }

    private void HandleDifficultyChanged(int level)
    {
        foreach (GameObject enemy in enemies)
        {
            ApplyEnemyDifficulty(enemy);
        }

        Debug.Log(
            $"Enemy Difficulty Updated | " +
            $"Level: {level} | " +
            $"Speed: {difficultyManager.SpeedMultiplier:P0} | " +
            $"Damage: {difficultyManager.DamageMultiplier:P0}"
        );
    }

    private void SpawnEnemy()
    {
        for (int attempt = 0;
             attempt < maxSpawnAttempts;
             attempt++)
        {
            Vector3 spawnPosition = GetOffscreenPosition();

            // Verifica se o chunk está carregado.
            if (!worldGenerator.IsPositionLoaded(spawnPosition))
                continue;

            // Verifica obstáculos e outros personagens.
            Collider2D collision = Physics2D.OverlapCircle(
                spawnPosition,
                spawnCheckRadius,
                blockedLayers
            );

            if (collision != null)
                continue;

            GameObject enemy = Instantiate(
                enemyPrefab,
                spawnPosition,
                Quaternion.identity
            );

            WarriorAppearance appearance =
                enemy.GetComponent<WarriorAppearance>();

            if (appearance != null)
            {
                List<WarriorColor> availableColors = new()
                {
                    WarriorColor.Blue,
                    WarriorColor.Purple,
                    WarriorColor.Red,
                    WarriorColor.Yellow
                };

                availableColors.Remove(player.CurrentColor);

                WarriorColor randomColor = availableColors[
                    Random.Range(0, availableColors.Count)
                ];

                appearance.SetColor(randomColor);
            }

            ApplyEnemyDifficulty(enemy);

            enemies.Add(enemy);

            Debug.Log(
    $"Enemy Spawned | " +
    $"Active: {ActiveEnemyCount}/{CurrentMaxEnemies} | " +
    $"Interval: {CurrentSpawnInterval:F2}s"
);

            return;
        }
    }

    private Vector3 GetOffscreenPosition()
    {
        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;

        Vector3 cameraPosition = mainCamera.transform.position;

        float distance = spawnMargin +
            Random.Range(0f, spawnExtraDistance);

        float x = 0f;
        float y = 0f;

        int side = Random.Range(0, 4);

        switch (side)
        {
            case 0: // Esquerda
                x = -halfWidth - distance;
                y = Random.Range(-halfHeight, halfHeight);
                break;

            case 1: // Direita
                x = halfWidth + distance;
                y = Random.Range(-halfHeight, halfHeight);
                break;

            case 2: // Superior
                x = Random.Range(-halfWidth, halfWidth);
                y = halfHeight + distance;
                break;

            case 3: // Inferior
                x = Random.Range(-halfWidth, halfWidth);
                y = -halfHeight - distance;
                break;
        }

        return new Vector3(
            cameraPosition.x + x,
            cameraPosition.y + y,
            player.transform.position.z
        );
    }

    private void RemoveDistantEnemies()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            GameObject enemy = enemies[i];

            if (enemy == null)
            {
                enemies.RemoveAt(i);
                continue;
            }

            float distance = Vector2.Distance(
                player.transform.position,
                enemy.transform.position
            );

            if (distance > despawnDistance)
            {
                Vector3 viewportPosition =
                    mainCamera.WorldToViewportPoint(
                        enemy.transform.position
                    );

                bool outsideCamera =
                    viewportPosition.x < -0.2f ||
                    viewportPosition.x > 1.2f ||
                    viewportPosition.y < -0.2f ||
                    viewportPosition.y > 1.2f;

                if (outsideCamera)
                {
                    Destroy(enemy);
                    enemies.RemoveAt(i);
                }
            }
        }
    }

    private void OnDestroy()
    {
        if (difficultyManager != null)
        {
            difficultyManager.OnDifficultyChanged -=
                HandleDifficultyChanged;
        }
    }
}