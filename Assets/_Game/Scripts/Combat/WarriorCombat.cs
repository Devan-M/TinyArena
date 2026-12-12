
using UnityEngine;
using System.Collections.Generic;

public class WarriorCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRadius = 0.6f;
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private float attackCooldown = 0.8f;
    [SerializeField] private LayerMask targetLayers;

    [Header("Obstacle Settings")]
    [SerializeField] private LayerMask obstacleLayers;

    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Health health;
    private Collider2D bodyCollider;
    private float nextAttackTime;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = GetComponent<Health>();
        bodyCollider = GetComponent<Collider2D>();
    }

    public void TryAttack()
    {
        if (health.IsDead || Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        anim.SetTrigger("Attack");
    }

    public void DealDamage()
    {
        if (health.IsDead)
            return;

        Vector3 localPosition = attackPoint.localPosition;

        localPosition.x = Mathf.Abs(localPosition.x) *
            (spriteRenderer.flipX ? -1 : 1);

        attackPoint.localPosition = localPosition;

        Collider2D[] targets = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRadius,
            targetLayers
        );

        HashSet<Health> damagedTargets = new HashSet<Health>();

        foreach (Collider2D target in targets)
        {
            Health targetHealth = target.GetComponentInParent<Health>();

            if (targetHealth == null ||
                targetHealth == health ||
                targetHealth.IsDead)
            {
                continue;
            }

            if (!HasClearAttackPath(target))
                continue;

            if (damagedTargets.Add(targetHealth))
            {
                targetHealth.TakeDamage(attackDamage);
            }
        }
    }

    private bool HasClearAttackPath(Collider2D target)
    {
        Vector2 origin = bodyCollider != null
            ? (Vector2)bodyCollider.bounds.center
            : (Vector2)transform.position;

        Vector2 destination = target.bounds.center;

        RaycastHit2D hit = Physics2D.Linecast(
            origin,
            destination,
            obstacleLayers
        );

        bool isClear = hit.collider == null;

        Debug.DrawLine(
            origin,
            destination,
            isClear ? Color.green : Color.red,
            0.5f
        );

        return isClear;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
