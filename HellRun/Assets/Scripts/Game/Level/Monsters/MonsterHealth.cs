using UnityEngine;

public class MonsterHealth : MonoBehaviour
{
    public int maxHealth = 100;
    [SerializeField] private ChordType chordType;
    [SerializeField, Min(1)] private float rageRewardMultiplier = 1;
    private float currentHealth;
    private bool dead;
    private LevelManager levelManager;
    private CrystalDispener drops;
    public ChordType Chord => chordType;
    public bool IsDead => dead;

    private void Awake()
    {
        currentHealth = maxHealth;
        levelManager = GetComponentInParent<LevelManager>();
        drops = GetComponent<CrystalDispener>();
    }

    public void onDamage(float damage, ChordType attackChord)
    {
        if (dead || damage <= 0) return;
        bool matched = attackChord == chordType;
        levelManager?.PlayMonsterHitSound();
        currentHealth -= damage * (matched ? 1 : 0.5f);
        if (currentHealth > 0) return;
        dead = true;
        levelManager?.RegisterKill(matched, rageRewardMultiplier);
        drops?.DropBasicCrystal();
        Destroy(gameObject);
    }
}
