
using UnityEngine;
using System.Collections;

public class EnemyWaves : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn Positions")]
    [SerializeField] private Transform topSpawnPoint;
    [SerializeField] private Transform bottomSpawnPoint;

    [Header("Wave Configuration")]
    [SerializeField] private float timeBetweenWaves = 5f;
    [SerializeField] private float spawnInterval = 0.5f;
    [SerializeField] private int enemiesPerWave = 5;

    private void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    private IEnumerator SpawnWaves()
    {
        while (true)
        {
            // Esperar antes de comenzar una nueva oleada
            yield return new WaitForSeconds(timeBetweenWaves);

            // Generar los enemigos de la oleada
            for (int i = 0; i < enemiesPerWave; i++)
            {
                SpawnEnemy();

                // Esperar entre cada enemigo, excepto el último
                if (i < enemiesPerWave - 1)
                {
                    yield return new WaitForSeconds(spawnInterval);
                }
            }

            // Al terminar el bucle, deja de generar enemigos
            // y vuelve a esperar timeBetweenWaves.
        }
    }

    private void SpawnEnemy()
    {
        float spawnY = Random.Range(
            bottomSpawnPoint.position.y,
            topSpawnPoint.position.y
        );

        Vector3 spawnPosition = new Vector3(
            topSpawnPoint.position.x,
            spawnY,
            0f
        );

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }

    public void Configure(
        GameObject prefab,
        Transform topPoint,
        Transform bottomPoint,
        float interval,
        int amount,
        float waveInterval)
    {
        enemyPrefab = prefab;
        topSpawnPoint = topPoint;
        bottomSpawnPoint = bottomPoint;

        spawnInterval = interval;
        enemiesPerWave = amount;
        timeBetweenWaves = waveInterval;
    }
}
