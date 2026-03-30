using UnityEngine;

public class MonsterAI : MonoBehaviour
{
    public Transform[] patrolPoints;        // Các điểm tuần tra
    public float speed = 0.7f;              // Tốc độ di chuyển
    public float patrolWaitTime = 2f;       // Thời gian dừng lại tại mỗi điểm tuần tra

    private Transform player;
    private int currentPatrolIndex = 0;
    private bool isChasing = false;
    private float waitTimer = 0f;

    private Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        waitTimer = patrolWaitTime;
    }

    void Update()
    {
        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        Vector3 target = patrolPoints[currentPatrolIndex].position;
        Vector3 direction = (target - transform.position).normalized;

        // Di chuyển tới điểm tuần tra
        rb.linearVelocity = direction * speed;
        animator.SetBool("IsWalking", true);
        animator.SetBool("IsChasing", false);

        // Đến gần điểm tuần tra
        if (Vector3.Distance(transform.position, target) < 0.2f)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsWalking", false);

            if (waitTimer > 0f)
            {
                waitTimer -= Time.deltaTime;
            }
            else
            {
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                waitTimer = patrolWaitTime;
            }
        }
    }

    void ChasePlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;

        animator.SetBool("IsChasing", true);
        animator.SetBool("IsWalking", false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isChasing = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isChasing = false;
        }
    }
}
