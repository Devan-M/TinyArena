
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float attackDistance = 0.9f;

    private Transform target;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private WarriorCombat combat;
    private Health health;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        combat = GetComponent<WarriorCombat>();
        health = GetComponent<Health>();
    }

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
            target = player.transform;
    }

    private void FixedUpdate()
    {
        if (target == null || health.IsDead)
        {
            StopMovement();
            return;
        }

        Vector2 direction = (Vector2)target.position - rb.position;
        float distance = direction.magnitude;

        if (direction.x > 0)
            spriteRenderer.flipX = false;
        else if (direction.x < 0)
            spriteRenderer.flipX = true;

        if (distance > attackDistance)
        {
            rb.linearVelocity = direction.normalized * moveSpeed;
            anim.SetBool("IsMoving", true);
        }
        else
        {
            StopMovement();
            combat.TryAttack();
        }
    }

    private void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
        anim.SetBool("IsMoving", false);
    }
}
