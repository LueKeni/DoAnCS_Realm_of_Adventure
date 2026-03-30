using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
public class SpawnerEnemy : MonoBehaviour
{
    [Header("Prefabs & Giới hạn")]
    public GameObject[] enemyPrefabs;
    public int maxAlive = 5;

    [Header("Kiểm tra vật cản")]
    public LayerMask obstacleMask;
    public float spawnCheckRadius = 0.3f;

    [Header("Thời gian chờ respawn sau khi chết")]
    public float respawnDelay = 15f;

    private PolygonCollider2D spawnArea;

    public static SpawnerEnemy Instance { get; private set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);

        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("Chưa gán danh sách enemyPrefabs!", this);
            enabled = false;
        }

        spawnArea = GetComponent<PolygonCollider2D>();
    }

    void Start()
    {
        for (int i = 0; i < maxAlive; i++)
            TrySpawn();
    }

    public void NotifyEnemyDeath()
    {
        StartCoroutine(RespawnAfterDelay());
    }

    IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        TrySpawn();
    }

    bool TrySpawn()
    {
        int aliveCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
        if (aliveCount >= maxAlive) return false;

        if (GetSpawnPosition(out var pos))
        {
            int index = Random.Range(0, enemyPrefabs.Length);
            Instantiate(enemyPrefabs[index], pos, Quaternion.identity);
            return true;
        }

        return false;
    }

    bool GetSpawnPosition(out Vector2 result)
    {
        Bounds bounds = spawnArea.bounds;

        for (int i = 0; i < 20; i++)
        {
            Vector2 randomPoint = new Vector2(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y)
            );

            if (spawnArea.OverlapPoint(randomPoint) &&
                !Physics2D.OverlapCircle(randomPoint, spawnCheckRadius, obstacleMask))
            {
                result = randomPoint;
                return true;
            }
        }

        result = Vector2.zero;
        return false;
    }

    void OnDrawGizmosSelected()
    {
        PolygonCollider2D poly = GetComponent<PolygonCollider2D>();
        if (poly != null)
        {
            Gizmos.color = Color.green;
            var points = poly.points;
            Vector3 offset = poly.transform.position;
            for (int i = 0; i < points.Length; i++)
            {
                Vector3 a = offset + (Vector3)points[i];
                Vector3 b = offset + (Vector3)points[(i + 1) % points.Length];
                Gizmos.DrawLine(a, b);
            }
        }
    }
}
