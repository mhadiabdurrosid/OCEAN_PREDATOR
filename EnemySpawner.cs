using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn")]
    public GameObject enemyPrefab;

    public float spawnInterval = 3f;
    public int maxEnemy = 10;

    [Header("Spawn Area")]
    public Vector2 spawnAreaMin;
    public Vector2 spawnAreaMax;

    [Header("Player Detect")]
    public Transform player;
    public float activeDistance = 20f;

    private int currentEnemyCount = 0;

    void Start()
    {
        InvokeRepeating(
            nameof(TrySpawn),
            1f,
            spawnInterval
        );
    }

    void TrySpawn()
    {
        if (player == null) return;

        // 🎯 player terlalu jauh
        float dist = Vector2.Distance(
            transform.position,
            player.position
        );

        if (dist > activeDistance)
            return;

        // 🎯 limit enemy
        if (currentEnemyCount >= maxEnemy)
            return;

        // 🌊 random position
        Vector2 randomPos = new Vector2(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y)
        );

        // 🪼 spawn
        GameObject enemy = Instantiate(
            enemyPrefab,
            randomPos,
            Quaternion.identity
        );

        currentEnemyCount++;

        // 🔥 auto kurangi count kalau object hancur
        DestroyWatcher watcher = enemy.AddComponent<DestroyWatcher>();

        watcher.onDestroyed = () =>
        {
            currentEnemyCount--;
        };

        Debug.Log("ENEMY SPAWNED 🌊");
    }
}