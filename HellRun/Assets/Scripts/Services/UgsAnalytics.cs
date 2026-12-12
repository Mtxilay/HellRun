using System;
using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.UnityConsent;

public class UgsAnalytics : IAnalyticsService
{
    private string assignmentId = "local";
    private float speedGrowth = 1.1f;

    public void SetConsent(bool enabled)
    {
        var consent = EndUserConsent.GetConsentState();
        consent.AnalyticsIntent = enabled ? ConsentStatus.Granted : ConsentStatus.Denied;
        EndUserConsent.SetConsentState(consent);
        if (enabled && UnityServices.State == ServicesInitializationState.Initialized)
            ConfigAssigned(assignmentId, speedGrowth);
    }

    public void RunStarted(int guitarId, int damageLevel, int durabilityLevel)
    {
        Record(new RunStartedEvent(guitarId, damageLevel, durabilityLevel, assignmentId, speedGrowth));
    }

    public void RunEnded(int durationSec, int kills, int crystals, string reason)
    {
        Record(new RunEndedEvent(durationSec, kills, crystals, assignmentId, speedGrowth, reason));
    }

    public void ShopOpened(string source)
    {
        Record(new ShopOpenedEvent(source, assignmentId, speedGrowth));
    }

    public void UpgradeBought(int guitarId, string type, int level, int price, int crystalsLeft)
    {
        Record(new UpgradeBoughtEvent(guitarId, type, level, price, crystalsLeft, assignmentId, speedGrowth));
    }

    public void ConfigAssigned(string id, float growth)
    {
        assignmentId = string.IsNullOrEmpty(id) ? "local" : id;
        speedGrowth = growth;
        Record(new ConfigAssignedEvent(assignmentId, speedGrowth));
    }

    private static void Record(Unity.Services.Analytics.Event analyticsEvent)
    {
        if (UnityServices.State != ServicesInitializationState.Initialized ||
            EndUserConsent.GetConsentState().AnalyticsIntent != ConsentStatus.Granted)
            return;
        try
        {
            AnalyticsService.Instance.RecordEvent(analyticsEvent);
        }
        catch (Exception e)
        {
            // Analytics failure must not interrupt a run or a completed purchase.
            Debug.LogWarning($"Analytics event unavailable: {e.Message}");
        }
    }
}
