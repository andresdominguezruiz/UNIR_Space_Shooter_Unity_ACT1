
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerStats : MonoBehaviour
{
    // HPs and lifes
    [SerializeField] int maxHP = 3;
    [SerializeField] int currentHP = 3;
    [SerializeField] int currentLifes = 3;

    // Bombs
    [SerializeField] int maxBombs = 3;
    [SerializeField] int currentBombs = 3;

    // Score
    [SerializeField] int score = 0;

    // Movement
    [SerializeField] float speed = 2f;

    // Shooting
    [SerializeField] float shotRate = 0.5f;

    // Bomb rate
    [SerializeField] float bombRate = 5f;

    // Invulnerability
    [SerializeField] float invulnerabilityTime = 2f;
    [SerializeField] float blinkInterval = 0.1f;

    // Respawn
    [SerializeField] float respawnTime = 2f;

    private PlayerMovement playerMovement;
    private SpriteRenderer spriteRenderer;

    private bool isInvulnerable = false;
    private bool isRespawning = false;

    private void Awake()
    {
        currentHP = maxHP;
        currentLifes = 3;
        currentBombs = maxBombs;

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
        if (isInvulnerable || isRespawning)
        {
            Debug.Log("¡Daño ignorado! El jugador no puede recibir daño.");
            return;
        }

        // Remove 1 HP
        currentHP--;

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
            Debug.Log("¡El jugador se ha quedado sin vidas!");

            // Game Over
            gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("¡El jugador ha perdido una vida! Vidas restantes: " + currentLifes);

            // Reset HP
            currentHP = maxHP;

            // Start respawn
            if (!isRespawning)
                StartCoroutine(RespawnCoroutine());
        }
    }

    //----------------------------------------------------------

    private IEnumerator RespawnCoroutine()
    {
        isRespawning = true;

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

        isRespawning = false;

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

        Debug.Log("Invulnerabilidad desactivada. El jugador puede recibir daño.");
    }
}
