using UnityEngine;

public class SnowmanSpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    public GameObject snowmanPrefab;
    public Transform player;
    public CrystalManager crystalManager;

    [Header("Spawn Positions")]
    public Transform spawnPoint1;
    public Transform spawnPoint2;

    [Header("Spawned Snowmen")]
    public GameObject spawnedEnemy1;
    public GameObject spawnedEnemy2;

    private bool hasSpawned = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasSpawned)
            return;

        if (other.GetComponentInParent<PlayerHealth>() != null)
        {
            if (crystalManager == null)
                return;

            if (crystalManager.crystalsCollected < crystalManager.totalCrystals)
            {
                Debug.Log("Collect all 3 crystals first!");
                return;
            }

            hasSpawned = true;
            SpawnSnowmen();
        }
    }

    void SpawnSnowmen()
    {
        spawnedEnemy1 = SpawnEnemy(spawnPoint1);
        spawnedEnemy2 = SpawnEnemy(spawnPoint2);

        Debug.Log("Two snowmen spawned!");
    }

    GameObject SpawnEnemy(Transform spawnPoint)
    {
        if (snowmanPrefab == null || spawnPoint == null)
            return null;

        GameObject enemy = Instantiate(
            snowmanPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

        if (enemyAI != null)
        {
            enemyAI.player = player;

            // Spawned snowmen chase the player instead of patrolling
            enemyAI.patrolPoints = new Transform[0];
        }

        return enemy;
    }
}
