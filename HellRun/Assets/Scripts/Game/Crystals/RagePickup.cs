using UnityEngine;

public class RagePickup : MonoBehaviour
{
    [SerializeField, Min(1)] private float rageAmount = 25;
    private bool collected;
    private void OnTriggerEnter2D(Collider2D other)
    {
        var rage = other.GetComponentInParent<PlayerRage>();
        if (rage == null || collected) return;
        collected = true;
        rage.AddRage(rageAmount);
        Destroy(gameObject);
    }
}
