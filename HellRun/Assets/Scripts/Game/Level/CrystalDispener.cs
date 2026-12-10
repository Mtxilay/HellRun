using UnityEngine;

public class CrystalDispener : MonoBehaviour
{
    [SerializeField] private GameObject crystalPrefab;
    [SerializeField] private GameObject repairPrefab;
    [SerializeField] private GameObject ragePrefab;
    [SerializeField, Range(0, 1)] private float repairChance = 0.08f;
    [SerializeField, Range(0, 1)] private float rageChance = 0.12f;
    [SerializeField, Min(1)] private int crystalMultiplier = 1;

    public void DropBasicCrystal()
    {
        if (crystalPrefab != null)
        {
            var crystal = Instantiate(crystalPrefab, transform.position, Quaternion.identity, transform.parent);
            crystal.GetComponent<CrystalPickup>().Initialize(Services.Config.Economy.crystalsPerMonster * crystalMultiplier);
        }
        float roll = Random.value;
        GameObject extra = roll < repairChance ? repairPrefab : roll < repairChance + rageChance ? ragePrefab : null;
        if (extra != null)
            Instantiate(extra, transform.position + Vector3.up * 0.8f, Quaternion.identity, transform.parent);
    }
}
