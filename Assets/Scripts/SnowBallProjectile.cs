using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class SnowballProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float speed = 25f;
    public float lifeTime = 3f;
    public int damage = 25;

    [Header("Knockback Settings")]
    public float knockbackForce = 4f;
    public float knockbackDuration = 0.25f;

    [Header("Impact Effect")]
    public GameObject impactEffect;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Snowball collision with: " + collision.gameObject.name);

        ContactPoint contact = collision.contacts[0];

        // Play impact effect
        if (impactEffect != null)
        {
            GameObject effect = Instantiate(
                impactEffect,
                contact.point,
                Quaternion.identity
            );

            ParticleSystem particles = effect.GetComponent<ParticleSystem>();

            if (particles != null)
            {
                particles.Play();
            }

            Destroy(effect, 2f);
        }

        // Find enemy health
        EnemyHealth enemy = collision.gameObject.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);

            // Apply knockback to the snowman
            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

            if (enemyAI != null)
            {
                Vector3 knockbackDirection =
                    enemy.transform.position - transform.position;

                knockbackDirection.y = 0f;
                knockbackDirection.Normalize();

                enemyAI.ApplyKnockback(
                    knockbackDirection,
                    knockbackForce,
                    knockbackDuration
                );
            }
        }

        Destroy(gameObject);
    }
}
