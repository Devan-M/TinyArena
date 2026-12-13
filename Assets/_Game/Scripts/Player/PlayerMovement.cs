
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    [Header("Footstep Settings")]
    [SerializeField, Min(0.1f)]
    private float footstepInterval = 0.35f;

    private float footstepTimer;

    private Rigidbody2D rb;
    private Vector2 movement;

    private Animator anim;
    private SpriteRenderer spriteRenderer;

    private WarriorCombat combat;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        combat = GetComponent<WarriorCombat>();
    }

    private void Update()
    {
        if (GameManager.Instance != null &&
    !GameManager.Instance.IsPlaying)
        {
            movement = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("IsMoving", false);
            footstepTimer = 0f;
            return;
        }

        Keyboard keyboard = Keyboard.current;

        movement = Vector2.zero;

        if (keyboard == null)
            return;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            movement.y += 1;

        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            movement.y -= 1;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            movement.x -= 1;

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            movement.x += 1;

        movement = movement.normalized;

        anim.SetBool("IsMoving", movement.sqrMagnitude > 0);

        UpdateFootsteps();

        // Inverte o sprite conforme a direção horizontal.
        if (movement.x > 0)
            spriteRenderer.flipX = false;
        else if (movement.x < 0)
            spriteRenderer.flipX = true;

        // Aciona a animação de ataque.
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            combat.TryAttack();
        }
    }

    private void UpdateFootsteps()
    {
        bool isMoving =
            movement.sqrMagnitude > 0.01f &&
            rb.linearVelocity.sqrMagnitude > 0.1f;

        if (!isMoving)
        {
            footstepTimer = 0f;
            return;
        }

        footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0f)
        {
            AudioManager.Instance?.PlayFootstep();

            footstepTimer = footstepInterval;
        }
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movement * moveSpeed;
    }
}
