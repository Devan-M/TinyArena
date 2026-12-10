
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

    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Health health;
    private float nextAttackTime;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = GetComponent<Health>();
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

            if (targetHealth != null &&
                targetHealth != health &&
                damagedTargets.Add(targetHealth))
            {
                targetHealth.TakeDamage(attackDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
