using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float damage = 1;
    public float moveSpeed = 0.3f;
    public float attackRange = 0.2f;
    public float attackCooldown = 1.5f;
    public DetectionZone detectionZone;

    Rigidbody2D rb;
    Animator animator;
    Transform target;
    float lastAttackTime = -Mathf.Infinity;

    bool isAttacking = false;
    public bool isTakingHit = false;
    DamgeableCharacter damgeable;

    // === Patrol settings ===
    [Header("Random Patrol Settings")]
    public float patrolSpeed = 0.3f;
    public float patrolDuration = 2f;
    public float idleDuration = 2f;

    private float patrolTimer = 0f;
    private float idleTimer = 0f;
    private Vector2 patrolDirection;
    private bool isPatrolling = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        damgeable = GetComponent<DamgeableCharacter>();
        Debug.Log("Animator Controller: " + GetComponent<Animator>().runtimeAnimatorController.name);
    }

    void FixedUpdate()
    {
        if (damgeable != null && !damgeable.IsAlive())
        {
            animator.SetBool("isMoving", false);
            return; // Dừng nếu đã chết
        }

        if (isAttacking || isTakingHit)
        {
            animator.SetBool("isMoving", false);
            return;
        }

        if (detectionZone != null && detectionZone.detectedObjs.Count > 0)
        {
            // Reset patrol state when detecting player
            isPatrolling = false;
            idleTimer = 0f;

            target = detectionZone.detectedObjs[0].transform;
            Vector2 direction = (target.position - transform.position);
            float distance = direction.magnitude;

            float stopDistance = 0.15f;

            if (distance > stopDistance)
            {
                direction.Normalize();
                Vector2 newPosition = Vector2.MoveTowards(rb.position, target.position, moveSpeed * Time.fixedDeltaTime);
                rb.MovePosition(newPosition);

                animator.SetBool("isMoving", true);

                if (direction.x < 0)
                    transform.localScale = new Vector3(-1, 1, 1);
                else if (direction.x > 0)
                    transform.localScale = new Vector3(1, 1, 1);
            }
            else
            {
                animator.SetBool("isMoving", false);
                if (!isAttacking && Time.time >= lastAttackTime + attackCooldown)
                {
                    animator.SetTrigger("attack");
                    lastAttackTime = Time.time;
                    isAttacking = true;
                }
            }
        }
        else
        {
            // ========== PATROL LOGIC ==========
            if (!isPatrolling)
            {
                idleTimer += Time.fixedDeltaTime;
                animator.SetBool("isMoving", false);

                if (idleTimer >= idleDuration)
                {
                    idleTimer = 0f;
                    isPatrolling = true;

                    // Chọn hướng ngẫu nhiên
                    patrolDirection = Random.insideUnitCircle.normalized;
                    patrolTimer = 0f;
                }
            }
            else
            {
                patrolTimer += Time.fixedDeltaTime;
                Vector2 newPos = rb.position + patrolDirection * patrolSpeed * Time.fixedDeltaTime;
                rb.MovePosition(newPos);

                animator.SetBool("isMoving", true);

                if (patrolDirection.x < 0)
                    transform.localScale = new Vector3(-1, 1, 1);
                else if (patrolDirection.x > 0)
                    transform.localScale = new Vector3(1, 1, 1);

                if (patrolTimer >= patrolDuration)
                {
                    isPatrolling = false;
                    patrolTimer = 0f;
                }
            }
        }
    }

    public void StartAttack()
    {
        isAttacking = true;
        animator.SetBool("isMoving", false);
    }

    public void EndAttack()
    {
        isAttacking = false;
    }

    public void DealDamage()
    {
        if (target != null)
        {
            float distance = Vector2.Distance(transform.position, target.position);

            if (distance <= attackRange)
            {
                IDamageable damageable = target.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    damageable.OnHit(damage);
                }
            }
        }
    }

    public void CancelAttack()
    {
        isAttacking = false;
        animator.ResetTrigger("attack");
    }
}
