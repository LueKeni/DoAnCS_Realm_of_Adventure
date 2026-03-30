using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DamgeableCharacter : MonoBehaviour, IDamageable
{
    public GameObject healthText;

    [Header("Thiết lập máu")]
    public bool isPlayer = false;
    public float playerHP = 10f;
    public float enemyHP = 5f;

    private float health;
    public bool disableSimulation = false;

    Animator animator;
    Rigidbody2D rb;
    Collider2D physicsCollider;
    KnightController controller;

    public bool _targetable = true;
    bool isAlive = true;

    public GameObject inventoryPanel;

    [Header("UI máu")]
    public Image healthFillImage; // Gán HealthRed

    public float Health
    {
        get { return health; }
        set
        {
            if (value < health)
            {
                animator.SetTrigger("damage");

                // Hiện số damage
                Vector3 worldPosition = transform.position + new Vector3(0, 0.2f, 0);
                Canvas canvas = GameObject.FindFirstObjectByType<Canvas>();

                RectTransform textTransform = Instantiate(healthText).GetComponent<RectTransform>();
                textTransform.SetParent(canvas.transform, false);
                textTransform.position = Camera.main.WorldToScreenPoint(worldPosition);

                var textMesh = textTransform.GetComponent<TextMeshProUGUI>();
                if (textMesh != null)
                {
                    float damageTaken = health - value;
                    textMesh.text = Mathf.Abs(damageTaken).ToString();
                }

                // Cập nhật máu
                health = value;

                // ✅ Cập nhật thanh máu nếu là Player
                if (isPlayer && healthFillImage != null)
                {
                    float percent = Mathf.Clamp01(health / playerHP);
                    healthFillImage.fillAmount = percent;
                }

                if (health <= 0 && isAlive)
                {
                    isAlive = false;
                    animator.SetBool("isAlive", false);
                    Targetable = false;
                    Die();
                }
            }
        }
    }

    public bool Targetable
    {
        get { return _targetable; }
        set
        {
            _targetable = value;
            if (disableSimulation)
            {
                rb.simulated = value;
            }
            if (physicsCollider != null)
                physicsCollider.enabled = value;
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        physicsCollider = GetComponent<Collider2D>();
        animator.SetBool("isAlive", isAlive);

        health = isPlayer ? playerHP : enemyHP;

        if (isPlayer && healthFillImage != null)
        {
            healthFillImage.fillAmount = 1f;
        }

        if (isPlayer)
        {
            controller = GetComponent<KnightController>();
        }
    }

    public void EndHitAnimation()
    {
        if (!isPlayer)
        {
            Enemy enemy = GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.isTakingHit = false;
            }
        }
    }

    public void OnHit(float damage)
    {
        if (!isAlive) return;

        Debug.Log(gameObject.name + " bị trúng, máu còn: " + Health);

        // Hiện số damage
        if (healthText != null)
        {
            RectTransform textTransform = Instantiate(healthText).GetComponent<RectTransform>();
            textTransform.GetComponent<TextMeshProUGUI>().text = damage.ToString();

            Vector3 spawnPos = Camera.main.WorldToScreenPoint(transform.position + new Vector3(0, 1f, 0));
            textTransform.position = spawnPos;

            Canvas canvas = GameObject.FindFirstObjectByType<Canvas>();
            textTransform.SetParent(canvas.transform, false);
        }

        // Trừ máu
        Health -= damage;

        if (!isPlayer)
        {
            Enemy enemy = GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.CancelAttack();
                enemy.isTakingHit = true;
            }
        }
    }

    [SerializeField] GameObject itemDropPrefab;

    void Die()
    {
        if (!isPlayer)
        {
            animator.Play("Slime_die");
        }
        else
        {
            animator.SetTrigger("defeated");
            ReviveManager reviveManager = FindFirstObjectByType<ReviveManager>();
            if (reviveManager != null)
            {
                reviveManager.ShowReviveButton();
            }

            controller.LockMovement();
        }

        if (controller != null)
        {
            controller.LockMovement();
        }

        GetComponent<Collider2D>().enabled = false;

        if (!isPlayer && itemDropPrefab != null)
        {
            Instantiate(itemDropPrefab, transform.position, Quaternion.identity);
        }

        if (!isPlayer && SpawnerEnemy.Instance != null)
        {
            SpawnerEnemy.Instance.NotifyEnemyDeath();
        }

        if (inventoryPanel != null && inventoryPanel.activeSelf)
        {
            inventoryPanel.SetActive(false);
        }
    }

    public bool IsAlive()
    {
        return isAlive;
    }

    public void RemoveEnemy()
    {
        Destroy(gameObject);
    }

    public void Revive(Vector3 position)
    {
        isAlive = true;
        Targetable = true;
        health = playerHP;
        animator.SetBool("isAlive", true);
        transform.position = position;
        GetComponent<Collider2D>().enabled = true;

        if (controller != null)
        {
            controller.UnlockMovement();
        }

        if (isPlayer && healthFillImage != null)
        {
            healthFillImage.fillAmount = 1f;
        }
    }
}
