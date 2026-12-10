
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class HUDController : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] private PlayerStats playerStats;

    [Header("HP")]
    [SerializeField] private Transform HPContainer;
    [SerializeField] private Image heartPrefab;

    [Header("Lives")]
    [SerializeField] private TMP_Text livesText;

    [Header("Scores")]
    [SerializeField] private TMP_Text scoresText;

    private List<Image> hearts = new List<Image>();

    private void Start()
    {
        if (playerStats == null)
        {
            Debug.LogError("PlayerStats no asignado!");
            return;
        }

        // Subscribe to player stats changes
        playerStats.OnStatsChanged += UpdateHUD;

        // Create hearts according to MaxHP
        CreateHearts();

        // Initial HUD update
        UpdateHUD();
    }

    private void OnDestroy()
    {
        if (playerStats != null)
            playerStats.OnStatsChanged -= UpdateHUD;
    }

    private void CreateHearts()
    {
        // Remove existing hearts
        foreach (Transform child in HPContainer)
        {
            Destroy(child.gameObject);
        }

        hearts.Clear();

        // Instantiate one heart per MaxHP
        for (int i = 0; i < playerStats.MaxHP; i++)
        {
            Image heart = Instantiate(heartPrefab, HPContainer);

            hearts.Add(heart);
        }
    }

    public void UpdateHUD()
    {
        UpdateHP();
        UpdateLives();
    }

    private void UpdateHP()
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            hearts[i].enabled = i < playerStats.CurrentHP;
        }
    }

    private void UpdateLives()
    {
        livesText.text = "x " + (playerStats.CurrentLifes-1);
    }

    public void UpdateScores(int score)
    {
        scoresText.text = "" + score;
    }
}
