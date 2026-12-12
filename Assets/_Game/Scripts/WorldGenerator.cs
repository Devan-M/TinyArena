using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WorldGenerator : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Tilemap groundTilemap;
    public TileBase grassTile;
    public Transform worldObjects;

    [Header("World Settings")]
    [Min(1)] public int chunkSize = 32;
    [Min(1)] public int renderDistance = 1;
    public int worldSeed = 12345;

    [Header("Environment Settings")]
    [Min(0)] public float safeSpawnRadius = 5f;
    public EnvironmentSpawnGroup[] spawnGroups;

    private HashSet<Vector2Int> loadedChunks = new();

    private Dictionary<Vector2Int, List<GameObject>>
        chunkObjects = new();

    private Vector2Int currentChunk;
    private Vector2 initialPlayerPosition;

    private struct SpawnedPosition
    {
        public Vector2 position;
        public float minDistance;
        public float footprintRadius;

        public SpawnedPosition(
            Vector2 position,
            float minDistance,
            float footprintRadius)
        {
            this.position = position;
            this.minDistance = minDistance;
            this.footprintRadius = footprintRadius;
        }
    }

    void Start()
    {
        initialPlayerPosition = player.position;

        groundTilemap.ClearAllTiles();

        currentChunk = GetPlayerChunk();

        UpdateChunks();
    }

    void Update()
    {
        Vector2Int playerChunk = GetPlayerChunk();

        if (playerChunk != currentChunk)
        {
            currentChunk = playerChunk;

            UpdateChunks();
        }
    }

    Vector2Int GetPlayerChunk()
    {
        Vector3Int cell = groundTilemap.WorldToCell(
            player.position
        );

        return new Vector2Int(
            Mathf.FloorToInt((float)cell.x / chunkSize),
            Mathf.FloorToInt((float)cell.y / chunkSize)
        );
    }

    void UpdateChunks()
    {
        HashSet<Vector2Int> requiredChunks = new();

        for (int x = -renderDistance;
             x <= renderDistance; x++)
        {
            for (int y = -renderDistance;
                 y <= renderDistance; y++)
            {
                Vector2Int chunk = currentChunk
                    + new Vector2Int(x, y);

                requiredChunks.Add(chunk);

                if (!loadedChunks.Contains(chunk))
                {
                    GenerateChunk(chunk);
                }
            }
        }

        foreach (Vector2Int chunk in loadedChunks)
        {
            if (!requiredChunks.Contains(chunk))
            {
                RemoveChunk(chunk);
            }
        }

        loadedChunks = requiredChunks;
    }

    BoundsInt GetChunkBounds(Vector2Int chunk)
    {
        return new BoundsInt(
            chunk.x * chunkSize,
            chunk.y * chunkSize,
            0,
            chunkSize,
            chunkSize,
            1
        );
    }

    void GenerateChunk(Vector2Int chunk)
    {
        BoundsInt bounds = GetChunkBounds(chunk);

        TileBase[] tiles = new TileBase[
            chunkSize * chunkSize
        ];

        for (int i = 0; i < tiles.Length; i++)
        {
            tiles[i] = grassTile;
        }

        groundTilemap.SetTilesBlock(bounds, tiles);

        GenerateEnvironment(chunk);
    }

    void GenerateEnvironment(Vector2Int chunk)
    {
        List<GameObject> objects = new();

        chunkObjects[chunk] = objects;

        if (spawnGroups == null ||
            spawnGroups.Length == 0)
        {
            return;
        }

        List<SpawnedPosition> occupiedPositions = new();

        for (int i = 0; i < spawnGroups.Length; i++)
        {
            EnvironmentSpawnGroup group = spawnGroups[i];

            if (group == null ||
                group.prefabs == null ||
                group.prefabs.Length == 0)
            {
                continue;
            }

            int groupSeed;

            unchecked
            {
                groupSeed = GetChunkSeed(chunk) * 397 ^ i;
            }

            System.Random random = new(groupSeed);

            if (random.NextDouble() >= group.spawnChance)
            {
                continue;
            }

            GenerateGroup(
                chunk,
                group,
                random,
                objects,
                occupiedPositions
            );
        }
    }

    void GenerateGroup(
    Vector2Int chunk,
    EnvironmentSpawnGroup group,
    System.Random random,
    List<GameObject> objects,
    List<SpawnedPosition> occupiedPositions)
    {
        int minimum = Mathf.Max(0, group.minPerChunk);

        int maximum = Mathf.Max(
            minimum,
            group.maxPerChunk
        );

        int targetCount = random.Next(
            minimum,
            maximum + 1
        );

        int spawnedCount = 0;
        int attempts = 0;
        int maxAttempts = targetCount * 20;

        float footprintRadius = Mathf.Max(
            0f,
            group.footprintRadius
        );

        float borderMargin = Mathf.Max(
            footprintRadius,
            group.minDistance
        );

        while (spawnedCount < targetCount &&
               attempts < maxAttempts)
        {
            attempts++;

            int localX = random.Next(0, chunkSize);
            int localY = random.Next(0, chunkSize);

            Vector3Int cell = new Vector3Int(
                chunk.x * chunkSize + localX,
                chunk.y * chunkSize + localY,
                0
            );

            Vector3 position =
                groundTilemap.GetCellCenterWorld(cell);

            // Evita sobreposição entre chunks.
            if (!IsInsideChunk(
                chunk,
                position,
                borderMargin))
            {
                continue;
            }

            // Protege a área inicial do jogador.
            if (group.respectSafeZone &&
                Vector2.Distance(
                    position,
                    initialPlayerPosition
                ) < safeSpawnRadius + footprintRadius)
            {
                continue;
            }

            // Verifica o espaço disponível.
            if (!IsPositionAvailable(
                position,
                group.minDistance,
                footprintRadius,
                occupiedPositions))
            {
                continue;
            }

            GameObject prefab = group.prefabs[
                random.Next(group.prefabs.Length)
            ];

            if (prefab == null)
                continue;

            GameObject instance = Instantiate(
                prefab,
                position,
                Quaternion.identity,
                worldObjects
            );

            objects.Add(instance);

            occupiedPositions.Add(
                new SpawnedPosition(
                    position,
                    group.minDistance,
                    footprintRadius
                )
            );

            spawnedCount++;
        }
    }

    bool IsPositionAvailable(
    Vector2 position,
    float minDistance,
    float footprintRadius,
    List<SpawnedPosition> occupiedPositions)
    {
        foreach (SpawnedPosition occupied
                 in occupiedPositions)
        {
            float requiredDistance = Mathf.Max(
                minDistance,
                occupied.minDistance,
                footprintRadius + occupied.footprintRadius
            );

            if (Vector2.Distance(
                position,
                occupied.position
            ) < requiredDistance)
            {
                return false;
            }
        }

        return true;
    }

    bool IsInsideChunk(
    Vector2Int chunk,
    Vector3 position,
    float margin)
    {
        Vector3 start = groundTilemap.CellToWorld(
            new Vector3Int(
                chunk.x * chunkSize,
                chunk.y * chunkSize,
                0
            )
        );

        Vector3 end = groundTilemap.CellToWorld(
            new Vector3Int(
                (chunk.x + 1) * chunkSize,
                (chunk.y + 1) * chunkSize,
                0
            )
        );

        return position.x >= start.x + margin &&
               position.x <= end.x - margin &&
               position.y >= start.y + margin &&
               position.y <= end.y - margin;
    }

    public bool IsPositionLoaded(Vector3 position)
    {
        Vector3Int cell = groundTilemap.WorldToCell(position);

        Vector2Int chunk = new Vector2Int(
            Mathf.FloorToInt((float)cell.x / chunkSize),
            Mathf.FloorToInt((float)cell.y / chunkSize)
        );

        return loadedChunks.Contains(chunk);
    }

    int GetChunkSeed(Vector2Int chunk)
    {
        unchecked
        {
            int hash = worldSeed;

            hash = hash * 397 ^ chunk.x;
            hash = hash * 397 ^ chunk.y;

            return hash;
        }
    }

    void RemoveChunk(Vector2Int chunk)
    {
        BoundsInt bounds = GetChunkBounds(chunk);

        TileBase[] emptyTiles = new TileBase[
            chunkSize * chunkSize
        ];

        groundTilemap.SetTilesBlock(
            bounds,
            emptyTiles
        );

        if (chunkObjects.TryGetValue(
            chunk,
            out List<GameObject> objects))
        {
            foreach (GameObject obj in objects)
            {
                if (obj != null)
                {
                    Destroy(obj);
                }
            }

            chunkObjects.Remove(chunk);
        }
    }
}