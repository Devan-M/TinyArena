
using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyResourceDrop : MonoBehaviour
{
    [Header("Wood Drop")]
    [SerializeField] private GameObject woodPickupPrefab;

    [SerializeField, Range(0f, 1f)]
    private float woodDropChance = 0.30f;

    [Header("Gold Drop")]
    [SerializeField] private GameObject goldPickupPrefab;

    [SerializeField, Range(0f, 1f)]
    private float goldDropChance = 0.10f;

    [Header("Drop Settings")]
    [SerializeField, Min(0f)]
    private float dropRadius = 0.5f;

    private Health health;
    private WorldGenerator worldGenerator;
    private bool hasDropped;

    private void Awake()
    {
        health = GetComponent<Health>();

        worldGenerator =
            FindFirstObjectByType<WorldGenerator>();
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        if (hasDropped)
            return;

        hasDropped = true;

        if (worldGenerator == null)
        {
            Debug.LogError("WorldGenerator not found.");
            return;
        }

        TryDrop(woodPickupPrefab, woodDropChance);
        TryDrop(goldPickupPrefab, goldDropChance);
    }

    private void TryDrop(GameObject prefab, float chance)
    {
        if (prefab == null || chance <= 0f)
            return;

        if (chance < 1f && Random.value >= chance)
            return;

        Vector2 offset =
            Random.insideUnitCircle * dropRadius;

        Vector3 dropPosition =
            transform.position + (Vector3)offset;

        worldGenerator.RegisterDynamicDrop(
            prefab,
            dropPosition
        );
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            dropRadius
        );
    }
}
