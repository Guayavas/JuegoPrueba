using Unity.Netcode;
using UnityEngine;
using System.Collections;

public class SpawnerManager : NetworkBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject[] resourcePrefabs;
    [SerializeField] private GameObject[] powerupPrefabs;
    [SerializeField] private GameObject[] obstaclePrefabs;

    [Header("Settings")]
    [SerializeField] private Vector2 spawnArea = new Vector2(40, 40);
    [SerializeField] private int maxResources = 20;
    [SerializeField] private int maxObstacles = 15;
    [SerializeField] private float resourceSpawnRate = 5f;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            SpawnInitialObstacles();
            StartCoroutine(ResourceSpawnRoutine());
        }
    }

    private void SpawnInitialObstacles()
    {
        for (int i = 0; i < maxObstacles; i++)
        {
            SpawnRandom(obstaclePrefabs, true);
        }
    }

    private IEnumerator ResourceSpawnRoutine()
    {
        while (true)
        {
            int currentResources = GameObject.FindGameObjectsWithTag("Resource").Length;
            if (currentResources < maxResources)
            {
                SpawnRandom(resourcePrefabs, false);
                // Ocasionalmente spawnear un powerup
                if (Random.value > 0.7f)
                {
                    SpawnRandom(powerupPrefabs, false);
                }
            }
            yield return new WaitForSeconds(resourceSpawnRate);
        }
    }

    private void SpawnRandom(GameObject[] prefabs, bool isObstacle)
    {
        if (prefabs.Length == 0) return;

        Vector3 pos = new Vector3(
            Random.Range(-spawnArea.x, spawnArea.x),
            0,
            Random.Range(-spawnArea.y, spawnArea.y)
        );

        GameObject go = Instantiate(prefabs[Random.Range(0, prefabs.Length)], pos, Quaternion.Euler(0, Random.Range(0, 360), 0));
        go.GetComponent<NetworkObject>().Spawn();
    }
}
