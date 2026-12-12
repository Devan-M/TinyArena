
using UnityEngine;

[RequireComponent(typeof(ResourceNode))]
public class ResourceNodeVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Collider2D[] obstacleColliders;

    [Header("Animation Settings")]
    [SerializeField] private string hitTrigger = "Hit";
    [SerializeField] private string depletedTrigger = "Chop";
    [SerializeField] private string depletedState = "Tree_Chopped";

    [Header("Collision Settings")]
    [SerializeField] private bool disableCollidersOnDepleted = false;

    private ResourceNode resourceNode;

    private void Awake()
    {
        resourceNode = GetComponent<ResourceNode>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void OnEnable()
    {
        resourceNode.OnHit += HandleHit;
        resourceNode.OnDepleted += HandleDepleted;
    }

    private void OnDisable()
    {
        resourceNode.OnHit -= HandleHit;
        resourceNode.OnDepleted -= HandleDepleted;
    }

    public void RestoreVisualState()
    {
        if (!resourceNode.IsDepleted)
            return;

        if (animator != null)
        {
            animator.ResetTrigger(hitTrigger);
            animator.ResetTrigger(depletedTrigger);

            animator.Play(depletedState, 0, 1f);
            animator.Update(0f);
        }

        ApplyDepletedCollision();
    }

    private void HandleHit(ResourceNode node)
    {
        if (animator != null)
        {
            animator.SetTrigger(hitTrigger);
        }
    }

    private void HandleDepleted(ResourceNode node)
    {
        if (animator != null)
        {
            animator.ResetTrigger(hitTrigger);
            animator.SetTrigger(depletedTrigger);
        }

        ApplyDepletedCollision();
    }

    private void ApplyDepletedCollision()
    {
        if (!disableCollidersOnDepleted ||
            obstacleColliders == null)
        {
            return;
        }

        foreach (Collider2D obstacle in obstacleColliders)
        {
            if (obstacle != null)
            {
                obstacle.enabled = false;
            }
        }
    }
}
