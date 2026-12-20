using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    private GroundMover groundMover;

    public ScreenFlow screenFlow;
    private MonsterGenerator monsterGenerator;
    private GameObject[] player;
    public int currentLevel = 0;
    public float currentSpeed = 3f;
    public float speedIncreaseInterval = 5f;
    public float speedGrowth = 1.1f;
    public float maxSpeed = 6f;

    private float speedTimer;
    private float runStartedAt;
    private bool runEnded;
    private PlayerRage playerRage;
    [SerializeField] private int eUnlockKills = 100;
    [SerializeField] private int bUnlockKills = 300;
    [SerializeField] private int aUnlockKills = 500;
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioClip monsterHitSound;
    [SerializeField] private AudioClip playerHitSound;
    [SerializeField] private AudioClip fireballSound;
    public event Action<ChordType> OnChordUnlocked;

    public bool IsChordUnlocked(ChordType chord)
    {
        switch (chord)
        {
            case ChordType.D: case ChordType.G: return true;
            case ChordType.E: return KillCount >= eUnlockKills;
            case ChordType.B: return KillCount >= bUnlockKills;
            case ChordType.A: return KillCount >= aUnlockKills;
            default: return false;
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null || effectsSource == null) return;
        effectsSource.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
        effectsSource.PlayOneShot(clip);
    }
    public void PlayMonsterHitSound() => PlaySound(monsterHitSound);
    public void PlayPlayerHitSound() => PlaySound(playerHitSound);
    public void PlayFireballSound() => PlaySound(fireballSound);

    public event Action moveMosters;


    public int KillCount { get; set; } = 0;
    
    void Start()
    {
        groundMover = this.gameObject.GetComponentInChildren<GroundMover>();
        monsterGenerator = this.gameObject.GetComponentInChildren<MonsterGenerator>();
        screenFlow=FindObjectOfType<ScreenFlow>();
        playerRage = GetComponentInChildren<PlayerRage>();
        speedGrowth = Services.Config.RunSpeedGrowth;
        runStartedAt = Time.time;
        int guitarId = GetComponentInChildren<PlayerGuitar>().GuitarID;
        Services.Analytics?.RunStarted(guitarId,
            Services.Save.GetInt($"Guitar{guitarId}DamageLevel"),
            Services.Save.GetInt($"Guitar{guitarId}DurabilityLevel"));
    }

    // Update is called once per frame
    void Update()
    {
        UpdateSpeed();
        UpdateRun();
    }

    private void UpdateSpeed()
    {
        speedTimer += Time.deltaTime;

        if (speedTimer >= speedIncreaseInterval)
        {
            speedTimer -= speedIncreaseInterval;
            currentSpeed = Mathf.Min(currentSpeed * speedGrowth, maxSpeed);
            monsterGenerator.maxIntervalTime = Mathf.Max(monsterGenerator.minSpawnInterval,
                monsterGenerator.maxIntervalTime / Mathf.Max(1f, speedGrowth));
        }
    }


    private void UpdateRun()
    {
        groundMover.MoveTiles();
        monsterGenerator.GenerateMonster();
        moveMosters?.Invoke();

    }

    public void EndRun()
    {
        if (!RecordRunEnd("death")) return;
        screenFlow.CompleteLevel();
    }

    public bool RecordRunEnd(string reason)
    {
        if (runEnded) return false;
        runEnded = true;
        Services.Analytics?.RunEnded(Mathf.FloorToInt(Time.time - runStartedAt),
            KillCount, CrystalPickup.CollectedThisRun, reason);
        return true;
    }

    public void RegisterKill(bool matchedChord, float rewardMultiplier = 1)
    {
        KillCount++;
        if (KillCount == eUnlockKills || KillCount == bUnlockKills || KillCount == aUnlockKills)
        {
            ChordType chord = KillCount == eUnlockKills ? ChordType.E
                : KillCount == bUnlockKills ? ChordType.B : ChordType.A;
            OnChordUnlocked?.Invoke(chord);
            Services.Haptics?.Play(Haptic.Unlock);
        }
        playerRage?.AddRage((matchedChord ? 15 : 10) * rewardMultiplier);
    }


}
