using UnityEngine;
using TMPro;
using System.Collections;

public class CrystalManager : MonoBehaviour
{
    public int crystalsCollected = 0;
    public int totalCrystals = 3;

    public TextMeshProUGUI crystalText;
    public GameObject crystalCompletePanel;

    void Start()
    {
        UpdateCrystalText();

        if (crystalCompletePanel != null)
            crystalCompletePanel.SetActive(false);
    }

    public void CollectCrystal()
    {
        crystalsCollected++;
        UpdateCrystalText();

        Debug.Log("Crystals: " + crystalsCollected + "/" + totalCrystals);

        if (crystalsCollected >= totalCrystals)
        {
            StartCoroutine(ShowCompletionMessage());
        }
    }

    void UpdateCrystalText()
    {
        if (crystalText != null)
            crystalText.text = "CRYSTALS: " + crystalsCollected + "/" + totalCrystals;
    }

    IEnumerator ShowCompletionMessage()
    {
        crystalCompletePanel.SetActive(true);

        yield return new WaitForSeconds(2f);

        crystalCompletePanel.SetActive(false);
    }
}
