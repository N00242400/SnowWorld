using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy Health")]
    public int health = 100;

    [Header("Death Effect")]
    public GameObject deathEffect;

    private bool isDead;

    // Reduce enemy health when it takes damage
    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        health -= damage;

        // Prevent health from going below zero
        if (health < 0)
        {
            health = 0;
        }

        Debug.Log("Enemy Health: " + health);

        // Defeat the enemy when health reaches zero
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Snowman exploded!");

        EnemyAI enemyAI = GetComponent<EnemyAI>();

        if (enemyAI != null)
        {
            enemyAI.EnterDeadState();
            enemyAI.enabled = false;
        }

        NavMeshAgent agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        // snow explosion effect
        if (deathEffect != null)
        {
            Instantiate(
                deathEffect,
                transform.position,
                Quaternion.identity
            );
        }

        // Disable the enemy's collider
        Collider enemyCollider = GetComponent<Collider>();

        if (enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        Destroy(gameObject);
    }
}
