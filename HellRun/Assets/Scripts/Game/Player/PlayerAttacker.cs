using System.Collections;
using UnityEngine;

public class PlayerAttacker : MonoBehaviour
{
    private NormalAttack normalAttack;
    private PlayerGuitar playerGuitar;
    private PlayerRage playerRage;
    private LevelManager levelManager;
    [SerializeField, Min(1)] private int shotsBeforeCooldown = 8;
    [SerializeField, Min(0)] private float attackCooldown = 0.5f;
    private int shotsSinceHit;
    private float nextAttackTime;
    private Coroutine cooldown;
    public bool IsCoolingDown => Time.time < nextAttackTime;
    public event System.Action<bool> OnCooldownChanged;


    void Awake()
    {
        playerGuitar = this.gameObject.GetComponentInParent<PlayerGuitar>();
        playerRage = GetComponentInParent<PlayerRage>();
        levelManager = GetComponentInParent<LevelManager>();
    }


    public void NormalAttack(string chordString)
    {
        ChordType chordType = (ChordType)System.Enum.Parse(typeof(ChordType), chordString);
        if (!levelManager.IsChordUnlocked(chordType)) return;
        if (Time.time < nextAttackTime)
            return;

        normalAttack = Instantiate(Resources.Load<NormalAttack>("Prefabs/Attacks/NormalAttack"), this.transform.position, Quaternion.identity);
        float multiplier = playerRage != null ? playerRage.DamageMultiplier : 1;
        normalAttack.Initialize(playerGuitar.Damage * multiplier, chordType, ResetShots);
        shotsSinceHit++;
        if (shotsSinceHit >= shotsBeforeCooldown)
        {
            shotsSinceHit = 0;
            nextAttackTime = Time.time + attackCooldown;
            OnCooldownChanged?.Invoke(true);
            cooldown = StartCoroutine(FinishCooldown());
        }
    }

    private IEnumerator FinishCooldown()
    {
        yield return new WaitForSeconds(attackCooldown);
        cooldown = null;
        nextAttackTime = 0;
        OnCooldownChanged?.Invoke(false);
    }

    private void ResetShots()
    {
        shotsSinceHit = 0;
        nextAttackTime = 0;
        if (cooldown != null)
        {
            StopCoroutine(cooldown);
            cooldown = null;
            OnCooldownChanged?.Invoke(false);
        }
    }
}
