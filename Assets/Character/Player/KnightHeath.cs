using UnityEngine;

public class KnightHeath : MonoBehaviour, IDamageable
{

    public float Health = 3f;
    private KnightController controller;
    private Animator animator;

    private void Start()
    {
        controller = GetComponent<KnightController>();
        animator = GetComponent<Animator>();
    }

    float IDamageable.Health
    {
        get => Health;
        set => Health = value;
    }


    public void OnHit(float damage)
    {
        Health -= damage;
        Debug.Log("Knight bị đánh, máu còn: " + Health);

        if (Health <= 0)
        {
            Die();
        }
    }
    void Die()
    {
        if (animator != null)
        {
            animator.SetTrigger("defeated");
        }

        if (controller != null)
        {
            controller.LockMovement();
        }

        // Nếu bạn muốn nhân vật không va chạm sau khi chết:
        GetComponent<Collider2D>().enabled = false;

        // Nếu cần: Destroy(gameObject, 2f); hoặc hiện UI Game Over
    }
}
