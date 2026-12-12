
using UnityEngine;
using System;
using System.Collections.Generic;

public class ResourceInventory : MonoBehaviour
{
    private readonly Dictionary<ResourceType, int> resources = new();

    public event Action<ResourceType, int> OnResourceChanged;
    public event Action<ResourceType, int> OnResourceCollected;

    public int GetAmount(ResourceType type)
    {
        return resources.TryGetValue(type, out int amount)
            ? amount
            : 0;
    }

    public void AddResource(ResourceType type, int amount = 1)
    {
        if (amount <= 0)
            return;

        int newAmount = GetAmount(type) + amount;

        resources[type] = newAmount;

        OnResourceChanged?.Invoke(type, newAmount);

        Debug.Log($"Inventário | {type}: {newAmount}");
    }

    public void CollectResource(ResourceType type, int amount = 1)
    {
        if (amount <= 0)
            return;

        AddResource(type, amount);

        OnResourceCollected?.Invoke(type, amount);
    }

    public bool HasResource(ResourceType type, int amount)
    {
        return amount >= 0 && GetAmount(type) >= amount;
    }

    public bool RemoveResource(ResourceType type, int amount)
    {
        if (amount <= 0 || !HasResource(type, amount))
            return false;

        int newAmount = GetAmount(type) - amount;

        resources[type] = newAmount;

        OnResourceChanged?.Invoke(type, newAmount);

        return true;
    }
}
