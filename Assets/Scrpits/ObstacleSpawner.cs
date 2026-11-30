using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private float minSpawnInterval = 1.5f;
    [SerializeField] private float maxSpawnInterval = 3.5f;

    [Header("Lane Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float lifeTime = 6f;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnObstacle();
            float waitTime = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(waitTime);
        }
    }

    private void SpawnObstacle()
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0) return;

        int randomIndex = Random.Range(0, obstaclePrefabs.Length);
        GameObject spawned = Instantiate(obstaclePrefabs[randomIndex], transform.position, transform.rotation);

        LaneMover mover = spawned.AddComponent<LaneMover>();
        mover.Initialize(transform.forward, moveSpeed, lifeTime);
    }
}

public class LaneMover : MonoBehaviour
{
    private Vector3 direction;
    private float speed;

    public void Initialize(Vector3 moveDir, float moveSpeed, float lifeTime)
    {
        direction = moveDir.normalized;
        speed = moveSpeed;
        transform.rotation = Quaternion.LookRotation(direction);
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }
}