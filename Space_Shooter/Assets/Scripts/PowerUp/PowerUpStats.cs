
using UnityEngine;

public class PowerUpStats : MonoBehaviour
{
    public enum PowerUpEffect
    {
        IncreaseHP,
        IncreaseLives,
        IncreaseSpeed,
        IncreaseShotRate
    }

    [Header("PowerUp Effect")]
    [SerializeField] private PowerUpEffect effect;

    [SerializeField] private float value = 1f;

    [SerializeField, Range(0f, 100f)] private float rarity = 25f;

    public float Rarity => rarity;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerStats playerStats = other.GetComponentInParent<PlayerStats>();

        if (playerStats == null)
            return;

        playerStats.ApplyPowerUp(effect, value);

        Debug.Log("PowerUp collected: " + effect);

        Destroy(gameObject);
    }
}
