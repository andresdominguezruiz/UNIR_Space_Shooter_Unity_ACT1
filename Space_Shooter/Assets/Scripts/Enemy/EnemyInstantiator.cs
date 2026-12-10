using UnityEngine;
using System.Collections;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform topSpawnPoint;
    [SerializeField] private Transform bottomSpawnPoint;

    [SerializeField] private float spawnInterval = 2f;

    public void Configure(
        GameObject prefab,
        Transform topPoint,
        Transform bottomPoint,
        float interval)
    {
        enemyPrefab = prefab;
        topSpawnPoint = topPoint;
        bottomSpawnPoint = bottomPoint;
        spawnInterval = interval;

        StartCoroutine(SpawnEnemies());
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        while (true)
        {
            float spawnY = Random.Range(bottomSpawnPoint.position.y, topSpawnPoint.position.y);
            Vector3 spawnPosition = new Vector3(topSpawnPoint.position.x, spawnY, 0f);
            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    
}
