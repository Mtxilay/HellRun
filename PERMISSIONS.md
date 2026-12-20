# Android permissions

Audited on 2026-12-18 against the successful Milestone 8 Android Development build (Unity 6000.6.7f1, Mono, minimum SDK 26, target SDK 36 as resolved by the existing Automatic setting).

The [final merged manifest](recordings/Milestone8/AndroidManifest.xml) contains **five requested permissions**:

| Permission | Added by | Why it is present |
| --- | --- | --- |
| `android.permission.INTERNET` | Unity's generated `unityLibrary` manifest | UGS Authentication, Cloud Save, Remote Config and consent-controlled Analytics use network requests. |
| `android.permission.ACCESS_NETWORK_STATE` | Unity's generated `unityLibrary` manifest | Network reachability checks support offline play and retrying service connections. |
| `android.permission.POST_NOTIFICATIONS` | Mobile Notifications 2.5.0, `mobilenotifications.androidlib` | The optional local return reminder. On Android 13+, the game requests this only after the player answers Yes to its own reminder question. |
| `android.permission.VIBRATE` | Our `Assets/Plugins/Android/HellRun.androidlib/AndroidManifest.xml` | Native `VibrationEffect` feedback for crystal collection, upgrade purchases and chord unlocks. The Settings toggle suppresses all three. This is an install-time permission, without a runtime prompt. |
| `com.ilayfridman.hellrun.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` | `androidx.core:core:1.9.0` | AndroidX's signature-protected permission used to keep compatibility dynamic receivers private to the app. The merged manifest both declares and requests it; it gives no access to personal data and has no user prompt. |

## How ownership was checked

After the Android build, inspected these generated files under `HellRun/`:

- `Library/Bee/Android/Prj/Mono2x/Gradle/launcher/build/intermediates/merged_manifests/debug/processDebugManifest/AndroidManifest.xml`
- `Library/Bee/Android/Prj/Mono2x/Gradle/launcher/build/outputs/logs/manifest-merger-debug-report.txt`

The merger report attributes INTERNET and ACCESS_NETWORK_STATE to `:unityLibrary`, POST_NOTIFICATIONS to `:unityLibrary:mobilenotifications.androidlib`, VIBRATE to `:unityLibrary:HellRun.androidlib`, and the dynamic-receiver permission to `androidx.core:core:1.9.0`.

No exact-alarm, battery-optimization exception, boot-completed, camera, microphone, location, contacts, storage or advertising-ID permission appears in this build. Reminders use inexact scheduling and device-restart rescheduling is disabled. The audit describes this build; recheck the merged manifest after adding packages or changing build configuration.
