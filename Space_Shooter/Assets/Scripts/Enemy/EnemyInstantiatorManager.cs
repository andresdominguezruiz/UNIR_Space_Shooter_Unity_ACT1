
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyInstantiatorManager : MonoBehaviour
{
    [Header("Instantiator")]
    [SerializeField] private GameObject enemyInstantiatorPrefab;
    [SerializeField] private float instantiatorSpawnInterval = 5f;

    [Header("Enemy Prefabs")]
    [SerializeField] private List<GameObject> enemyPrefabs;

    [Header("Spawn Interval Range")]
    [SerializeField] private float minSpawnInterval = 1f;
    [SerializeField] private float maxSpawnInterval = 4f;

    [Header("Spawn Positions")]
    [SerializeField] private Transform topSpawnPoint;
    [SerializeField] private Transform bottomSpawnPoint;

    private void Start()
    {
        StartCoroutine(SpawnInstantiators());
    }

    private IEnumerator SpawnInstantiators()
    {
        while (true)
        {
            SpawnInstantiator();

            yield return new WaitForSeconds(instantiatorSpawnInterval);
        }
    }

    private void SpawnInstantiator()
    {
        if (enemyPrefabs == null || enemyPrefabs.Count == 0)
            return;

        GameObject randomEnemyPrefab = enemyPrefabs[
            Random.Range(0, enemyPrefabs.Count)
        ];
        EnemyStats enemyStats = randomEnemyPrefab.GetComponent<EnemyStats>();

        float randomSpawnInterval = Random.Range(
            minSpawnInterval*enemyStats.Complexity, // Control de  complejidad de los enemigos
            maxSpawnInterval*enemyStats.Complexity
        );

        GameObject instantiator = Instantiate(
            enemyInstantiatorPrefab,
            transform.position,
            Quaternion.identity
        );

        EnemyManager enemyInstantiator =
            instantiator.GetComponent<EnemyManager>();

        enemyInstantiator.Configure(
            randomEnemyPrefab,
            topSpawnPoint,
            bottomSpawnPoint,
            randomSpawnInterval
        );
    }
}
