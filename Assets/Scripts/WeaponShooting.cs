using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponShooting : MonoBehaviour
{
    [Header("Weapon Settings")]
    public GameObject snowballPrefab;
    public Transform snowballSpawnPoint;

    [Header("Ammunition")]
    public int magazineSize = 10;
    public int currentAmmo = 10;
    public int reserveAmmo = 30;

    [Header("HUD")]
    public TMPro.TextMeshProUGUI ammoText;

    void Start()
    {
        Debug.Log("Weapon Shooting Script Started!");
        UpdateAmmoText();
    }

    void Update()
    {
        // Stop shooting and reloading while paused
        if (Time.timeScale == 0f)
            return;

        // Check if the player clicks the left mouse button
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }

        // Check if the player presses R to reload
        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            Reload();
        }
    }

    // Fire a snowball
    void Shoot()
    {
        if (currentAmmo <= 0)
        {
            Debug.Log("Out of ammo! Press R to reload.");
            return;
        }

        currentAmmo--;
        UpdateAmmoText();

        GameObject snowball = Instantiate(
            snowballPrefab,
            snowballSpawnPoint.position,
            snowballSpawnPoint.rotation
        );

        Collider playerCollider = GetComponent<Collider>();
        Collider snowballCollider = snowball.GetComponent<Collider>();

        if (playerCollider != null && snowballCollider != null)
        {
            Physics.IgnoreCollision(snowballCollider, playerCollider);
        }

        Debug.Log("Snowball fired! Ammo: " + currentAmmo + "/" + reserveAmmo);
    }

    // Reload the weapon
    void Reload()
    {
        if (currentAmmo == magazineSize)
        {
            Debug.Log("Magazine is already full!");
            return;
        }

        if (reserveAmmo <= 0)
        {
            Debug.Log("No reserve ammunition!");
            return;
        }

        int ammoNeeded = magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(ammoNeeded, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        UpdateAmmoText();

        Debug.Log("Reloaded! Ammo: " + currentAmmo + "/" + reserveAmmo);
    }

    // Update the ammunition display
    void UpdateAmmoText()
    {
        if (ammoText != null)
        {
            ammoText.text = "AMMO: " + currentAmmo + " / " + reserveAmmo;
        }
    }
}
