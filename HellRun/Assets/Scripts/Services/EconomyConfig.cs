
using UnityEngine;

[CreateAssetMenu(menuName = "HellRun/Economy Config")]
public class EconomyConfig : ScriptableObject
{
    [Header("Crystal Rewards")]
    public int crystalsPerMonster = 5;
    public int crystalsPerBoss = 80;

    [Header("Rewarded Ads")]
    [Min(10)] public int adRewardBaseCrystals = 25;
    [Min(0)] public float adRewardLifetimePercent = 1f;
    [Min(10)] public int adRewardMaxCrystals = 300;

    [Header("Guitar Upgrades")]
    public int upgradeBaseCost = 100;
    public float upgradeGrowth = 1.35f;
    public int upgradeMaxLevel = 10;

    private int currentCost;

    public int GetRewardedAdCrystals()
    {
        int lifetime = Services.Save.GetInt("lifetimeCrystalsEarned", Services.Save.GetInt("crystals"));
        return GetRewardedAdCrystals(lifetime);
    }

    public int GetRewardedAdCrystals(int lifetimeCrystalsEarned)
    {
        double bonus = System.Math.Max(0, lifetimeCrystalsEarned) * (double)adRewardLifetimePercent / 100;
        double reward = adRewardBaseCrystals + System.Math.Floor(bonus);
        return (int)System.Math.Min(adRewardMaxCrystals, reward) / 10 * 10;
    }

    public int GetUpgradeCost(int level)
    {
        if (level > upgradeMaxLevel)
        {
           return currentCost;
        }
        if (level < 1)
        {
           return upgradeBaseCost;
        }
        currentCost = Mathf.RoundToInt(upgradeBaseCost * Mathf.Pow(upgradeGrowth, level - 1));
        return currentCost;
    }
}
