
using UnityEngine;
using System.Collections.Generic;

public class PowerUpManager : MonoBehaviour
{
    [Header("PowerUp Prefabs")]
    [SerializeField] private GameObject hpPowerUp;
    [SerializeField] private GameObject livesPowerUp;
    [SerializeField] private GameObject speedPowerUp;
    [SerializeField] private GameObject shotRatePowerUp;

    [Header("Spawn Settings")]
    [SerializeField, Range(0f, 100f)]
    private float spawnChance = 30f;

    public void CalculatePowerUp(Transform lastEnemyPosition)
    {
        if (lastEnemyPosition == null)
            return;

        // Check if a PowerUp should spawn
        float randomNumber = Random.Range(0f, 100f);

        if (randomNumber > spawnChance)
            return;

        // Get all available PowerUps
        List<GameObject> availablePowerUps = new List<GameObject>();

        if (hpPowerUp != null)
            availablePowerUps.Add(hpPowerUp);

        if (livesPowerUp != null)
            availablePowerUps.Add(livesPowerUp);

        if (speedPowerUp != null)
            availablePowerUps.Add(speedPowerUp);

        if (shotRatePowerUp != null)
            availablePowerUps.Add(shotRatePowerUp);

        if (availablePowerUps.Count == 0)
        {
            Debug.LogWarning("No PowerUp prefabs assigned!");
            return;
        }

        // Calculate total rarity
        float totalRarity = 0f;

        foreach (GameObject powerUp in availablePowerUps)
        {
            PowerUpStats stats = powerUp.GetComponent<PowerUpStats>();

            if (stats != null)
                totalRarity += stats.Rarity;
        }

        if (totalRarity <= 0f)
            return;

        // Random selection based on rarity
        float randomRarity = Random.Range(0f, totalRarity);

        foreach (GameObject powerUp in availablePowerUps)
        {
            PowerUpStats stats = powerUp.GetComponent<PowerUpStats>();

            if (stats == null)
                continue;

            randomRarity -= stats.Rarity;

            if (randomRarity <= 0f)
            {
                Instantiate(
                    powerUp,
                    lastEnemyPosition.position,
                    Quaternion.identity
                );
                return;
            }
        }
    }
}
