
using UnityEngine;

public class SnowballProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float speed = 25f;
    public float lifeTime = 3f;
    public int damage = 25;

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

        EnemyHealth enemy = collision.gameObject.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
