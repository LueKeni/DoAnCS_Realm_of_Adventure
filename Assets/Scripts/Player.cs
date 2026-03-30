using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private bool isKnockbacked;
    public Player_Combat player_Combat;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }
    void Start()
    {

    }

    void Update()
    {
        if (Input.GetButtonDown("Attack1"))
        {
            player_Combat.Attack();
        }
        MovePlayer();

    }
    void MovePlayer()
    {
        if (isKnockbacked == false)
        {
            Vector2 playerInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            rb.linearVelocity = playerInput.normalized * moveSpeed;
            if (playerInput.x < 0)
            {
                spriteRenderer.flipX = true;
            }
            else if (playerInput.x > 0)
            {
                spriteRenderer.flipX = false;
            }
            if (playerInput != Vector2.zero)
            {
                animator.SetBool("isRun", true);
            }
            else
            {
                animator.SetBool("isRun", false);
            }
        }
    }

    public void Knockback(Transform enemy, float force, float stunTime)
    {
        isKnockbacked = true;
        Vector2 direction = (transform.position - enemy.position).normalized;
        rb.linearVelocity = direction;
        StartCoroutine(KnockBackCounter(stunTime));
    }

     IEnumerator KnockBackCounter(float stunTime)
    {
        yield return new WaitForSeconds(stunTime);
        rb.linearVelocity = Vector2.zero; // Stop the player movement
        isKnockbacked = false;
    }
}
