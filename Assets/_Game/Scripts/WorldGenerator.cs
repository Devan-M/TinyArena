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

    [Header("Dynamic Drop Settings")]
    [SerializeField] private LayerMask dropObstacleLayers;

    [SerializeField, Min(0.05f)]
    private float dropClearanceRadius = 0.35f;

    [SerializeField, Min(0.1f)]
    private float dropSearchStep = 0.25f;

    [SerializeField, Min(1)]
    private int dropSearchRings = 12;

    [SerializeField, Min(4)]
    private int dropSearchDirections = 16;


    private HashSet<Vector2Int> loadedChunks = new();

    private readonly WorldResourceState resourceState = new();

    private readonly Dictionary<int, GameObject>
        activeDynamicDrops = new();

    private readonly HashSet<int>
        pendingDynamicDrops = new();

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

        UpdatePendingDynamicDrops();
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

        RestoreDynamicDrops(chunk);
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

            bool isPickup =
                prefab.GetComponent<ResourcePickup>() != null;

            bool wasCollected =
                isPickup && resourceState.IsPickupCollected(cell);

            if (!wasCollected)
            {
                GameObject instance = Instantiate(
                    prefab,
                    position,
                    Quaternion.identity,
                    worldObjects
                );

                objects.Add(instance);

                ResourcePickup pickup =
                    instance.GetComponent<ResourcePickup>();

                if (pickup != null)
                {
                    pickup.InitializePersistence(
                        resourceState,
                        cell
                    );
                }


                ResourceNode resourceNode =
                    instance.GetComponent<ResourceNode>();

                if (resourceNode != null)
                {
                    resourceNode.InitializePersistence(
                        resourceState,
                        cell
                    );

                    ResourceNodeVisual resourceVisual =
                        instance.GetComponent<ResourceNodeVisual>();

                    if (resourceVisual != null)
                    {
                        resourceVisual.RestoreVisualState();
                    }
                }

            }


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


    private Vector2Int GetPositionChunk(Vector3 position)
    {
        Vector3Int cell = groundTilemap.WorldToCell(position);

        return new Vector2Int(
            Mathf.FloorToInt((float)cell.x / chunkSize),
            Mathf.FloorToInt((float)cell.y / chunkSize)
        );
    }


    private bool IsDropPositionFree(Vector3 position)
    {
        if (!IsPositionLoaded(position))
            return false;

        Collider2D obstacle = Physics2D.OverlapCircle(
            position,
            dropClearanceRadius,
            dropObstacleLayers
        );

        return obstacle == null;
    }

    private bool TryFindSafeDropPosition(
        Vector3 desiredPosition,
        out Vector3 safePosition)
    {
        if (IsDropPositionFree(desiredPosition))
        {
            safePosition = desiredPosition;
            return true;
        }

        for (int ring = 1; ring <= dropSearchRings; ring++)
        {
            float radius = ring * dropSearchStep;

            for (int i = 0; i < dropSearchDirections; i++)
            {
                float angle =
                    (360f / dropSearchDirections) * i
                    * Mathf.Deg2Rad;

                Vector3 offset = new Vector3(
                    Mathf.Cos(angle) * radius,
                    Mathf.Sin(angle) * radius,
                    0f
                );

                Vector3 candidate =
                    desiredPosition + offset;

                if (IsDropPositionFree(candidate))
                {
                    safePosition = candidate;
                    return true;
                }
            }
        }

        safePosition = desiredPosition;
        return false;
    }


    public void RegisterDynamicDrop(
        GameObject prefab,
        Vector3 position,
        float delay = 0f)
    {
        if (prefab == null)
            return;

        if (prefab.GetComponent<ResourcePickup>() == null)
        {
            Debug.LogWarning(
                $"Invalid pickup prefab: {prefab.name}"
            );

            return;
        }

        Physics2D.SyncTransforms();

        Vector3 finalPosition = position;

        if (TryFindSafeDropPosition(
            position,
            out Vector3 safePosition))
        {
            finalPosition = safePosition;
        }
        else
        {
            // Preserva o recurso caso nenhuma posição
            // alternativa seja encontrada.
            Debug.LogWarning(
                $"No safe drop position found: {prefab.name}"
            );
        }

        Vector2Int chunk = GetPositionChunk(finalPosition);

        DynamicResourceDrop drop = resourceState.RegisterDrop(
            prefab,
            finalPosition,
            chunk,
            Time.time + Mathf.Max(0f, delay)
        );

        if (delay > 0f)
        {
            pendingDynamicDrops.Add(drop.Id);
        }
        else
        {
            TrySpawnDynamicDrop(drop);
        }
    }


    private void TrySpawnDynamicDrop(
        DynamicResourceDrop drop)
    {
        if (!chunkObjects.ContainsKey(drop.Chunk))
            return;

        if (activeDynamicDrops.ContainsKey(drop.Id))
            return;

        if (Time.time < drop.SpawnTime)
        {
            pendingDynamicDrops.Add(drop.Id);
            return;
        }

        GameObject instance = Instantiate(
            drop.Prefab,
            drop.Position,
            Quaternion.identity,
            worldObjects
        );

        ResourcePickup pickup =
            instance.GetComponent<ResourcePickup>();

        pickup.InitializeDynamicPersistence(
            this,
            drop.Id
        );

        activeDynamicDrops.Add(drop.Id, instance);
    }

    private void RestoreDynamicDrops(Vector2Int chunk)
    {
        List<DynamicResourceDrop> drops =
            resourceState.GetDropsForChunk(chunk);

        foreach (DynamicResourceDrop drop in drops)
        {
            TrySpawnDynamicDrop(drop);
        }
    }

    private void UnloadDynamicDrops(Vector2Int chunk)
    {
        List<DynamicResourceDrop> drops =
            resourceState.GetDropsForChunk(chunk);

        foreach (DynamicResourceDrop drop in drops)
        {
            if (activeDynamicDrops.TryGetValue(
                drop.Id,
                out GameObject instance))
            {
                activeDynamicDrops.Remove(drop.Id);

                if (instance != null)
                {
                    instance.SetActive(false);
                    Destroy(instance);
                }
            }
        }
    }

    private void UpdatePendingDynamicDrops()
    {
        if (pendingDynamicDrops.Count == 0)
            return;

        List<int> completed = new();

        foreach (int id in pendingDynamicDrops)
        {
            if (!resourceState.TryGetDrop(
                id,
                out DynamicResourceDrop drop))
            {
                completed.Add(id);
                continue;
            }

            if (Time.time < drop.SpawnTime)
                continue;

            TrySpawnDynamicDrop(drop);

            completed.Add(id);
        }

        foreach (int id in completed)
        {
            pendingDynamicDrops.Remove(id);
        }
    }

    public bool CollectDynamicDrop(int id)
    {
        if (!resourceState.RemoveDrop(id))
            return false;

        activeDynamicDrops.Remove(id);
        pendingDynamicDrops.Remove(id);

        return true;
    }



    void RemoveChunk(Vector2Int chunk)
    {
        UnloadDynamicDrops(chunk);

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