
using UnityEngine;

public class DynamicResourceDrop
{
    public int Id { get; }
    public GameObject Prefab { get; }
    public Vector3 Position { get; }
    public Vector2Int Chunk { get; }
    public float SpawnTime { get; }

    public DynamicResourceDrop(
        int id,
        GameObject prefab,
        Vector3 position,
        Vector2Int chunk,
        float spawnTime)
    {
        Id = id;
        Prefab = prefab;
        Position = position;
        Chunk = chunk;
        SpawnTime = spawnTime;
    }
}
