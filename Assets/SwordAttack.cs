using UnityEngine;

public class SwordAttack : MonoBehaviour
{
    public Collider2D swordCollider;
    public float damage = 3f;

    public Vector2 attackOffset = new Vector2(0.2f, 0f);

    private void Start()
    {
        swordCollider.enabled = false;
    }

    public void AttackRight()
    {
        swordCollider.enabled = true;
        transform.localPosition = attackOffset;
    }

    public void AttackLeft()
    {
        swordCollider.enabled = true;
        transform.localPosition = new Vector2(-attackOffset.x, attackOffset.y);
    }

    public void StopAttack()
    {
        swordCollider.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Chạm: " + other.name);

        if (other.CompareTag("Enemy"))
        {
            IDamageable damageable = other.GetComponent<IDamageable>();
            if (damageable != null)
            {
                Debug.Log("Gây damage cho enemy!");
                damageable.OnHit(damage);
            }
            else
            {
                Debug.Log("Không tìm thấy IDamageable trên Enemy.");
            }
        }
    }
}
