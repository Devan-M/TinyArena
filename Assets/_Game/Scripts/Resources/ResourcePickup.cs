
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ResourcePickup : MonoBehaviour
{
    [Header("Resource Settings")]
    [SerializeField] private ResourceType resourceType;
    [SerializeField, Min(1)] private int amount = 1;

    private bool isCollected;

    // Natural pickup persistence
    private WorldResourceState worldState;
    private Vector3Int persistentCell;

    // Dynamic drop persistence
    private WorldGenerator worldGenerator;
    private int dynamicDropId;

    public void InitializePersistence(
        WorldResourceState state,
        Vector3Int cell)
    {
        worldState = state;
        persistentCell = cell;
    }

    public void InitializeDynamicPersistence(
        WorldGenerator generator,
        int dropId)
    {
        worldGenerator = generator;
        dynamicDropId = dropId;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance != null &&
    !GameManager.Instance.IsPlaying)
            return;

        if (isCollected)
            return;

        ResourceInventory inventory =
            other.GetComponentInParent<ResourceInventory>();

        if (inventory == null)
            return;

        Health health = inventory.GetComponent<Health>();

        if (health != null && health.IsDead)
            return;

        isCollected = true;

        if (worldGenerator != null)
        {
            if (!worldGenerator.CollectDynamicDrop(
                dynamicDropId))
            {
                Destroy(gameObject);
                return;
            }
        }
        else if (worldState != null)
        {
            worldState.MarkPickupCollected(
                persistentCell
            );
        }

        inventory.CollectResource(resourceType, amount);

        switch (resourceType)
        {
            case ResourceType.Wood:
                AudioManager.Instance?.PlayWoodPickup();
                break;

            case ResourceType.Gold:
                AudioManager.Instance?.PlayGoldPickup();
                break;
        }

        Destroy(gameObject);
    }
}
