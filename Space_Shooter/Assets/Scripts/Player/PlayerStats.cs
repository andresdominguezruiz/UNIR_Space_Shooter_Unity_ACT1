
using UnityEngine;
using UnityEngine.InputSystem;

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

    // Respawn
    [SerializeField] float respawnTime = 3f;

    private PlayerMovement playerMovement;

    private void Awake()
    {
        currentHP = maxHP;
        currentLifes = 3;
        currentBombs = maxBombs;

        // Get PlayerInput component
        playerMovement = GetComponent<PlayerMovement>();


        if (playerMovement == null)
            Debug.LogError("PlayerMovement component not found!");

        // Set player movement speed
        if (playerMovement != null)
            playerMovement.MoveSpeed = speed;
    }
}
