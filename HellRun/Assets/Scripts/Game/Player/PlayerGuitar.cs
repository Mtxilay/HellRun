using System;
using UnityEngine;

public class PlayerGuitar : MonoBehaviour
{
    [SerializeField] private GuitarData equippedGuitar;
    [SerializeField] private GuitarData[] guitars = Array.Empty<GuitarData>();
    public event Action<float> OnDurabilityDamage;

    public float CurrentDurability { get; private set; }

    public float MaxDurability { get; private set; }

    public float Damage;
    public int GuitarID => equippedGuitar.guitarID;

    private float guitarDamageLevel => Services.Save.GetInt($"Guitar{equippedGuitar.guitarID}DamageLevel");

    private void Awake()
    {
        int selectedID = Services.Save.GetInt("CurrentGuitarID", 1);
        foreach (var guitar in guitars)
        {
            if (guitar != null && guitar.guitarID == selectedID &&
                Services.Save.GetInt($"Guitar{selectedID}LockState") == 1)
            {
                equippedGuitar = guitar;
                break;
            }
        }
        int durabilityLevel = Services.Save.GetInt($"Guitar{equippedGuitar.guitarID}DurabilityLevel");
        MaxDurability = equippedGuitar.maxDurability + equippedGuitar.durabilityPerUpgrade * durabilityLevel;
        CurrentDurability = MaxDurability;
        Damage=equippedGuitar.baseDamage+equippedGuitar.damagePerUpgrade*guitarDamageLevel;
    }

    public void TakeDamage(float damage)
    {
        if (CurrentDurability <= 0 || damage <= 0)
            return;
        GetComponentInParent<LevelManager>().PlayPlayerHitSound();
        CurrentDurability = Mathf.Max(0, CurrentDurability - damage);
        OnDurabilityDamage?.Invoke(CurrentDurability);

        if (CurrentDurability <= 0)
        {
            this.GetComponentInParent<LevelManager>().EndRun();
        }
    }

    public void Repair(float amount)
    {
        if (CurrentDurability <= 0 || amount <= 0) return;
        CurrentDurability = Mathf.Min(MaxDurability, CurrentDurability + amount);
        OnDurabilityDamage?.Invoke(CurrentDurability);
    }
}
