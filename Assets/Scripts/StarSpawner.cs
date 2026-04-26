using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject starPrefab;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float spawnRadius = 8f;
    [SerializeField] private float minSpawnInterval = 0.8f;
    [SerializeField] private float maxSpawnInterval = 1.5f;
    [SerializeField] private int maxStarsOnScreen = 6;

    private float nextSpawnTime;

    void Start()
    {
        if (playerTransform == null)
            playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;

        ScheduleNextSpawn();
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            int currentStars = GameObject.FindGameObjectsWithTag("Star").Length;
            if (currentStars < maxStarsOnScreen)
            {
                SpawnStar();
            }
            ScheduleNextSpawn();
        }
    }

    void ScheduleNextSpawn()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    void SpawnStar()
    {
        if (starPrefab == null || playerTransform == null) return;

        Vector3 spawnPos = GetSpawnPosition();
        GameObject star = Instantiate(starPrefab, spawnPos, Quaternion.identity);
        star.tag = "Star";
    }

    Vector3 GetSpawnPosition()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
            Vector3 candidate = playerTransform.position + new Vector3(randomCircle.x, randomCircle.y, 0f);

            if (Vector3.Distance(candidate, playerTransform.position) >= 2f)
                return candidate;
        }

        return playerTransform.position + Random.insideUnitSphere * spawnRadius;
    }

    void OnDrawGizmosSelected()
    {
        if (playerTransform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(playerTransform.position, spawnRadius);
        }
    }
}

