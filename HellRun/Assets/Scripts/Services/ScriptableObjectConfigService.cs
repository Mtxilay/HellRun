using System;
using System.Threading.Tasks;
using Unity.Services.RemoteConfig;
using UnityEngine;

public class ScriptableObjectConfigService : IConfigService
{
    public EconomyConfig Economy { get; }
    public float RunSpeedGrowth { get; private set; } = 1.1f;
    public string AssignmentId { get; private set; } = "local";
    public string Status { get; private set; } = "Local economy defaults";
    private struct UserAttributes { }
    private struct AppAttributes { }
    private bool acceptResults = true;

    public ScriptableObjectConfigService(EconomyConfig economy)
    {
        Economy = UnityEngine.Object.Instantiate(economy);
    }

    public async Task LoadAsync()
    {
        if (!UgsService.IsOnline) return;
        var fetch = FetchAsync();
        if (await Task.WhenAny(fetch, Task.Delay(UgsService.TimeoutMilliseconds)) != fetch)
            acceptResults = false;
    }

    private async Task FetchAsync()
    {
        try
        {
            var config = await RemoteConfigService.Instance.FetchConfigsAsync(new UserAttributes(), new AppAttributes());
            if (!acceptResults) return;
            if (config.origin == ConfigOrigin.Default) return;
            int reward = config.GetInt("crystalsPerMonster", Economy.crystalsPerMonster);
            int cost = config.GetInt("upgradeBaseCost", Economy.upgradeBaseCost);
            float growth = config.GetFloat("upgradeGrowth", Economy.upgradeGrowth);
            float speedGrowth = config.GetFloat("runSpeedGrowth", RunSpeedGrowth);
            int adBase = config.GetInt("adRewardBaseCrystals", Economy.adRewardBaseCrystals);
            float adPercent = config.GetFloat("adRewardLifetimePercent", Economy.adRewardLifetimePercent);
            int adMax = config.GetInt("adRewardMaxCrystals", Economy.adRewardMaxCrystals);
            if (adBase >= 10 && adMax >= adBase && adPercent >= 0 &&
                !float.IsNaN(adPercent) && !float.IsInfinity(adPercent))
            {
                Economy.adRewardBaseCrystals = adBase;
                Economy.adRewardLifetimePercent = adPercent;
                Economy.adRewardMaxCrystals = adMax;
            }
            if (reward > 0) Economy.crystalsPerMonster = reward;
            if (cost > 0) Economy.upgradeBaseCost = cost;
            if (!float.IsNaN(growth) && !float.IsInfinity(growth) && growth >= 1) Economy.upgradeGrowth = growth;
            if (!float.IsNaN(speedGrowth) && !float.IsInfinity(speedGrowth) && speedGrowth >= 1)
                RunSpeedGrowth = speedGrowth;
            AssignmentId = string.IsNullOrEmpty(config.assignmentId) ? "local" : config.assignmentId;
            Status = config.origin == ConfigOrigin.Remote ? "Remote economy loaded" : "Cached economy loaded";
        }
        catch (Exception e)
        {
            Status = "Local economy defaults";
            Debug.LogWarning($"Remote Config unavailable: {e.Message}");
        }
    }
}
