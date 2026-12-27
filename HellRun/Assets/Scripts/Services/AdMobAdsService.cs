using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

public class AdMobAdsService : MonoBehaviour, IAdsService
{
    private const string TestAdUnitId = "ca-app-pub-3940256099942544/5224354917";

    private RewardedAd rewardedAd;
    private bool showingAd;

    public bool IsRewardedAdReady =>
        !showingAd && rewardedAd != null && rewardedAd.CanShowAd();

    public void InitializeAds()
    {
        MobileAds.Initialize(status =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (this == null) return;
                if (status == null)
                {
                    Debug.LogWarning("Ads initialization failed.");
                    return;
                }

                LoadRewardedAd();
            });
        });
    }

    private void LoadRewardedAd()
    {
        rewardedAd?.Destroy();
        rewardedAd = null;

        RewardedAd.Load(TestAdUnitId, new AdRequest(), (loadedAd, error) =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (this == null)
                {
                    loadedAd?.Destroy();
                    return;
                }

                if (error != null || loadedAd == null)
                {
                    loadedAd?.Destroy();
                    Debug.LogWarning("Ad loading failed: " + error);
                    return;
                }

                rewardedAd = loadedAd;

                rewardedAd.OnAdFullScreenContentClosed += () =>
                    MobileAdsEventExecutor.ExecuteInUpdate(FinishShowingAdAndLoadNext);

                rewardedAd.OnAdFullScreenContentFailed += showError =>
                    MobileAdsEventExecutor.ExecuteInUpdate(() =>
                    {
                        Debug.LogWarning(showError);
                        FinishShowingAdAndLoadNext();
                    });
            });
        });
    }

    public void ShowRewardedAd(Action grantReward)
    {
        if (!IsRewardedAdReady || grantReward == null) return;

        showingAd = true;
        bool rewardGranted = false;

        rewardedAd.Show(reward =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (rewardGranted) return;

                rewardGranted = true;
                grantReward();
            });
        });
    }

    private void FinishShowingAdAndLoadNext()
    {
        if (this == null || !showingAd) return;

        showingAd = false;
        LoadRewardedAd();
    }

    private void OnDestroy()
    {
        rewardedAd?.Destroy();
        rewardedAd = null;
    }
}
