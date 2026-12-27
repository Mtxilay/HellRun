using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class AdBadge : MonoBehaviour
{
    [SerializeField] private TMP_Text countdownText;
    [SerializeField, Min(1)] private int waitingTimeSeconds = 86400;
    private Button watchAdButton;

    private static readonly DateTime UtcEpoch =
        new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private void Awake()
    {
        watchAdButton = GetComponent<Button>();
    }

    private void OnEnable()
    {
        TimeManager.TimeUpdated += UpdateCooldownDisplay;
        UpdateCooldownDisplay();
    }

    private void OnDisable()
    {
        TimeManager.TimeUpdated -= UpdateCooldownDisplay;
    }

    private TimeSpan GetRemainingCooldown()
    {
        int lastDay = Services.Save.GetInt("lastRewardedAdClaimDay", -1);
        if (lastDay < 0) return TimeSpan.Zero;

        int lastSecond = Services.Save.GetInt("lastRewardedAdClaimSecond");
        DateTime lastClaim = UtcEpoch.AddDays(lastDay).AddSeconds(lastSecond);
        return lastClaim.AddSeconds(waitingTimeSeconds) - DateTime.UtcNow;
    }

    private void UpdateCooldownDisplay()
    {
        if (Services.Save == null || Services.Config == null || Services.Ads == null)
        {
            watchAdButton.interactable = false;
            if (countdownText != null) countdownText.text = "LOADING...";
            return;
        }

        TimeSpan remaining = GetRemainingCooldown();
        bool waiting = remaining > TimeSpan.Zero;
        bool adReady = Services.Ads.IsRewardedAdReady;

        watchAdButton.interactable = !waiting && adReady;

        if (countdownText == null) return;

        if (waiting)
        {
            long seconds = (long)Math.Ceiling(remaining.TotalSeconds);
            countdownText.text = $"{seconds / 3600:00}:{seconds / 60 % 60:00}:{seconds % 60:00}";
        }
        else
        {
            countdownText.text = adReady
                ? $"{Services.Config.Economy.GetRewardedAdCrystals()} crystals"
                : "LOADING AD...";
        }
    }

    public void WatchAdForCrystals()
    {
        UpdateCooldownDisplay();
        if (!watchAdButton.interactable) return;

        int reward = Services.Config.Economy.GetRewardedAdCrystals();
        Services.Ads.ShowRewardedAd(() => GrantCrystalReward(reward));
        watchAdButton.interactable = false;
    }

    private async void GrantCrystalReward(int crystals)
    {
        if (!Services.Save.ClaimAdReward(crystals, DateTime.UtcNow, waitingTimeSeconds))
            return;

        if (this != null) UpdateCooldownDisplay();
        await Services.Save.FlushAsync();
    }
}
