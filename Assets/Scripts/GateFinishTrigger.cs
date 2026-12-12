using UnityEngine;

public class GateFinishTrigger : MonoBehaviour
{
    [Header("Mission Requirements")]
    public SnowmanSpawner snowmanSpawner;
    public CrystalManager crystalManager;

    [Header("Victory Screen")]
    public GameObject missionCompletePanel;

    [Header("HUD Elements")]
    public GameObject healthText;
    public GameObject ammoText;
    public GameObject crystalText;

    private bool completed = false;
    private bool playerInside = false;

    private void Start()
    {
        if (missionCompletePanel != null)
            missionCompletePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealth>() != null)
        {
            playerInside = true;
            CheckMissionComplete();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealth>() != null)
        {
            playerInside = true;
            CheckMissionComplete();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealth>() != null)
        {
            playerInside = false;
        }
    }

    private void CheckMissionComplete()
    {
        if (completed || !playerInside)
            return;

        if (snowmanSpawner == null || crystalManager == null)
            return;

        // Check all crystals
        if (crystalManager.crystalsCollected < crystalManager.totalCrystals)
            return;

        // Check both snowmen
        if (snowmanSpawner.spawnedEnemy1 != null ||
            snowmanSpawner.spawnedEnemy2 != null)
            return;

        completed = true;

        // Hide gameplay HUD
        if (healthText != null)
            healthText.SetActive(false);

        if (ammoText != null)
            ammoText.SetActive(false);

        if (crystalText != null)
            crystalText.SetActive(false);

        // Show victory screen
        if (missionCompletePanel != null)
            missionCompletePanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("MISSION COMPLETE!");
    }

            public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;

            if (missionCompletePanel != null)
                missionCompletePanel.SetActive(false);

            GameManager gameManager = FindObjectOfType<GameManager>();

            if (gameManager != null)
                gameManager.ReturnToMainMenu();

            Debug.Log("Returned to Main Menu!");
        }
}
