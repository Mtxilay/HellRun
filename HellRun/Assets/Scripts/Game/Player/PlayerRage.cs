using System;
using UnityEngine;

public class PlayerRage : MonoBehaviour
{
    [SerializeField, Min(1)] private float maxRage = 100;
    [SerializeField, Min(0.1f)] private float duration = 5;
    [SerializeField, Min(1)] private float damageMultiplier = 2;
    private float remainingTime;
    public event Action OnChanged;
    public float CurrentRage { get; private set; }
    public bool IsActive => remainingTime > 0;
    public float Fill => IsActive ? remainingTime / duration : CurrentRage / maxRage;
    public float DamageMultiplier => IsActive ? damageMultiplier : 1;

    public void AddRage(float amount)
    {
        if (IsActive || amount <= 0) return;
        CurrentRage = Mathf.Min(maxRage, CurrentRage + amount);
        if (CurrentRage >= maxRage) ActivateRage();
        else OnChanged?.Invoke();
    }

    private void ActivateRage()
    {
        CurrentRage = 0;
        remainingTime = duration;
        OnChanged?.Invoke();
    }

    private void Update()
    {
        if (!IsActive) return;
        remainingTime = Mathf.Max(0, remainingTime - Time.deltaTime);
        OnChanged?.Invoke();
    }
}
