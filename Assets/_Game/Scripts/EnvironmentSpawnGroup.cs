using UnityEngine;

[System.Serializable]
public class EnvironmentSpawnGroup
{
    public string groupName;

    public GameObject[] prefabs;

    [Min(0)]
    public int minPerChunk = 1;

    [Min(0)]
    public int maxPerChunk = 5;

    [Min(0)]
    public float minDistance = 2f;

    [Min(0)]
    [Tooltip("Raio da área reservada pelo objeto na geração procedural.")]
    public float footprintRadius = 0.3f;

    [Range(0f, 1f)]
    public float spawnChance = 1f;

    public bool respectSafeZone = true;
}