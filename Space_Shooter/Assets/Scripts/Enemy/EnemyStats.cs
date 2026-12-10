
using System.Collections;
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [Header("HP")]
    [SerializeField] private int maxHP = 1;
    private int currentHP;

    [Header("Score")]
    [SerializeField] private int scoreValue = 100;

    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityTime = 1f;
    [SerializeField] private float blinkInterval = 0.1f;

    [SerializeField] private int complexity = 1; // For the generator

    private SpriteRenderer spriteRenderer;
    private bool isInvulnerable = false;

    public int Complexity { get => complexity; set => complexity = value; }

    void Awake()
    {
        currentHP = maxHP;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer == null)
            Debug.LogError("SpriteRenderer not found!");
    }

    void UpdateHP(int amount)
    {
        // Ignore damage while invulnerable
        if (isInvulnerable)
            return;

        currentHP += amount;

        Debug.Log("Enemy HP: " + currentHP);

        if (currentHP <= 0){
            PowerUpManager manager =
            FindAnyObjectByType<PowerUpManager>();

            if (manager != null) manager.CalculatePowerUp(transform);

            PlayerStats playerStats = FindAnyObjectByType<PlayerStats>();
            playerStats?.IncreaseScore(scoreValue);
            
            
            Destroy(gameObject);
            return;

        }

        // Activate invulnerability after receiving damage
        StartCoroutine(InvulnerabilityCoroutine());
    }

    private IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;

        float elapsedTime = 0f;

        while (elapsedTime < invulnerabilityTime)
        {
            if (spriteRenderer != null)
                spriteRenderer.enabled = false;

            yield return new WaitForSeconds(blinkInterval);

            if (spriteRenderer != null)
                spriteRenderer.enabled = true;

            yield return new WaitForSeconds(blinkInterval);

            elapsedTime += blinkInterval * 2f;
        }

        // Ensure sprite is visible
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        isInvulnerable = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerShot"))
        {
            Destroy(other.gameObject);
            UpdateHP(-1);
        }

        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);

            PlayerStats playerStats = other.GetComponent<PlayerStats>();

            if (playerStats != null)
                playerStats.DamagePlayer();
        }
    }
}
