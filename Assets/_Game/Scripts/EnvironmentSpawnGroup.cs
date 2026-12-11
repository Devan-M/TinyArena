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

    [Range(0f, 1f)]
    public float spawnChance = 1f;

    public bool respectSafeZone = true;
}