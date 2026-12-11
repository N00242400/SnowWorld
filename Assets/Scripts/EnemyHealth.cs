using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy Health")]
    public int health = 100;

    [Header("Hit Sound")]
    public AudioSource hitAudio;

    [Header("Death Sound")]
    public AudioClip deathSound;
    public float deathVolume = 1f;

    [Header("Death Effect")]
    public GameObject deathEffect;

    private bool isDead;

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        health -= damage;
        health = Mathf.Max(health, 0);

        Debug.Log("Enemy Health: " + health);

        // Play hit sound
        if (hitAudio != null && health > 0)
        {
            hitAudio.Play();
        }

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Snowman exploded!");

        // Play death sound independently of the enemy
        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(
                deathSound,
                transform.position,
                deathVolume
            );
        }

        // Stop enemy AI
        EnemyAI enemyAI = GetComponent<EnemyAI>();

        if (enemyAI != null)
        {
            enemyAI.EnterDeadState();
            enemyAI.enabled = false;
        }

        // Stop navigation
        NavMeshAgent agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        // Create snow explosion
        if (deathEffect != null)
        {
            Instantiate(
                deathEffect,
                transform.position,
                Quaternion.identity
            );
        }

        // Disable collider
        Collider enemyCollider = GetComponent<Collider>();

        if (enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        // Remove enemy quickly
        Destroy(gameObject, 0.2f);
    }
}
