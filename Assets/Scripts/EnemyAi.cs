
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    // Enemy behaviour states
    private enum EnemyState
    {
        Patrol,
        Chase,
        Attack,
        Die
    }

    private EnemyState currentState = EnemyState.Patrol;

    [Header("Enemy Settings")]
    public Transform player;
    public float detectionRange = 15f;
    public float attackRange = 2.5f;
    public int damage = 10;
    public float attackCooldown = 2f;

    [Header("Movement Settings")]
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 3.5f;
    public float stoppingDistance = 1.2f;
    public float turnSpeed = 360f;

    [Header("Patrol Settings")]
    public Transform[] patrolPoints;

    private int currentPatrolPoint = 0;

    private NavMeshAgent agent;
    private PlayerHealth playerHealth;
    private float nextAttackTime;

    private bool patrolStarted = false;
    private Vector3 lastDestination;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            Debug.LogError("Enemy needs a NavMeshAgent!");
            enabled = false;
            return;
        }

        agent.angularSpeed = turnSpeed;
        agent.updateRotation = true;

        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }

        // Start patrolling towards the first patrol point
        Patrol();
    }

    void Update()
    {
        // Stop while paused
        if (Time.timeScale == 0f)
            return;

        if (currentState == EnemyState.Die)
            return;

        if (player == null || !agent.isOnNavMesh)
            return;

        // Calculate horizontal distance to player
        Vector3 difference = player.position - transform.position;
        difference.y = 0f;

        float distance = difference.magnitude;

        // Choose enemy state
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

        // Run current behaviour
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

    // Patrol between assigned points
    void Patrol()
    {
        agent.isStopped = false;
        agent.speed = patrolSpeed;
        agent.stoppingDistance = 0.3f;

        if (patrolPoints == null || patrolPoints.Length == 0)
            return;

        // Set the first patrol destination
        if (!patrolStarted)
        {
            patrolStarted = true;
            currentPatrolPoint = 0;

            SetDestination(patrolPoints[currentPatrolPoint].position);
            return;
        }

        // Move to the next patrol point when reached
        if (!agent.pathPending &&
            agent.remainingDistance <= 0.5f)
        {
            currentPatrolPoint++;

            if (currentPatrolPoint >= patrolPoints.Length)
            {
                currentPatrolPoint = 0;
            }

            SetDestination(patrolPoints[currentPatrolPoint].position);
        }
    }

    // Chase directly towards the player
    void ChasePlayer()
    {
        agent.isStopped = false;
        agent.speed = chaseSpeed;
        agent.stoppingDistance = stoppingDistance;

        agent.SetDestination(player.position);
    }

    // Stop, face the player and attack
    void AttackPlayer()
    {
        agent.isStopped = true;
        agent.ResetPath();

        // Turn towards the player
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }

        // Damage player after cooldown
        if (Time.time >= nextAttackTime)
        {
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log("Snowman attacked the player!");
            }

            nextAttackTime = Time.time + attackCooldown;
        }
    }

    // Set NavMesh destination
    void SetDestination(Vector3 destination)
    {
        if (agent.isOnNavMesh)
        {
            agent.SetDestination(destination);
            lastDestination = destination;
        }
    }

    // Called when enemy dies
    public void EnterDeadState()
    {
        currentState = EnemyState.Die;

        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        Debug.Log("Enemy entered the Die state!");
    }


public void ApplyKnockback(
    Vector3 direction,
    float force,
    float duration
)
{
    if (agent == null || !agent.isOnNavMesh || currentState == EnemyState.Die)
        return;

    StartCoroutine(KnockbackRoutine(direction, force, duration));
}

private IEnumerator KnockbackRoutine(
    Vector3 direction,
    float force,
    float duration
)
{
    agent.isStopped = true;
    agent.ResetPath();

    float elapsed = 0f;

    while (elapsed < duration)
    {
        if (agent == null || !agent.isOnNavMesh)
            yield break;

        Vector3 movement = direction * force * Time.deltaTime;

        agent.Move(movement);

        elapsed += Time.deltaTime;

        yield return null;
    }

    if (agent != null && agent.isOnNavMesh)
    {
        agent.isStopped = false;
    }
}

}
