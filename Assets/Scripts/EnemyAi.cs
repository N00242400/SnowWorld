using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    // Different behaviours the enemy can switch between
    private enum EnemyState
    {
        Patrol,
        Chase,
        Attack,
        Die
    }

    // starts by patrolling
    private EnemyState currentState = EnemyState.Patrol;

    [Header("Enemy Settings")]
    public Transform player;
    public float detectionRange = 15f;
    public float attackRange = 2f;
    public int damage = 10;
    public float attackCooldown = 2f;

    [Header("Patrol Settings")]
    public Transform[] patrolPoints;
    private int currentPatrolPoint = 0;

    private NavMeshAgent agent;
    private PlayerHealth playerHealth;
    private float nextAttackTime;

    // ser up the enemy when the game starts
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }

        Patrol();
    }

    // Check the player's distance and choose an enemy state
    void Update()
{
    // Stop enemy behaviour while the game is paused
    if (Time.timeScale == 0f)
        return;

    // Stop running AI if the enemy is dead
    if (currentState == EnemyState.Die)
        return;

    if (player == null)
        return;

    float distance = Vector3.Distance(
        transform.position,
        player.position
    );

    // Decide which state the enemy should enter
    if (distance <= attackRange)
    {
        currentState = EnemyState.Attack;
    }
    else if (distance <= detectionRange)
    {
        currentState = EnemyState.Chase;
    }
    else
    {
        currentState = EnemyState.Patrol;
    }

    // Run the behaviour for the current state
    switch (currentState)
    {
        case EnemyState.Patrol:
            Patrol();
            break;

        case EnemyState.Chase:
            ChasePlayer();
            break;

        case EnemyState.Attack:
            AttackPlayer();
            break;

        case EnemyState.Die:
            break;
    }
}


    void Patrol()
    {
        agent.isStopped = false;

        if (patrolPoints.Length == 0)
            return;

        if (!agent.pathPending &&
            agent.remainingDistance <= 0.5f)
        {
            currentPatrolPoint++;

            // Return to the first point after the last one
            if (currentPatrolPoint >= patrolPoints.Length)
            {
                currentPatrolPoint = 0;
            }

            agent.SetDestination(
                patrolPoints[currentPatrolPoint].position
            );
        }
    }

    // Follow the player when they are detected
        
    void ChasePlayer()
    {
        agent.isStopped = false;

        // Keep the enemy moving towards the player
        if (!agent.pathPending)
        {
            agent.SetDestination(player.position);
        }
    }


    // Stop moving and damage the player
    void AttackPlayer()
    {
        agent.isStopped = true;

        // Only attack when the cooldown has finished
        if (Time.time >= nextAttackTime)
        {
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log("Enemy attacked the player!");
            }

            nextAttackTime = Time.time + attackCooldown;
        }
    }

 
    public void EnterDeadState()
    {
        currentState = EnemyState.Die;

        if (agent != null)
        {
            agent.isStopped = true;
        }

        Debug.Log("Enemy entered the Die state!");
    }
}
