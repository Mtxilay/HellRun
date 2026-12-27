using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using Cloud = Unity.Services.CloudSave.CloudSaveService;

public class CloudSaveService : ISaveService
{
    private const string OwnerKey = "HellRun.SaveOwner";
    private const string CachePrefix = "HellRun.Progress.";
    private const string MigrationKey = "HellRun.LegacyMigrated";
    private Dictionary<string, int> values = new Dictionary<string, int>();
    private string owner;
    private bool dirty;
    private bool needsCloudLoad = true;
    private int revision;
    private Task syncing;
    private int runCrystals;
    private bool runInProgress;

    [Serializable]
    private class Entry
    {
        public string key;
        public int value;
    }

    [Serializable]
    private class Cache
    {
        public bool dirty;
        public bool needsCloudLoad = true;
        public List<Entry> entries = new List<Entry>();
        public int runCrystals;
        public bool runInProgress;
    }

    public bool IsSyncing => syncing != null && !syncing.IsCompleted;
    public bool HasPendingUpload => dirty;
    public Task SyncCompletion => syncing ?? Task.CompletedTask;
    public bool LastSyncSucceeded { get; private set; }
    public string Status { get; private set; } = "Saved on device";

    public CloudSaveService(IEnumerable<int> guitarIds)
    {
        owner = PlayerPrefs.GetString(OwnerKey, "local");
        ReadCache();
        if (PlayerPrefs.GetInt(MigrationKey) == 0)
        {
            foreach (var key in new[] { "crystals", "CurrentGuitarID", "lifetimeCrystalsEarned", "lastRewardedAdClaimDay", "lastRewardedAdClaimSecond" }.Concat(guitarIds.SelectMany(id => new[]
            {
                $"Guitar{id}DamageLevel", $"Guitar{id}DurabilityLevel", $"Guitar{id}LockState"
            })))
                if (PlayerPrefs.HasKey(key)) values[key] = PlayerPrefs.GetInt(key);
            dirty = values.Count > 0;
            PlayerPrefs.SetInt(MigrationKey, 1);
            StoreCache();
        }
        // A checkpoint left by the previous process represents a killed run.
        if (runInProgress) CompleteRun(true);
    }

    public int GetInt(string key, int fallback = 0) => values.TryGetValue(key, out int value) ? value : fallback;

    public void SetInt(string key, int value)
    {
        if (values.TryGetValue(key, out int oldValue) && value == oldValue) return;
        if (key == "crystals") SetCrystalBalance(value);
        else values[key] = value;
        revision++;
        dirty = true;
        StoreCache();
        Status = "Saved on device; cloud sync pending";
    }

    public Task LoadAsync() => SyncAsync(true);
    public Task FlushAsync() => SyncAsync(false);

    public void SaveNow() => StoreCache();

    private void SetCrystalBalance(int balance)
    {
        int previousBalance = GetInt("crystals");
        int lifetime = GetInt("lifetimeCrystalsEarned", previousBalance);
        long earned = System.Math.Max(0L, (long)balance - previousBalance);
        values["lifetimeCrystalsEarned"] = (int)System.Math.Min(int.MaxValue, lifetime + earned);
        values["crystals"] = balance;
    }

    public bool ClaimAdReward(int crystals, DateTime rewardTimeUtc, int waitingTimeSeconds)
    {
        if (crystals <= 0 || waitingTimeSeconds < 1) return false;

        long now = new DateTimeOffset(rewardTimeUtc).ToUnixTimeSeconds();
        int lastDay = GetInt("lastRewardedAdClaimDay", -1);
        long lastClaim = (long)lastDay * 86400 + GetInt("lastRewardedAdClaimSecond");
        if (now < 0 || (lastDay >= 0 && now - lastClaim < waitingTimeSeconds)) return false;

        SetCrystalBalance((int)System.Math.Min(int.MaxValue, (long)GetInt("crystals") + crystals));
        values["lastRewardedAdClaimDay"] = (int)(now / 86400);
        values["lastRewardedAdClaimSecond"] = (int)(now % 86400);
        revision++;
        dirty = true;
        // Save the reward and claim together so reopening cannot award it twice.
        StoreCache();
        Status = "Saved on device; cloud sync pending";
        return true;
    }

    public void SaveRunCrystals(int crystals)
    {
        runCrystals = Mathf.Max(0, crystals);
        runInProgress = true;
        StoreCache();
    }

