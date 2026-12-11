using UnityEngine;

public class CrystalCollection : MonoBehaviour
{
    public AudioClip collectSound;
    public float soundVolume = 1f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealth>() != null)
        {
            Debug.Log("Crystal collected!");

            CrystalManager manager = FindFirstObjectByType<CrystalManager>();

            if (manager != null)
            {
                manager.CollectCrystal();
            }

            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    collectSound,
                    transform.position,
                    soundVolume
                );
            }

            Destroy(gameObject);
        }
    }
}
