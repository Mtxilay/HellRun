using UnityEngine;
using System.Threading.Tasks;
public class PlayerPrefsSaveService : ISaveService
{
    public Task LoadAsync() => Task.CompletedTask;
    public Task FlushAsync() => Task.CompletedTask;
    public void SaveNow() => PlayerPrefs.Save();
    public void SaveRunCrystals(int crystals)
    {
        PlayerPrefs.SetInt("HellRun.LocalRunCrystals", Mathf.Max(0, crystals));
        PlayerPrefs.SetInt("HellRun.LocalRunActive", 1);
        PlayerPrefs.Save();
    }
    public void CompleteRun(bool awardCrystals)
    {
        if (PlayerPrefs.GetInt("HellRun.LocalRunActive") == 0) return;
        if (awardCrystals)
            SetCrystalBalance((int)System.Math.Min(int.MaxValue,
                (long)GetInt("crystals") + PlayerPrefs.GetInt("HellRun.LocalRunCrystals")));
        PlayerPrefs.DeleteKey("HellRun.LocalRunCrystals");
        PlayerPrefs.DeleteKey("HellRun.LocalRunActive");
        PlayerPrefs.Save();
    }
    public int GetInt(string key, int fallback = 0) => PlayerPrefs.GetInt(key, fallback);

    private void SetCrystalBalance(int balance)
    {
        int previousBalance = GetInt("crystals");
        int lifetime = GetInt("lifetimeCrystalsEarned", previousBalance);
        long earned = System.Math.Max(0L, (long)balance - previousBalance);
        PlayerPrefs.SetInt("lifetimeCrystalsEarned", (int)System.Math.Min(int.MaxValue, lifetime + earned));
        PlayerPrefs.SetInt("crystals", balance);
    }

    public bool ClaimAdReward(int crystals, System.DateTime rewardTimeUtc, int waitingTimeSeconds)
    {
        if (crystals <= 0 || waitingTimeSeconds < 1) return false;

        long now = new System.DateTimeOffset(rewardTimeUtc).ToUnixTimeSeconds();
        int lastDay = GetInt("lastRewardedAdClaimDay", -1);
        long lastClaim = (long)lastDay * 86400 + GetInt("lastRewardedAdClaimSecond");
        if (now < 0 || (lastDay >= 0 && now - lastClaim < waitingTimeSeconds)) return false;

        SetCrystalBalance((int)System.Math.Min(int.MaxValue, (long)GetInt("crystals") + crystals));
        PlayerPrefs.SetInt("lastRewardedAdClaimDay", (int)(now / 86400));
        PlayerPrefs.SetInt("lastRewardedAdClaimSecond", (int)(now % 86400));
        PlayerPrefs.Save();
        return true;
    }

    public void SetInt(string key, int value)
    {
        if (key == "crystals") SetCrystalBalance(value);
        else PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();                  // write now: the phone may close us any time
    }
}
