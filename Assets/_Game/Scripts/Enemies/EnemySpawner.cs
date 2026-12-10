
using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private WarriorAppearance player;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float spawnDistance = 7f;
    [SerializeField] private int maxEnemies = 10;

    private float timer;

    private readonly List<GameObject> enemies = new();

    private void Update()
    {
        if (player == null)
            return;

        if (player.GetComponent<Health>().IsDead)
            return;

        enemies.RemoveAll(enemy => enemy == null);

        timer += Time.deltaTime;

        if (timer >= spawnInterval &&
            enemies.Count < maxEnemies)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);

        Vector2 direction = new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        );

        Vector3 spawnPosition = player.transform.position
            + (Vector3)(direction * spawnDistance);

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );

        WarriorAppearance appearance =
            enemy.GetComponent<WarriorAppearance>();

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

        enemies.Add(enemy);
    }
}
