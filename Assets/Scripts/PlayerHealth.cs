using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player Health")]
    public int health = 100;

    private int startingHealth = 100;
    private bool isDead = false;

    [Header("Damage Sound")]
    public AudioSource damageAudio;

    [Header("Health HUD")]
    public TextMeshProUGUI healthText;

    [Header("Game Manager")]
    public GameManager gameManager;

    void Start()
    {
        startingHealth = health;
        isDead = false;
        UpdateHealthText();
    }

    public void TakeDamage(int damage)
    {
        if (isDead || health <= 0)
            return;

        health -= damage;

        if (health < 0)
            health = 0;

        Debug.Log("Player Health: " + health);

        if (damageAudio != null)
            damageAudio.Play();

        UpdateHealthText();

        if (health <= 0)
            Die();
    }

    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = "HEALTH: " + health;
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("Player has been defeated!");

        if (gameManager != null)
        {
            gameManager.GameOver();
        }
        else
        {
            Debug.LogError("GameManager is not assigned in PlayerHealth!");
        }
    }
}
