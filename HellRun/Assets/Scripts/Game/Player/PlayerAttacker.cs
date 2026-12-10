using UnityEngine;

public class PlayerAttacker : MonoBehaviour
{
    private NormalAttack normalAttack;
    private PlayerGuitar playerGuitar;
    private PlayerRage playerRage;
    private LevelManager levelManager;
    [SerializeField] private float attackCooldown = 0.3f;
    private float nextAttackTime;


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

        nextAttackTime = Time.time + attackCooldown;

        normalAttack = Instantiate(Resources.Load<NormalAttack>("Prefabs/Attacks/NormalAttack"), this.transform.position, Quaternion.identity);
        float multiplier = playerRage != null ? playerRage.DamageMultiplier : 1;
        normalAttack.Initialize(playerGuitar.Damage * multiplier, chordType);
    }
}
