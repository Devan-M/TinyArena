
using UnityEngine;

[RequireComponent(typeof(ResourceNode))]
public class ResourceDrop : MonoBehaviour
{
    [Header("Drop Settings")]
    [SerializeField] private GameObject pickupPrefab;

    [SerializeField, Min(0.1f)]
    private float dropRadius = 0.8f;

    [SerializeField]
    private Vector2 dropOffset = Vector2.zero;

    [SerializeField, Min(0f)]
    private float dropInterval = 0.15f;

    private ResourceNode resourceNode;
    private WorldGenerator worldGenerator;

    private void Awake()
    {
        resourceNode = GetComponent<ResourceNode>();

        worldGenerator =
            FindFirstObjectByType<WorldGenerator>();
    }

    private void OnEnable()
    {
        resourceNode.OnDepleted += HandleDepleted;
    }

    private void OnDisable()
    {
        resourceNode.OnDepleted -= HandleDepleted;
    }

    private void HandleDepleted(ResourceNode node)
    {
        if (pickupPrefab == null)
        {
            Debug.LogWarning(
                $"Pickup prefab not configured: {gameObject.name}"
            );

            return;
        }

        if (worldGenerator == null)
        {
            Debug.LogError("WorldGenerator not found.");
            return;
        }

        DropResources(node.ResourceAmount);
    }

    private void DropResources(int amount)
    {
        if (amount <= 0)
            return;

        Vector2 center =
            (Vector2)transform.position + dropOffset;

        float angleStep = 360f / amount;
        float initialAngle = Random.Range(0f, 360f);

        for (int i = 0; i < amount; i++)
        {
            float angle =
                (initialAngle + angleStep * i)
                * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            );

            Vector2 dropPosition =
                center + direction * dropRadius;

            worldGenerator.RegisterDynamicDrop(
                pickupPrefab,
                dropPosition,
                i * dropInterval
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector2 center =
            (Vector2)transform.position + dropOffset;

        Gizmos.DrawWireSphere(center, dropRadius);
    }
}
