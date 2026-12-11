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

    private void Start()
    {
        if (missionCompletePanel != null)
            missionCompletePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (completed)
            return;

        if (other.GetComponentInParent<PlayerHealth>() == null)
            return;

        if (snowmanSpawner == null || crystalManager == null)
            return;

        // Check all 3 crystals have been collected
        if (crystalManager.crystalsCollected < crystalManager.totalCrystals)
        {
            Debug.Log("Collect all crystals first!");
            return;
        }

        // Check both snowmen have been defeated
        if (snowmanSpawner.spawnedEnemy1 != null ||
            snowmanSpawner.spawnedEnemy2 != null)
        {
            Debug.Log("Defeat both snowmen first!");
            return;
        }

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

        // Freeze gameplay
        Time.timeScale = 0f;

        Debug.Log("MISSION COMPLETE!");
    }

public void ReturnToMainMenu()
{
    Time.timeScale = 1f;

    if (missionCompletePanel != null)
        missionCompletePanel.SetActive(false);

    GameObject mainMenu = GameObject.Find("MainMenuPanel");

    if (mainMenu != null)
        mainMenu.SetActive(true);

    Debug.Log("Returned to Main Menu!");
}

}
