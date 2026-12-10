using UnityEngine;

public class MonsterGenerator : MonoBehaviour
{
    [SerializeField] private GameObject[] encounterPrefabs;
    [SerializeField] private GameObject[] heavyMonsterPrefabs;
    [SerializeField] private GameObject[] normalMonsterPrefabs;
    public float maxIntervalTime = 3;
    public float minSpawnInterval = 1.5f;
    [SerializeField, Min(1)] private int heavyUnlockKills = 10;
    private LevelManager levelManager;
    private float timer;
    private float spawnInterval = 2;

    private void Start()
    {
        levelManager = GetComponentInParent<LevelManager>();
    }

    private GameObject ChooseUnlockedMonster()
    {
        int count = 0;
        foreach (var prefab in normalMonsterPrefabs)
            if (levelManager.IsChordUnlocked(prefab.GetComponent<MonsterHealth>().Chord)) count++;
        if (count == 0) return null;
        int choice = Random.Range(0, count);
        foreach (var prefab in normalMonsterPrefabs)
            if (levelManager.IsChordUnlocked(prefab.GetComponent<MonsterHealth>().Chord) && choice-- == 0) return prefab;
        return null;
    }

    public void GenerateMonster()
    {
        timer += Time.deltaTime;
        if (timer < spawnInterval || encounterPrefabs == null || encounterPrefabs.Length == 0) return;
        timer = 0;
        int index = Random.Range(0, encounterPrefabs.Length);
        // Give the player time to learn before introducing split formations.
        if (index == 2 && levelManager.KillCount < 5) index = 0;
        float mirror = Random.value < 0.5f ? -1 : 1;
        float length = 0;
        foreach (Transform entry in encounterPrefabs[index].transform)
        {
            GameObject prefab = entry.gameObject;
            var monster = prefab.GetComponent<MonsterHealth>();
            if (monster != null)
            {
                prefab = ChooseUnlockedMonster();
                if (prefab == null) continue;
                monster = prefab.GetComponent<MonsterHealth>();
            }
            if (monster != null && levelManager.KillCount >= heavyUnlockKills && Random.value < 0.25f)
            {
                foreach (var heavy in heavyMonsterPrefabs)
                    if (heavy.GetComponent<MonsterHealth>().Chord == monster.Chord)
                    {
                        prefab = heavy;
                        break;
                    }
            }
            Vector3 offset = entry.localPosition;
            offset.x *= mirror;
            var spawned = Instantiate(prefab, transform.position + offset, Quaternion.identity, transform);
            var crystal = spawned.GetComponent<CrystalPickup>();
            if (crystal != null) crystal.Initialize(Services.Config.Economy.crystalsPerMonster);
            length = Mathf.Max(length, offset.y);
        }
        // Let the whole pattern enter before starting the next, even at higher speed.
        spawnInterval = length / Mathf.Max(0.1f, levelManager.currentSpeed)
            + Random.Range(minSpawnInterval, Mathf.Max(minSpawnInterval, maxIntervalTime));
    }
}