    public void CompleteRun(bool awardCrystals)
    {
        if (!runInProgress) return;
        if (awardCrystals) PlayerPrefs.SetInt("HellRun.ReminderOfferPending", 1);
        if (awardCrystals && runCrystals > 0)
        {
            SetCrystalBalance((int)System.Math.Min(int.MaxValue, (long)GetInt("crystals") + runCrystals));
            revision++;
            dirty = true;
        }
        runCrystals = 0;
        runInProgress = false;
        // Award and checkpoint removal share one local snapshot, preventing a second award.
        StoreCache();
    }

    private async Task SyncAsync(bool load)
    {
        if (!IsSyncing) syncing = SyncCoreAsync(load);
        var operation = syncing;
        if (await Task.WhenAny(operation, Task.Delay(UgsService.TimeoutMilliseconds)) == operation)
            await operation;
        else
            Status = "Saved on device; connection timed out";
    }

    private async Task SyncCoreAsync(bool load)
    {
        LastSyncSucceeded = false;
        try
        {
            if (!await UgsService.StartAsync())
            {
                Status = "Offline; saved on device";
                return;
            }
            UseSignedInPlayer();
            var player = owner;
            if (needsCloudLoad || (load && !dirty))
            {
                int beforeLoad = revision;
                var result = await Cloud.Instance.Data.Player.LoadAsync(new HashSet<string> { "progress" });
                if (owner != player || UgsService.PlayerId != player) return;
                // A slow cloud load must not erase progress made while the player was offline.
                if (!dirty && beforeLoad == revision && result.TryGetValue("progress", out var item))
                {
                    var restored = item.Value.GetAs<Dictionary<string, int>>();
                    if (restored == null || restored.Values.Any(v => v < 0))
                        throw new InvalidOperationException("Cloud progress is invalid; local progress kept.");
                    values = restored;
                    dirty = false;
                }
                needsCloudLoad = false;
                StoreCache();
            }
            while (dirty)
            {
                int sentRevision = revision;
                var snapshot = new Dictionary<string, int>(values);
                await Cloud.Instance.Data.Player.SaveAsync(new Dictionary<string, object> { { "progress", snapshot } });
                if (owner != player || UgsService.PlayerId != player) return;
                if (revision == sentRevision) dirty = false;
                StoreCache();
            }
            Status = dirty ? "Saved on device; cloud sync pending" : "Cloud saved";
            LastSyncSucceeded = true;
        }
        catch (Exception e)
        {
            Status = "Cloud unavailable; saved on device";
            Debug.LogWarning($"Cloud sync unavailable: {e.Message}");
        }
    }

    private void UseSignedInPlayer()
    {
        string signedIn = UgsService.PlayerId;
        if (owner == signedIn) return;
        bool migrateFirstPlayer = owner == "local" && !PlayerPrefs.HasKey(CachePrefix + signedIn);
        var firstProgress = values;
        owner = signedIn;
        ReadCache();
        if (migrateFirstPlayer)
        {
            values = firstProgress;
            dirty = values.Count > 0;
            needsCloudLoad = !dirty;
        }
        revision++;
        StoreCache();
    }

    private void ReadCache()
    {
        runCrystals = 0;
        runInProgress = false;
        values = new Dictionary<string, int>();
        dirty = false;
        needsCloudLoad = true;
        string json = PlayerPrefs.GetString(CachePrefix + owner, "");
        if (string.IsNullOrEmpty(json)) return;
        var cache = JsonUtility.FromJson<Cache>(json);
        if (cache == null || cache.entries == null) throw new InvalidOperationException("Local progress could not be read.");
        values = cache.entries.ToDictionary(e => e.key, e => e.value);
        dirty = cache.dirty;
        needsCloudLoad = cache.needsCloudLoad;
        runCrystals = Mathf.Max(0, cache.runCrystals);
        runInProgress = cache.runInProgress;
    }

    private void StoreCache()
    {
        var cache = new Cache
        {
            dirty = dirty,
            needsCloudLoad = needsCloudLoad,
            runCrystals = runCrystals,
            runInProgress = runInProgress,
            entries = values.Select(p => new Entry
            {
                key = p.Key,
                value = p.Value
            }).ToList()
        };
        PlayerPrefs.SetString(CachePrefix + owner, JsonUtility.ToJson(cache));
        PlayerPrefs.SetString(OwnerKey, owner);
        PlayerPrefs.Save();
    }
}
