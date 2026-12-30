# Google Mobile Ads integration

Integrated for Milestone 9 on 2026-12-27.

## Versions and installation

- Unity: 6000.6.7f1.
- Google Mobile Ads Unity package: `com.google.ads.mobile`, pinned to 11.8.0.
- External Dependency Manager: 2.1.1.
- Resolved Android Google Mobile Ads library: 25.6.0.
- Resolved User Messaging Platform library: 4.0.0.

The package is installed through the OpenUPM scoped registry:

- Name: OpenUPM.
- URL: https://package.openupm.com.
- Scope: com.google.

The package manifest, lock file, Google settings and Android resolver configuration are included in the repository. Allow Package Manager and the Android dependency resolver to finish before building.

## Test IDs

Android sample app ID:

`ca-app-pub-3940256099942544~3347511713`

Android rewarded test-ad unit:

`ca-app-pub-3940256099942544/5224354917`

The app ID is configured in Google Mobile Ads Settings. The rewarded unit is defined in AdMobAdsService. No real AdMob IDs are used.

## Service flow

Bootstrap creates and initializes the ads service once. Android uses AdMobAdsService; the Editor uses DummyAdsService.

AdMobAdsService uses:

- `MobileAds.Initialize` to initialize the SDK.
- `RewardedAd.Load` to request an ad.
- `CanShowAd` to check availability.
- `Show` with a reward callback.
- Full-screen close/failure events to prepare another ad.
- `Destroy` to release the previous ad.

Callbacks that interact with Unity run through `MobileAdsEventExecutor.ExecuteInUpdate`.

AdBadge handles the button's availability, reward display and cooldown. Google SDK calls remain inside AdMobAdsService. The save service records the crystal reward and claim time together.

## AI integration correction

During implementation, the click was connected both through code using AddListener and through the Button's Inspector On Click entry. That created two invocation paths.

The automatic listener was removed. The final setup uses one Inspector call to `AdBadge.WatchAdForCrystals`. Readiness checks still prevent an unavailable or already-showing ad from being requested.

The relevant line in Unity 6.6's [UnityEvent.Invoke documentation](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Events.UnityEvent.Invoke.html) is: "Invoke all registered callbacks both runtime and persistent." The Inspector binding is persistent, while AddListener registers a runtime callback; keeping one binding avoids the two paths.

An earlier custom callback queue was also replaced with Google's documented `MobileAdsEventExecutor.ExecuteInUpdate` helper. The queue approach was valid, but unnecessary for this project.

## Documentation checked

Checked against the installed SDK and Google's Unity documentation:

- [Setup and installation](https://developers.google.com/admob/unity/quick-start)
- [Rewarded ads](https://developers.google.com/admob/unity/rewarded)
- [Main-thread callback handling](https://developers.google.com/admob/unity/global-settings)

## Verification

The Android Development build succeeded on 2026-12-27. Ilay supplied and confirmed the successful phone ad/reward recording linked from README.

The Editor dummy intentionally displays no ad screen. It waits one second and invokes the reward callback.

The first IL2CPP build attempt failed with "LLVM ERROR: out of memory". A later build succeeded. No specific memory-setting change is claimed as a verified fix.

### Clean-pull verification on a second computer - 2026-12-29

Ilay supplied a fresh-clone verification report and both build logs for `milestone-9` at commit `5333f7e29efbf8d0068bd6625e6a3944e2505181`. On a second Windows 10 Pro computer, Unity 6000.6.7f1 resolved Google Mobile Ads 11.8.0 and External Dependency Manager 2.1.1, compiled with no C# errors, and built the Android APK with **0 errors and 25 warnings**. BuildPipeline.BuildPlayer took **13 minutes 32.12 seconds**.

The report identifies the second machine as an ASUS desktop, not a laptop. It states that no tracked project source fixes were needed and that the temporary Editor build helper was removed afterward. The machine's existing Unity/Android installation and certificate trust setup were reused.

[Verification details and logs](recordings/Milestone9/clean-build/verification.md). Credential/session-related lines were redacted before publishing the logs.
