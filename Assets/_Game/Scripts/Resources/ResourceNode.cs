
using UnityEngine;
using System;

public class ResourceNode : MonoBehaviour
{
    [Header("Resource Settings")]
    [SerializeField] private ResourceType resourceType = ResourceType.Wood;
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField, Min(1)] private int resourceAmount = 3;

    private int currentHealth;
    private bool isDepleted;

    private WorldResourceState worldState;
    private Vector3Int persistentCell;

    public ResourceType Type => resourceType;
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public int ResourceAmount => resourceAmount;
    public bool IsDepleted => isDepleted;

    public event Action<ResourceNode> OnHit;
    public event Action<ResourceNode> OnDepleted;

    private void Awake()
    {
        currentHealth = maxHealth;
        isDepleted = false;
    }

    public void InitializePersistence(
        WorldResourceState state,
        Vector3Int cell)
    {
        worldState = state;
        persistentCell = cell;

        currentHealth = Mathf.Clamp(
            worldState.GetNodeHealth(cell, maxHealth),
            0,
            maxHealth
        );

        isDepleted = currentHealth <= 0;
    }

    public void TakeDamage(int damage)
    {
        if (isDepleted || damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        if (worldState != null)
        {
            worldState.SaveNodeHealth(
                persistentCell,
                currentHealth
            );
        }

        if (currentHealth == 0)
        {
            Deplete();
        }
        else
        {
            if (resourceType == ResourceType.Wood)
            {
                AudioManager.Instance?.PlayTreeHit();
            }

            OnHit?.Invoke(this);
        }
    }

    private void Deplete()
    {
        if (isDepleted)
            return;

        isDepleted = true;

        if (resourceType == ResourceType.Wood)
        {
            AudioManager.Instance?.PlayTreeDestroy();
        }

        OnDepleted?.Invoke(this);
    }
}
