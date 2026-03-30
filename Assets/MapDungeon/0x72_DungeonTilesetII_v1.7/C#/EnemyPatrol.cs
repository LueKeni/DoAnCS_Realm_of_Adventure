using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    public Sprite[] walkSprites;
    public float animationSpeed = 0.1f;

    private SpriteRenderer spriteRenderer;
    private int currentFrame;
    private float timer;

    public bool isMoving = false;
    private Vector2 lastMoveDirection;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isMoving)
        {
            timer += Time.deltaTime;
            if (timer >= animationSpeed)
            {
                timer = 0f;
                currentFrame = (currentFrame + 1) % walkSprites.Length;
                spriteRenderer.sprite = walkSprites[currentFrame];
            }
        }
        else
        {
            // Giữ frame đầu tiên khi đứng yên
            spriteRenderer.sprite = walkSprites[0];
        }
    }
}
