using System;
using System.Collections;
using UnityEngine;

public class DummyAdsService : MonoBehaviour, IAdsService
{
    private bool adsInitialized;
    private bool showingAd;

    public bool IsRewardedAdReady => adsInitialized && !showingAd;

    public void InitializeAds()
    {
        adsInitialized = true;
    }

    public void ShowRewardedAd(Action grantReward)
    {
        if (!IsRewardedAdReady || grantReward == null) return;

        showingAd = true;
        StartCoroutine(SimulateAdAndGrantReward(grantReward));
    }

    private IEnumerator SimulateAdAndGrantReward(Action grantReward)
    {
        yield return new WaitForSecondsRealtime(1f);

        showingAd = false;
        grantReward();
    }
}
