using UnityEngine;

public class RepairPickup : MonoBehaviour
{
    [SerializeField, Min(1)] private float repairAmount = 20;
    private bool collected;
    private void OnTriggerEnter2D(Collider2D other)
    {
        var guitar = other.GetComponentInParent<PlayerGuitar>();
        if (guitar == null || collected) return;
        collected = true;
        guitar.Repair(repairAmount);
        Destroy(gameObject);
    }
}
