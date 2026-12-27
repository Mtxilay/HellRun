# Android permissions

Audited on **2026-12-27** against the successful Milestone 9 Android Development build.

Build: Unity 6000.6.7f1, IL2CPP, ARMv7 and ARM64, version 1.0.1, Android version code 1, minimum API 26 and target API 36.

Evidence:

- [Final merged manifest](recordings/Milestone9/AndroidManifest.xml)
- [Manifest merger report](recordings/Milestone9/manifest-merger-debug-report.txt)

The final merged manifest requests **11 permissions**.

## Requested permissions

| Permission | Added by | Why it is present |
| --- | --- | --- |
| `android.permission.INTERNET` | Unity's generated unityLibrary manifest; also requested by Google Ads dependencies | Network access for UGS and ad requests. |
| `android.permission.ACCESS_NETWORK_STATE` | Unity's generated unityLibrary manifest; also requested by Google Ads dependencies | Network-state checks used by Unity and SDK networking. |
| `com.google.android.gms.permission.AD_ID` | Google `play-services-ads-api:25.6.0`; also merged from Ads Identifier and Measurement dependencies | Advertising ID access for the advertising SDK. |
| `android.permission.ACCESS_ADSERVICES_AD_ID` | Google `play-services-ads-api:25.6.0` | Access to the Android AdServices advertising-ID API on supported devices. |
| `android.permission.ACCESS_ADSERVICES_ATTRIBUTION` | Google `play-services-ads-api:25.6.0` | Android AdServices attribution-reporting support. |
| `android.permission.ACCESS_ADSERVICES_TOPICS` | Google `play-services-ads-api:25.6.0` | Android AdServices Topics API support. |
| `android.permission.WAKE_LOCK` | Google `play-services-measurement-sdk-api:20.1.2`; also merged from WorkManager 2.7.0 | Allows dependency-managed background work to keep the CPU awake while necessary. |
| `android.permission.FOREGROUND_SERVICE` | AndroidX `work-runtime:2.7.0` | Supports WorkManager's foreground-service implementation for long-running work. |
| `com.ilayfridman.hellrun.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` | AndroidX `core:1.10.1` | Signature-protected permission used to keep compatibility dynamic receivers private to the app. |
| `android.permission.POST_NOTIFICATIONS` | Mobile Notifications 2.5.0 | Optional return reminders. On Android 13+, the game requests permission after the player accepts its own reminder question. |
| `android.permission.VIBRATE` | Our HellRun.androidlib Android manifest | Native vibration feedback, controlled by the Settings vibration toggle. |

A permission's presence shows that the package declares the capability. It does not prove that every related API was used during the recorded test.

## Changes since Milestone 8

The previous audited build requested five permissions. Adding Google Mobile Ads introduced six more: advertising ID, the three AdServices permissions, WAKE_LOCK and FOREGROUND_SERVICE.

The AndroidX dynamic-receiver permission remains present, with its source now resolved to core 1.10.1.

## Other SDK manifest entries

The Ads SDK also adds ad activities, initialization components and package-visibility queries.

Queries mentioning browser, SMS, dialer or calendar intents are package-visibility declarations. They do not grant SMS, phone or calendar permissions.

RECEIVE_BOOT_COMPLETED appears in the merger report as a removed permission and is not requested by the final manifest.

## Audit source

The copied evidence comes from:

`HellRun/Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/merged_manifests/debug/processDebugManifest/AndroidManifest.xml`

and:

`HellRun/Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/outputs/logs/manifest-merger-debug-report.txt`

The earlier Milestone 8 manifest remains available under recordings/Milestone8.
