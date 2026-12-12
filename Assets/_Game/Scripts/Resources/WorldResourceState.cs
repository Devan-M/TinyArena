
using System.Collections.Generic;
using UnityEngine;

public class WorldResourceState
{
    private readonly HashSet<Vector3Int> collectedPickups = new();

    private readonly Dictionary<Vector3Int, int> nodeHealth = new();

    private readonly Dictionary<int, DynamicResourceDrop>
        dynamicDrops = new();

    private readonly Dictionary<Vector2Int, HashSet<int>>
        dropsByChunk = new();

    private int nextDropId = 1;

    // Natural pickups

    public bool IsPickupCollected(Vector3Int cell)
    {
        return collectedPickups.Contains(cell);
    }

    public void MarkPickupCollected(Vector3Int cell)
    {
        collectedPickups.Add(cell);
    }

    // Resource nodes

    public void SaveNodeHealth(Vector3Int cell, int health)
    {
        nodeHealth[cell] = Mathf.Max(0, health);
    }

    public int GetNodeHealth(
        Vector3Int cell,
        int defaultHealth)
    {
        return nodeHealth.TryGetValue(cell, out int health)
            ? health
            : defaultHealth;
    }

    public bool IsNodeDepleted(Vector3Int cell)
    {
        return nodeHealth.TryGetValue(cell, out int health)
            && health <= 0;
    }

    // Dynamic drops

    public DynamicResourceDrop RegisterDrop(
        GameObject prefab,
        Vector3 position,
        Vector2Int chunk,
        float spawnTime)
    {
        int id = nextDropId++;

        DynamicResourceDrop drop = new(
            id,
            prefab,
            position,
            chunk,
            spawnTime
        );

        dynamicDrops.Add(id, drop);

        if (!dropsByChunk.TryGetValue(
            chunk,
            out HashSet<int> ids))
        {
            ids = new HashSet<int>();
            dropsByChunk.Add(chunk, ids);
        }

        ids.Add(id);

        return drop;
    }

    public bool TryGetDrop(
        int id,
        out DynamicResourceDrop drop)
    {
        return dynamicDrops.TryGetValue(id, out drop);
    }

    public List<DynamicResourceDrop> GetDropsForChunk(
        Vector2Int chunk)
    {
        List<DynamicResourceDrop> result = new();

        if (!dropsByChunk.TryGetValue(
            chunk,
            out HashSet<int> ids))
        {
            return result;
        }

        foreach (int id in ids)
        {
            if (dynamicDrops.TryGetValue(
                id,
                out DynamicResourceDrop drop))
            {
                result.Add(drop);
            }
        }

        return result;
    }

    public bool RemoveDrop(int id)
    {
        if (!dynamicDrops.TryGetValue(
            id,
            out DynamicResourceDrop drop))
        {
            return false;
        }

        dynamicDrops.Remove(id);

        if (dropsByChunk.TryGetValue(
            drop.Chunk,
            out HashSet<int> ids))
        {
            ids.Remove(id);

            if (ids.Count == 0)
            {
                dropsByChunk.Remove(drop.Chunk);
            }
        }

        return true;
    }

    public void Clear()
    {
        collectedPickups.Clear();
        nodeHealth.Clear();

        dynamicDrops.Clear();
        dropsByChunk.Clear();

        nextDropId = 1;
    }
}
