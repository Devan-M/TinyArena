using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float attackDistance = 0.9f;

    [Header("Obstacle Avoidance")]
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private float obstacleDetectionDistance = 1f;
    [SerializeField] private float obstacleClearance = 0.05f;

    [Header("Persistent Avoidance")]
    [SerializeField] private float directPathCheckDistance = 6f;
    [SerializeField] private float avoidanceExitDelay = 0.3f;

    [Header("Enemy Separation")]
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private float separationRadius = 1.2f;
    [SerializeField] private float separationWeight = 1.5f;
    [SerializeField] private float separationSmoothTime = 0.2f;

    [Header("Visual Orientation")]
    [SerializeField] private float facingThreshold = 0.2f;
    [SerializeField] private float facingChangeCooldown = 0.15f;

    [Header("Stuck Recovery")]
    [SerializeField] private float stuckCheckInterval = 1f;
    [SerializeField] private float stuckMinDistance = 0.2f;
    [SerializeField] private float recoveryDuration = 0.8f;

    private Transform target;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private CapsuleCollider2D capsuleCollider;
    private WarriorCombat combat;
    private Health health;

    private float speedMultiplier = 1f;

    public float CurrentMoveSpeed =>
        moveSpeed * speedMultiplier;

    private float nextFacingChangeTime;

    private int avoidanceSide;

    private bool isAvoidingObstacle;
    private float clearPathTimer;

    private Vector2 smoothedSeparation;
    private Vector2 separationVelocity;

    private static readonly float[] avoidanceAngles =
    {
        30f, 45f, 60f, 90f, 120f, 150f, 180f
    };
    private Vector2 lastStuckCheckPosition;
    private float stuckCheckTimer;
    private float recoveryTimer;
    private Vector2 recoveryDirection;

    private readonly Collider2D[] nearbyEnemies =
    new Collider2D[32];

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        combat = GetComponent<WarriorCombat>();
        health = GetComponent<Health>();
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = Mathf.Max(0f, multiplier);
    }

    private void Start()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
            target = player.transform;

        ResetStuckCheck();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
        {
            StopMovement();
            return;
        }

        if (target == null || health.IsDead)
        {
            StopMovement();
            return;
        }

        Vector2 direction =
            (Vector2)target.position - rb.position;

        float distance = direction.magnitude;

        Vector2 desiredDirection = direction.normalized;

        // Ataca somente se estiver ao alcance
        // e não houver obstáculos entre os personagens.
        if (distance <= attackDistance &&
    HasClearAttackPath())
        {
            recoveryTimer = 0f;
            ResetStuckCheck();

            UpdateFacing(desiredDirection, true);
            StopMovement();
            combat.TryAttack();
            return;
        }

        // Continua uma recuperação em andamento.
        if (TryRecover())
            return;

        // Verifica se o inimigo está preso.
        if (CheckIfStuck())
        {
            StartRecovery(desiredDirection);

            if (TryRecover())
                return;
        }

        Vector2 movementDirection =
            GetMovementDirection(desiredDirection);

        // Aplica a separação entre inimigos sem comprometer
        // o desvio persistente de obstáculos.
        if (!isAvoidingObstacle &&
            movementDirection != Vector2.zero)
        {
            Vector2 separation = CalculateSeparation();

            smoothedSeparation = Vector2.SmoothDamp(
                smoothedSeparation,
                separation,
                ref separationVelocity,
                separationSmoothTime,
                Mathf.Infinity,
                Time.fixedDeltaTime
            );

            Vector2 adjustedDirection =
    (movementDirection +
    smoothedSeparation * separationWeight).normalized;

            if (adjustedDirection != Vector2.zero &&
                IsDirectionClear(adjustedDirection))
            {
                movementDirection = adjustedDirection;
            }
        }

        if (movementDirection == Vector2.zero)
        {
            StopMovement();
            return;
        }

        UpdateFacing(movementDirection);

        rb.linearVelocity =
    movementDirection * CurrentMoveSpeed;

        anim.SetBool("IsMoving", true);
    }

    private Vector2 GetMovementDirection(Vector2 desiredDirection)
    {
        if (desiredDirection == Vector2.zero)
            return Vector2.zero;

        float checkDistance = Mathf.Min(
            Vector2.Distance(rb.position, target.position),
            directPathCheckDistance
        );

        bool directPathClear = IsDirectionClear(
            desiredDirection,
            checkDistance
        );

        // Inicia o desvio quando encontra um obstáculo.
        if (!isAvoidingObstacle)
        {
            if (IsDirectionClear(desiredDirection))
                return desiredDirection;

            isAvoidingObstacle = true;
            clearPathTimer = 0f;
            avoidanceSide = 0;
        }

        // Só encerra o desvio após confirmar o caminho livre.
        if (directPathClear)
        {
            clearPathTimer += Time.fixedDeltaTime;

            if (clearPathTimer >= avoidanceExitDelay)
            {
                isAvoidingObstacle = false;
                avoidanceSide = 0;
                clearPathTimer = 0f;

                return desiredDirection;
            }
        }
        else
        {
            clearPathTimer = 0f;
        }

        // Mantém o lado escolhido durante o contorno.
        if (avoidanceSide != 0)
        {
            Vector2 direction = FindDirectionOnSide(
                desiredDirection,
                avoidanceSide
            );

            if (direction != Vector2.zero)
                return direction;

            return Vector2.zero;
        }

        // Escolhe o lado inicial do desvio.
        foreach (float angle in avoidanceAngles)
        {
            Vector2 leftDirection =
                RotateDirection(desiredDirection, angle);

            Vector2 rightDirection =
                RotateDirection(desiredDirection, -angle);

            bool leftClear = IsDirectionClear(leftDirection);
            bool rightClear = IsDirectionClear(rightDirection);

            if (leftClear && rightClear)
            {
                avoidanceSide = Random.value < 0.5f ? 1 : -1;

                return avoidanceSide == 1
                    ? leftDirection
                    : rightDirection;
            }

            if (leftClear)
            {
                avoidanceSide = 1;
                return leftDirection;
            }

            if (rightClear)
            {
                avoidanceSide = -1;
                return rightDirection;
            }
        }

        return Vector2.zero;
    }

    private Vector2 FindDirectionOnSide(
        Vector2 direction,
        int side)
    {
        foreach (float angle in avoidanceAngles)
        {
            Vector2 alternative =
                RotateDirection(direction, angle * side);

            if (IsDirectionClear(alternative))
                return alternative;
        }

        return Vector2.zero;
    }

    private bool IsDirectionClear(
    Vector2 direction,
    float distance = -1f)
    {
        if (direction == Vector2.zero)
            return false;

        Vector2 origin = transform.TransformPoint(
            capsuleCollider.offset
        );

        Vector2 scale = new Vector2(
            Mathf.Abs(transform.lossyScale.x),
            Mathf.Abs(transform.lossyScale.y)
        );

        Vector2 size = Vector2.Scale(
            capsuleCollider.size,
            scale
        );

        size += Vector2.one *
            obstacleClearance * 2f;

        RaycastHit2D hit = Physics2D.CapsuleCast(
            origin,
            size,
            capsuleCollider.direction,
            transform.eulerAngles.z,
            direction,
            distance > 0f ? distance : obstacleDetectionDistance,
            obstacleLayers
        );

        return hit.collider == null;
    }

    private bool HasClearAttackPath()
    {
        Vector2 origin = transform.TransformPoint(
            capsuleCollider.offset
        );

        RaycastHit2D hit = Physics2D.Linecast(
            origin,
            target.position,
            obstacleLayers
        );

        return hit.collider == null;
    }

    private Vector2 RotateDirection(
        Vector2 direction,
        float angle)
    {
        return (Vector2)(
            Quaternion.Euler(0f, 0f, angle) *
            (Vector3)direction
        );
    }

    private void UpdateFacing(
    Vector2 direction,
    bool force = false)
    {
        float threshold = force ? 0.01f : facingThreshold;

        if (Mathf.Abs(direction.x) < threshold)
            return;

        bool shouldFlip = direction.x < 0f;

        if (spriteRenderer.flipX == shouldFlip)
            return;

        if (!force && Time.time < nextFacingChangeTime)
            return;

        spriteRenderer.flipX = shouldFlip;

        nextFacingChangeTime =
            Time.time + facingChangeCooldown;
    }

    private bool CheckIfStuck()
    {
        stuckCheckTimer += Time.fixedDeltaTime;

        if (stuckCheckTimer < stuckCheckInterval)
            return false;

        float distance = Vector2.Distance(
            rb.position,
            lastStuckCheckPosition
        );

        lastStuckCheckPosition = rb.position;
        stuckCheckTimer = 0f;

        return distance < stuckMinDistance;
    }

    private void ResetStuckCheck()
    {
        lastStuckCheckPosition = rb.position;
        stuckCheckTimer = 0f;
    }

    private void StartRecovery(Vector2 desiredDirection)
    {
        // Tenta contornar pelo lado oposto.
        avoidanceSide = avoidanceSide == 0
            ? (Random.value < 0.5f ? 1 : -1)
            : -avoidanceSide;

        isAvoidingObstacle = true;
        clearPathTimer = 0f;

        recoveryDirection = FindDirectionOnSide(
            desiredDirection,
            avoidanceSide
        );

        // Caso não encontre passagem, tenta recuar.
        if (recoveryDirection == Vector2.zero)
        {
            Vector2 backwardDirection = -desiredDirection;

            if (IsDirectionClear(backwardDirection))
                recoveryDirection = backwardDirection;
        }

        recoveryTimer = recoveryDirection != Vector2.zero
            ? recoveryDuration
            : 0f;

        ResetStuckCheck();
    }

    private bool TryRecover()
    {
        if (recoveryTimer <= 0f)
            return false;

        recoveryTimer -= Time.fixedDeltaTime;

        if (!IsDirectionClear(recoveryDirection))
        {
            recoveryTimer = 0f;
            ResetStuckCheck();
            return false;
        }

        UpdateFacing(recoveryDirection);

        rb.linearVelocity =
    recoveryDirection * CurrentMoveSpeed;

        anim.SetBool("IsMoving", true);

        if (recoveryTimer <= 0f)
            ResetStuckCheck();

        return true;
    }

    private void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
        anim.SetBool("IsMoving", false);
    }

    private Vector2 CalculateSeparation()
    {
        Vector2 position = transform.TransformPoint(
            capsuleCollider.offset
        );

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(enemyLayers);
        filter.useTriggers = false;

        int count = Physics2D.OverlapCircle(
            position,
            separationRadius,
            filter,
            nearbyEnemies
        );

        Vector2 separation = Vector2.zero;
        int neighborCount = 0;

        for (int i = 0; i < count; i++)
        {
            Collider2D other = nearbyEnemies[i];

            if (other == null ||
                other.attachedRigidbody == rb)
                continue;

            Vector2 difference =
                position - (Vector2)other.bounds.center;

            float distance = difference.magnitude;

            if (distance <= 0.001f ||
                distance >= separationRadius)
                continue;

            float strength =
                1f - (distance / separationRadius);

            separation += difference.normalized * strength;

            neighborCount++;
        }

        if (neighborCount > 0)
            separation /= neighborCount;

        return separation;
    }
}