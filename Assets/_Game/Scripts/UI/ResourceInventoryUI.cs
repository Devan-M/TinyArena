using UnityEngine;
using TMPro;

public class ResourceInventoryUI : MonoBehaviour
{
    [Header("Player Reference")]
    [SerializeField] private ResourceInventory playerInventory;

    [Header("Resource Counters")]
    [SerializeField] private TMP_Text woodText;
    [SerializeField] private TMP_Text goldText;

    private void OnEnable()
    {
        if (playerInventory != null)
        {
            playerInventory.OnResourceChanged += UpdateResource;
            RefreshInventory();
        }
    }

    private void Start()
    {
        RefreshInventory();
    }

    private void OnDisable()
    {
        if (playerInventory != null)
        {
            playerInventory.OnResourceChanged -= UpdateResource;
        }
    }

    private void RefreshInventory()
    {
        if (playerInventory == null)
            return;

        UpdateResource(
            ResourceType.Wood,
            playerInventory.GetAmount(ResourceType.Wood)
        );

        UpdateResource(
            ResourceType.Gold,
            playerInventory.GetAmount(ResourceType.Gold)
        );
    }

    private void UpdateResource(ResourceType type, int amount)
    {
        switch (type)
        {
            case ResourceType.Wood:
                if (woodText != null)
                    woodText.text = amount.ToString();
                break;

            case ResourceType.Gold:
                if (goldText != null)
                    goldText.text = amount.ToString();
                break;
        }
    }
}