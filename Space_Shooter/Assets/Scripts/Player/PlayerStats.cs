
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System;

public class PlayerStats : MonoBehaviour
{
    // HPs and lifes
    [SerializeField] int maxHP = 3;
    [SerializeField] int currentHP = 3;
    [SerializeField] int currentLifes = 0;

    // Bombs
    [SerializeField] int maxBombs = 3;
    [SerializeField] int currentBombs = 3;

    // Score
    [SerializeField] int score = 0;

    // Movement
    [SerializeField] float speed = 2f;

    // Shooting
    [SerializeField] float shotRate = 0.75f;
    public float ShotRate{
        get { return shotRate; }
        set { shotRate = value; }
    }

    [SerializeField] private GameOverMenu gameOverMenu;

    // Bomb rate
    [SerializeField] float bombRate = 5f;

    // Invulnerability
    [SerializeField] float invulnerabilityTime = 2f;
    [SerializeField] float blinkInterval = 0.1f;

    // Respawn
    [SerializeField] float respawnTime = 2f;

    private HUDController hudController;

    private PlayerMovement playerMovement;
    private SpriteRenderer spriteRenderer;

    private bool isInvulnerable = false;
    private bool isRespawning = false;

    //---------------------------------------------------------------------------------------
    // HUD Event
    public event Action OnStatsChanged;

    // Public getters
    public int CurrentHP => currentHP;
    public int MaxHP => maxHP;
    public int CurrentLifes => currentLifes;

    public bool IsRespawning { get => isRespawning; set => isRespawning = value; }
    public int Score { get => score; set => score = value; }

    //--------------------------------------------------------------------------------------

    private void Awake()
    {
        currentHP = maxHP;
        currentLifes = 3;
        currentBombs = maxBombs;

        hudController = FindAnyObjectByType<HUDController>();

        // Get PlayerMovement component
        playerMovement = GetComponent<PlayerMovement>();

        // Get SpriteRenderer component
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (playerMovement == null)
            Debug.LogError("PlayerMovement component not found!");

        if (spriteRenderer == null)
            Debug.LogError("SpriteRenderer component not found!");

        // Set player movement speed
        if (playerMovement != null)
            playerMovement.MoveSpeed = speed;
    }

    //----------------------------------------------------------

    // DEBUG: Press C to receive damage
    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.cKey.wasPressedThisFrame)
        {
            DamagePlayer();
        }
    }

    //----------------------------------------------------------

    public void DamagePlayer()
    {
        // Check invulnerability or respawn
        if (isInvulnerable || IsRespawning)
        {
            Debug.Log("¡Daño ignorado! El jugador no puede recibir daño.");
            return;
        }

        // Remove 1 HP
        currentHP--;
        OnStatsChanged?.Invoke();

        Debug.Log("¡El jugador ha recibido daño! HP restantes: " + currentHP);

        // Check if player has no HP left
        if (currentHP <= 0)
        {
            Debug.Log("¡El jugador se ha quedado sin HP!");
            ReduceLife();
            return;
        }

        // Activate invulnerability and blinking
        StartCoroutine(InvulnerabilityCoroutine());
    }

    //----------------------------------------------------------

    public void ReduceLife()
    {
        currentLifes--;

        if (currentLifes <= 0)
        {

            // Game Over
            gameOverMenu.gameObject.SetActive(true);
            LevelLoader.Instance.TriggerGameOver();
            gameObject.SetActive(false);
            OnStatsChanged?.Invoke();
        }
        else
        {

            // Reset HP
            currentHP = maxHP;
            OnStatsChanged?.Invoke();

            // Start respawn
            if (!IsRespawning)
                StartCoroutine(RespawnCoroutine());
        }
    }

    public void IncreaseScore(int amount)
    {
        score += amount;
        OnStatsChanged?.Invoke();
        hudController.UpdateScores(score);
    }

    //----------------------------------------------------------

    private IEnumerator RespawnCoroutine()
    {
        IsRespawning = true;

        // Hide player
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        Debug.Log("El jugador reaparecerá en " + respawnTime + " segundos.");

        // Wait before respawning
        yield return new WaitForSeconds(respawnTime);

        // Reset player position
        if (playerMovement != null)
            playerMovement.ResetPosition();

        // Show player
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        IsRespawning = false;

        // Activate invulnerability
        StartCoroutine(InvulnerabilityCoroutine());

        Debug.Log("¡El jugador ha reaparecido!");
    }

    //----------------------------------------------------------

    private IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;

        Debug.Log("Invulnerabilidad activada durante " + invulnerabilityTime + " segundos.");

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

        // Ensure sprite is visible when invulnerability ends
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        isInvulnerable = false;
    }


    public void ApplyPowerUp(PowerUpStats.PowerUpEffect effect, float value)
    {
        switch (effect){
            case PowerUpStats.PowerUpEffect.IncreaseHP:

            // Recover HP without exceeding maxHP
                currentHP = Mathf.Min(
                currentHP + Mathf.RoundToInt(value),
                maxHP
                );


                 break;


            case PowerUpStats.PowerUpEffect.IncreaseLives:

            // Increase lives
                currentLifes += Mathf.RoundToInt(value);
                break;


            case PowerUpStats.PowerUpEffect.IncreaseSpeed:

            // Increase player movement speed
                speed += value;

                if (playerMovement != null)
                    playerMovement.MoveSpeed = speed;

                break;


            case PowerUpStats.PowerUpEffect.IncreaseShotRate:

            // Decrease shooting cooldown to increase fire rate
                shotRate = Mathf.Max(0.05f, shotRate - value);
                break;
        }

        OnStatsChanged?.Invoke();
    }

}
