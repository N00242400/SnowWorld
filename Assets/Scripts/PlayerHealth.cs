using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player Health")]
    public int health = 100;

    [Header("Damage Sound")]
    public AudioSource damageAudio;

    [Header("Health HUD")]
    public TextMeshProUGUI healthText;

    void Start()
    {
        UpdateHealthText();
    }

    public void TakeDamage(int damage)
    {
        if (health <= 0)
            return;

        health -= damage;

        if (health < 0)
        {
            health = 0;
        }

        Debug.Log("Player Health: " + health);

        // Play sound when player gets hit
        if (damageAudio != null)
        {
            damageAudio.Play();
        }

        UpdateHealthText();

        if (health <= 0)
        {
            Die();
        }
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
        Debug.Log("Player has been defeated!");
    }
}
