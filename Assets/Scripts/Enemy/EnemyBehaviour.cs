using UnityEngine;
using UnityEngine.Jobs;

public class EnemyBehaviour : MonoBehaviour
{
    public enum EnemyStates
    {
        Patroling,
        Chasing,
        Attacking,
    }

    [Header("Patroling")]
    public float patrolRange = 5f;
    public float patrolingSpeed = 2f;
    public float patrolingWaitTime = 1.5f;
    private Vector2 startPoint;
    private Vector2 targetPoint;
    private float waitTimer;
    private bool isWaiting;

    [Header("Chasing")]
    public float chasingSpeed = 3f;
    public float detectionRange = 10f;
    public float lostPlayerTime = 2f;
    private Transform player;
    private float lostPlayerTimer;

    [Header("Attacking")]
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
    public float attackDamage = 20f;
    public Vector2 hitboxSize = new Vector2(1f, 1f);
    public Transform attackPoint;
    public LayerMask playerLayer;
    private float attackTimer;
    private bool isAttacking;

    private EnemyStates currentState;
    private Rigidbody2D rb;
    private Animator animator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        currentState = EnemyStates.Patroling;
        startPoint = transform.position;
        player = GameObject.FindGameObjectWithTag("Player").transform;
        PickNewPatrolPoint();
    }

    void Update()
    {
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));

        switch (currentState)
        {
            case EnemyStates.Patroling:
                Patroling();
                break;
            case EnemyStates.Chasing:
                Chasing();
                break;
            case EnemyStates.Attacking:
                Attacking();
                break;
        }
    }

    void Patroling()
    {
        if (IsPlayerInDetectionRange(detectionRange))
        {
            currentState = EnemyStates.Chasing;
            animator.SetBool("IsChasing", true);
            lostPlayerTimer = lostPlayerTime;
            return;
        }

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                PickNewPatrolPoint();
            }
            return;
        }

        MoveTo(targetPoint.x, patrolingSpeed);

        FlipSprite(targetPoint.x);

        if (Vector2.Distance(transform.position, targetPoint) < 0.1f)
        {
            StopMoving();
            isWaiting = true;
            waitTimer = patrolingWaitTime;
        }
    }

    void PickNewPatrolPoint()
    {
        float randomX = Random.Range(startPoint.x - patrolRange,
                                     startPoint.x + patrolRange);
        targetPoint = new Vector2(randomX, transform.position.y);
    }

    void Chasing()
    {
        if (IsPlayerInDetectionRange(attackRange))
        {
            StopMoving();
            animator.SetBool("IsChasing", false);
            currentState = EnemyStates.Attacking;
            attackTimer = 0f;
            return;
        }

        if (IsPlayerInDetectionRange(detectionRange))
        {
            lostPlayerTimer = lostPlayerTime;

            MoveTo(player.position.x, chasingSpeed);

            FlipSprite(player.position.x);
        }
        else
        {
            lostPlayerTimer -= Time.deltaTime;

            if (lostPlayerTimer <= 0f)
            {
                currentState = EnemyStates.Patroling;
                animator.SetBool("IsChasing", false);
                PickNewPatrolPoint();
            }
        }
    }

    void Attacking()
    {
        if (!IsPlayerInDetectionRange(attackRange))
        {
            currentState = EnemyStates.Chasing;
            animator.SetBool("IsChasing", true);
            return;
        }

        FlipSprite(player.position.x);
        StopMoving();

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            attackTimer = attackCooldown;
            PerformAttack();
        }
    }

    void PerformAttack()
    {
        animator.SetTrigger("OnAttack");

        Collider2D hit = Physics2D.OverlapBox(
            attackPoint.position,
            hitboxSize,
            0f,
            playerLayer
        );

        if (hit != null)
        {
            hit.GetComponent<PlayerHealth>()?.TakeDamage(attackDamage);
        }
    }

    void MoveTo(float targetX, float speed)
    {
        float direction = targetX - transform.position.x;
        float velocityX = Mathf.Clamp(direction, -1f, 1f) * speed;
        rb.linearVelocity = new Vector2(velocityX, rb.linearVelocity.y);
    }
    void StopMoving()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    bool IsPlayerInDetectionRange(float range)
    {
        if (player == null) return false;
        return Mathf.Abs(player.position.x - transform.position.x) <= range;
    }

    void FlipSprite(float targetX)
    {
        float direction = targetX - transform.position.x;
        if (direction < 0f)
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        else if (direction > 0f)
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
    }

    //Helps visualize the detection and patrol ranges in the editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Application.isPlaying ? (Vector3)startPoint
                                                     : transform.position, patrolRange);
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (attackPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(attackPoint.position, hitboxSize);
        }
    }
}
