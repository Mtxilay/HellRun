using TMPro;
using UnityEngine;

public class RunCrystalCounter : MonoBehaviour
{
    private TextMeshProUGUI counterText;
    private PlayerGuitar playerGuitar;
    private bool saved;

    private void Start()
    {
        counterText = GetComponent<TextMeshProUGUI>();
        Application.targetFrameRate = 30;
        CrystalPickup.ResetRun();
        Services.Save.SaveRunCrystals(0);
        counterText.text = "0";

        CrystalPickup.OnCrystalsCollected += UpdateCounter;
        playerGuitar = FindAnyObjectByType<PlayerGuitar>();
        playerGuitar.OnDurabilityDamage += SaveOnDeath;
    }

    private void UpdateCounter(int collected)
    {
        counterText.text = collected.ToString("N0");
    }

    private void SaveOnDeath(float durability)
    {
        if (durability > 0 || saved)
            return;

        saved = true;
        Services.Save.SaveRunCrystals(CrystalPickup.CollectedThisRun);
        Services.Save.CompleteRun(true);
    }

    public void SaveCheckpoint()
    {
        if (!saved) Services.Save.SaveRunCrystals(CrystalPickup.CollectedThisRun);
    }

    public void DiscardRun()
    {
        if (saved) return;
        saved = true;
        Services.Save.CompleteRun(false);
    }

    private void OnDestroy()
    {
        CrystalPickup.OnCrystalsCollected -= UpdateCounter;
        if (playerGuitar != null)
            playerGuitar.OnDurabilityDamage -= SaveOnDeath;
    }
}
