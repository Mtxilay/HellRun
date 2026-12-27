using System;

public interface IAdsService
{
    bool IsRewardedAdReady { get; }
    void InitializeAds();
    void ShowRewardedAd(Action grantReward);
}
