# Hell Run

**Team:** Ilay Fridman
**Course:** Mobile Game Development, Shenkar

## The game in one sentence
A portrait combat runner: dodge demons, fire color-matched guitar attacks, collect crystals and upgrade the guitar between runs.

## How to open and build
1. Open the nested `HellRun/` project in Unity **6000.6.7f1**, as recorded in `ProjectSettings/ProjectVersion.txt`.
2. File → Build Profiles → Android → Switch Platform.
3. Build and run on an Android phone.

Start play from `Assets/Scenes/BootStrap.unity` so services load before Home. The current scope is one endless area; rhythm timing, bosses and three distinct areas are future work, as described in [pitch.md](pitch.md).

**Android compatibility exception:** minimum API **26** is retained for the LG Q7 test phone rather than the lecturer's requested API 29. Target API remains Unity's Automatic setting, which resolved to 36 in the Milestone 8 audited build. Minimum and target API serve different purposes.

## Repo map
| File | What it is |
| --- | --- |
| `pitch.md` | One-page pitch of the game |
| `DECISIONS.md` | Every real decision the team made, and why |
| `AGENTS.md` | Context for AI coding tools: architecture, rules, conventions |
| [CREDITS.md](CREDITS.md) | Asset authors, AI assistance and source details still awaiting confirmation |
| [PERMISSIONS.md](PERMISSIONS.md) | Permissions in the audited Android manifest and who added them |
| [INTEGRATION.md](INTEGRATION.md) | Google Mobile Ads setup, versions and integration correction |
| [PERFORMANCE.md](PERFORMANCE.md) | Measured LG Q7 performance comparisons |
| [EVENTS.md](EVENTS.md) | Analytics events, parameters and funnel |

## Economy and evidence

[Hell Run Economy Sheet](https://docs.google.com/spreadsheets/d/1xlxImJrkakpA8mQCSBSH1ui8sPV1RwyWCuFl9BrWrYw/edit?gid=2000618970#gid=2000618970) — link viewing enabled and verified on 2026-12-24. Runtime defaults live in `EconomyConfig.asset`; the code calculates upgrade costs from the base cost and growth curve, saves separate damage/durability levels and awards collected crystals when a run ends in death.

- Milestone 5: [performance measurements and screenshots](PERFORMANCE.md).
- Milestone 6: [before uninstall](recordings/Before%20Uninstall.MOV) and [after reinstall](recordings/After%20Reinstall.MOV).
- Milestone 7: [received events](recordings/Milestone7/event-browser.png) and [working funnel](recordings/Milestone7/funnel.png).
- Milestone 8: [crystal recovery video](recordings/Milestone8/crystal-recovery-2x.mp4) and [return notification](recordings/Milestone8/notification.jpg).
- Milestone 9: [successful rewarded-ad phone recording](recordings/Milestone9/rewarded-ad.MOV).

Earlier milestone videos mentioned in the lecturer's feedback have not been recovered here; the links above identify the evidence actually stored in this repo.

Feedback corrections are developed on `feedback-fixes`. Open a pull request before merging on GitHub; keep the submitted milestone branches unchanged.

### Feedback fixes — 2026-12-24

Updated the pitch and AGENTS architecture to reflect the current game. Home and Level now both use a 1080×1920 Canvas Scaler reference. Home's existing layout and safe-area component are preserved; upgrade cards use Bloodlines UI artwork with readable text. Level's Settings target is 260×140; its five chord targets are 250×250 in reference-canvas units. Small Settings/account buttons were raised to at least 140 units high. All six Android adaptive-icon slots use the existing guitar artwork over the Bloodlines background.

Editor review: Home, upgrades, Settings and Level checked; no Console errors. The saved balance stayed at 325 during the UI review; no upgrade was bought or run reward earned. These are current Editor screenshots, not replacements for required phone videos:

- [Home and crystal balance](recordings/FeedbackFixes/home.png)
- [Guitar upgrades](recordings/FeedbackFixes/upgrades.png)
- [Level HUD and chord buttons](recordings/FeedbackFixes/level.png)

Original asset-source/license details still awaiting confirmation are listed explicitly in [CREDITS.md](CREDITS.md). Rebuild Android to apply the app icon and scene changes on the phone.

The upgrade Scroll View stretches inside its parent with padding; cards use normal UI dimensions at scale 1, a Vertical Layout Group and a Content Size Fitter. Settings backgrounds fill the screen while their controls stay inside the safe area; Home keeps its account menu and Level keeps its shorter menu.

Combat now allows eight shots without a matching-color hit before a 0.5-second cooldown. A matching hit resets both the counter and cooldown across all chord buttons; wrong-color hits deal 20% damage. During cooldown the buttons dim and a large orange-red COOLDOWN label pulses below them, inside the safe area. These later changes compiled without errors, but gameplay and the revised scroll layout await Ilay's manual check; no Play-mode tests were run for them.

### Guitars and music — 2026-12-25

The collection shows Basic Guitar and Hellfire Guitar once each. Hellfire starts locked at **2,000 crystals**, with **150 base damage and 150 durability**. Edit its `purchasePrice`, base stats, upgrade increments and picture in `HellRun/Assets/Scripts/Game/Player/Guitars/HellfireGuitar.asset`. Buying saves the unlock and equips it; owned guitars can be selected freely from their cards. Each guitar keeps separate upgrade levels, and the next run loads the saved selection.

Add music files to **`HellRun/Assets/Resources/Music/`**, then rebuild Android to include them. The `RandomMusic` component on Level's existing music AudioSource chooses a random song at run start and plays another when it ends. With multiple songs it avoids an immediate repeat; with one song it repeats that song. Keep music imports set to **Streaming**. Settings still controls the same AudioSource and music volume.

The playlist contains the existing Chiptune Anime Rock Fusion track plus Ilay's four supplied MP3s. The Metallica cover is removed from the current project. No audio was downloaded from YouTube. Track credits and outstanding source/license records are in [CREDITS.md](CREDITS.md). Purchase/equip flow and track transitions await Ilay's manual testing; no Play-mode tests were run for these changes.

## Milestone 9: a rewarded ad

Branch: `milestone-9`.

Google Mobile Ads Unity SDK **11.8.0** is installed through OpenUPM and pinned in the package manifest and lock file. The game uses Google's sample Android app ID and rewarded test-ad unit.

Bootstrap initializes `IAdsService`: `AdMobAdsService` on Android and `DummyAdsService` in the Editor. The Editor dummy simulates a successful ad without displaying an ad screen.

### Home reward badge

The optional Watch & Earn badge is disabled until an ad is ready and its cooldown has expired. Its Button calls `AdBadge.WatchAdForCrystals` through the Inspector.

Crystals are awarded only from Google's reward callback. The reward and claim time are saved together, and the Home balance refreshes afterward. Closing or failing to show an ad does not award crystals. The service releases the used ad and requests another.

Rewards scale with lifetime crystals earned, including crystals already spent. Results round down to multiples of 10 and stay within the configured maximum. Existing saves start lifetime tracking from their current balance; earlier spending cannot be reconstructed accurately.

These settings are configurable through UGS Remote Config in `development`:

| Key | Type | Local default |
| --- | --- | --- |
| `adRewardBaseCrystals` | Integer | 25 |
| `adRewardLifetimePercent` | Float | 1.0 |
| `adRewardMaxCrystals` | Integer | 300 |

With these defaults, the reward is 25 plus 1% of lifetime earnings, capped at 300, then rounded down to a multiple of 10. Ilay published the reward keys and confirmed a maximum of 300 in UGS. Restart from Bootstrap to fetch published changes.

The normal cooldown is **86,400 seconds after a successful reward**. `Waiting Time Seconds` is editable on AdBadge for testing. A single persistent TimeManager broadcasts a tick each second; the badge calculates its own remaining time from the saved UTC claim time.

### Build and phone evidence

The Android Development build succeeded on **2026-12-27**, using Unity **6000.6.7f1**, IL2CPP, ARMv7 and ARM64. Its visible version is **1.0.1**, Android version code **1**, minimum API **26**, and target API **36**.

[Successful rewarded-ad phone recording](recordings/Milestone9/rewarded-ad.MOV) - original recording supplied by Ilay, 18.91 seconds.

Ilay confirmed that the recording demonstrates a successful phone ad and reward callback. The recording used a shortened test cooldown; the committed Home scene restores the normal 24-hour cooldown. Rebuild to apply that restored cooldown to the phone.

Compilation passed. Early-close behavior, offline ad loading and cooldown persistence after restart have not been independently verified for this milestone.

On **2026-12-29**, Ilay supplied a successful clean-pull verification from a second Windows 10 Pro computer: Unity **6000.6.7f1**, commit **5333f7e2**, packages resolved, **0 C# errors**, and an Android APK built with **0 errors and 25 warnings**. The supplied report identifies an **ASUS desktop**; the assignment calls it a second laptop. See the [verification report and build logs](recordings/Milestone9/clean-build/verification.md).

See [INTEGRATION.md](INTEGRATION.md) for installation and SDK details, and [PERMISSIONS.md](PERMISSIONS.md) for the final merged-manifest audit.

## Architecture 14.11.26:

<img width="716" height="522" alt="HellRunArch141126" src="https://github.com/user-attachments/assets/22596c35-35dd-4389-a54d-5f3829ea419d" />

## Milestone 8: when the phone interrupts

Branch: `milestone-8`. Due: 2026-12-31 at 23:59.

### Saving and returning

Bootstrap saves locally on `OnApplicationFocus(false)` and `OnApplicationPause(true)`. Run crystals remain a local checkpoint until death; they are not uploaded as an unfinished run. If the process was killed, startup treats that checkpoint as death, awards its crystals once and opens Home. Awarding and clearing the checkpoint share one local save snapshot, preventing a second award after another restart. Cloud sync follows in the foreground. A menu exit still discards unawarded run crystals.

An interruption during Level opens its existing Settings/pause screen and stops game time. Returning does not resume automatically: the player presses Resume. Movement, spawning, rage and attack timers use Unity game time (`Time.deltaTime`, `Time.time` or scaled waits), rather than a wall-clock countdown.

### Reminder and haptics

Mobile Notifications 2.5.0 registers a `reminders` channel at startup without requesting permission. After the first completed run, Home asks **Want a reminder?**. Only **Yes, remind me** invokes Android's permission request. **Not now** dismisses it without a system request. Reminders default off; the Settings button can turn them off or open the question again.

The notification photo was captured using the temporary 10-second test mode. `AndroidNotificationService.TestReminder` is now **false** in source, restoring the normal rule below. Rebuild and install to apply that restored timing to the phone; the earlier test APK still uses its compiled test setting.

Leaving schedules one notification, 24 hours later, within 09:00–22:00 local time: **Ready for another run? / Your guitar is waiting in Hell.** A fixed notification ID replaces an earlier reminder, and return/startup cancels it. Scheduling is inexact; no exact-alarm or battery-optimization exception is requested. The package processes the existing guitar icon into its white small-icon resource.

`IHapticsService` routes crystal collection, a successful upgrade and a chord unlock to `AndroidHaptics`. Android calls `VibrationEffect` and `Vibrator.vibrate` through JNI; API 29+ uses predefined effects and API 26–28 uses short pulses/waveforms. `LogHaptics` supports Editor checks. The saved Vibration toggle is available inside Home and Level Settings and suppresses all three moments.

### Verification and required phone evidence

- 17 isolated assertions passed for checkpoint recovery, single awards, owner isolation, menu exits and awake-hour boundaries.
- 27 Play-mode assertions passed for interruption saves, pause/Resume, duplicate callbacks, three haptic hooks and the Yes/Not now reminder flow. Tests used in-memory saves and restored the original preferences/services.
- Portrait settings and the reminder question were visually checked; font sizes, checkbox styling and question size were adjusted using the existing theme.
- Home and Level Settings show the app version and the first eight characters of Unity's per-build GUID below the player ID. Compare that label when installing APKs to distinguish an older build; the Editor is labelled EDITOR.
- The latest Android Development test build succeeded on 2026-12-20 with 0 errors (13 warnings), labelled `V1.0 | BUILD 04A6801C`. APK: `HellRun/Builds/Milestone8/HellRun.apk` (about 85 MiB; ignored by Git). This test APK predates resetting `TestReminder` to false; the final normal-timing APK needs rebuilding.
- [PERMISSIONS.md](PERMISSIONS.md) documents all five permissions and their owners, using the saved [final merged manifest](recordings/Milestone8/AndroidManifest.xml) and the build's merger report.
- Ilay supplied the real-phone recovery recording and notification photo on 2026-12-20. The recording shows the starting Home balance, crystals collected during a run, removal from Recent Apps, relaunch and the increased Home balance. The notification photo shows HellRun's **Ready for another run? / Your guitar is waiting in Hell.** reminder.

### Phone evidence

- [Crystal recovery video — 2x speed, 28.8 seconds](recordings/Milestone8/crystal-recovery-2x.mp4). The complete recording is retimed, without cutting out the kill/relaunch sequence. Original source: `IMG_0130.MOV` (57.62 seconds).
- Notification photo, converted from `IMG_0129.HEIC` to JPEG for viewing in README; the full photo is preserved as requested:

<img src="recordings/Milestone8/notification.jpg" width="480" alt="HellRun return reminder displayed on the Android phone" />

The notification permission dialog is available on Android 13+; older phones can show reminders after the game's own opt-in without that system dialog. The photo confirms delivery with the short test delay. The three native vibration effects and the Vibration toggle still need phone confirmation; their strength cannot be verified from this recording.

## Milestone 7: analytics and difficulty override

Branch: `milestone-7`. Due: 2026-12-17 at 23:59. Runtime and Dashboard testing use **development**.

[EVENTS.md](EVENTS.md) defines the five custom events, typed parameters, questions and funnel. The code adds three plain C# files in `Assets/Scripts/Services`: `IAnalyticsService`, `UgsAnalytics`, and `AnalyticsEvents`. Gameplay and menu scripts call only `Services.Analytics`; SDK calls remain inside the adapter. Events run at state changes and successful transactions, never in `Update()` or on every crystal pickup.

### Sharing consent

The existing Home Settings Share Data control is wired through `SettingsMenu`. Sharing defaults to **off** and the choice is saved locally as `analyticsEnabled`, separate from cloud progress. Bootstrap restores `AnalyticsIntent` before initializing UGS. Opting in records the current config assignment; opting out stops further recording through the SDK. It does not request deletion of previously collected data. The Level settings panel does not yet contain the user-added Home checkbox.

### Difficulty test

Remote Config now includes `runSpeedGrowth` (**Float**, default `1.1`). `LevelManager` uses the fetched value for movement growth and shorter maximum spawn intervals, keeping the existing speed cap and minimum spawn interval. Offline/default config uses `1.1`. Every custom event includes the applied `assignment_id` and `run_speed_growth`.

The development Game Override **Lessen Difficulty** targets all players with 50% rollout and sets `runSpeedGrowth` to `1.05`. Statistical A/B testing is off for this class exercise. Ilay created and enabled it. The hypothesis, goal and guard are recorded in [DECISIONS.md](DECISIONS.md). Team test traffic proves the configuration flow, not statistical significance.

`run_ended` includes `end_reason = death` or `quit_to_menu`. One shared ending guard prevents death followed by Home navigation from sending two events. The existing reward policy still credits run crystals only on death. Custom app-close/kill tracking was deliberately dropped: normal session closure uses the SDK's standard `gameEnded`, and abrupt termination can appear as a funnel drop-off. No run checkpoints or app-kill recovery are added.

### Verification and evidence

Verified in the Editor on 2026-12-12:

- 35 isolated assertions: all five event schemas and parameter types (including String `end_reason`), sharing preference persistence, successful purchase values, and no events for rejected purchases.
- 30 Play-mode assertions: easier config applied to movement/spawning, existing limits preserved, death/menu endings captured once with their reasons, paused time excluded, death crystals saved, no crystal award on menu exit, Home-only navigation ignored, and shop/purchase hooks working. In-memory test saves preserved the real player's progress.
- Real pointer clicks switched Share Data on and off, persisted the choice and changed the SDK consent state. The checkbox is within the tested portrait safe area, has visible on/off states, and the settings menu resumes correctly.
- Live development fetch first returned the `1.1` control default, then returned `1.05` with an assignment ID after the override was enabled. The default key was deployed with the Unity UGS CLI. Editor consent/audio preferences and temporary background-play settings were restored after testing.
- Compilation succeeds. The final fresh Play session reports zero console errors; the pre-existing obsolete object-search warning remains.

Dashboard verification on 2026-12-12:

1. All five matching custom event definitions are enabled in Analytics > Event Manager, in **development**. The original `run_started` definition was copied from production; its production definition is preserved.
2. The **1.05** override is enabled. Ilay's received events contain `run_speed_growth = 1.04999995231628` (the floating-point representation of `1.05`) and a populated `assignment_id`, confirming that the override reached the game.
3. The Event Browser screenshot below shows all five custom event names arriving: `config_assigned`, `run_started`, `run_ended`, `shop_opened`, and `upgrade_bought`. Ilay inspected the event data and confirmed the parameters are present. The shared `run_ended` payload correctly reports `end_reason = quit_to_menu`; the matching `run_started` includes guitar 1, damage level 2 and durability level 0. The screenshot also shows the SDK's standard `gameEnded`.
4. The funnel screenshot shows **one user completing all four steps**, with **100% completion** and no recorded drop-offs. It counts players converting across runs, not a purchase required after every run. This verifies the funnel works; one test user does not establish player behavior or a difficulty improvement.

The Event Browser and funnel evidence are included below. Android and additional-identity checks have not been performed for Milestone 7.

![Milestone 7 Event Browser showing all five custom events](recordings/Milestone7/event-browser.png)

![Milestone 7 funnel showing one user completing all four steps](recordings/Milestone7/funnel.png)

## Milestone 6: backend and data flow v2

Unity Gaming Services project: `HellRun` (`ef97acae-30af-4644-bcdf-91acfddd07be`). All runtime service calls use the `development` environment.

Packages: Authentication 3.9.0, Cloud Save 3.4.2, Remote Config 4.3.0, and their Services Core dependency.

```mermaid
flowchart TD
    Boot[Bootstrap] --> Auth[UGS initialization and anonymous sign-in]
    Auth --> Save[CloudSaveService / ISaveService]
    Auth --> Config[ScriptableObjectConfigService / IConfigService]
    Save <--> Local[Per-player local PlayerPrefs cache]
    Save <--> Cloud[Cloud Save: progress]
    Config --> Defaults[Runtime copy of EconomyConfig defaults]
    Remote[Remote Config: development] --> Config
    Save --> Home[Home and guitar upgrades]
    Config --> Home
    Home --> Run[Level: collect crystals]
    Run --> Death[Death: add run crystals to saved balance]
    Death --> Checkpoint[Request cloud upload]
    Home --> Purchase[Successful upgrade purchase]
    Purchase --> Checkpoint
    Checkpoint --> Save
    Settings[Settings: Player ID and account controls] --> Auth
```

### Startup and progress

Start from `Assets/Scenes/BootStrap.unity`. Bootstrap signs in, loads progress and fetches economy values before opening Home. Network waits are bounded; offline play uses the local save and economy defaults. An existing anonymous session is reused on the next launch.

`CloudSaveService` implements the existing `GetInt`/`SetInt` interface. Progress includes crystals, the selected guitar, guitar unlocks, and separate damage/durability upgrade levels. Existing PlayerPrefs progress is migrated once, using the guitar assets assigned to Bootstrap.

Each change is written immediately to a per-player JSON string in PlayerPrefs. A pending-upload flag survives app restarts. Uploads are requested after death and successful upgrade purchases; pending changes retry on the next checkpoint, launch, or return to the app. No cloud request runs in `Update()` or on each crystal pickup. Music, SFX and vibration preferences stay local to the device.

Cloud Save contains one `progress` snapshot. The last successful upload wins as a whole; simultaneous play on two devices can replace another device's progress. We do not merge currency using the maximum balance because that could restore crystals already spent. A new account session loads its own cache/cloud progress rather than uploading the previous guest's progress. A slow upload cannot mark newer local changes as uploaded.

### Accounts and recovery

In the Unity Dashboard, enable **Authentication > Username & Password** for this project. Home Settings provides Create Account and Sign In, plus the Player ID and sync status. Create Account links credentials to the current anonymous player. Sign In restores an existing account and reloads Home. Passwords are masked and are not saved by game code.

In Level Settings, Player ID and sync status remain visible; account switching is restricted to Home. Clearing app storage removes anonymous credentials, so an anonymous-only player cannot recover that identity afterward. Link an account and successfully sync before reinstalling.

### Remote economy

The deployment file is `HellRun/Assets/Scripts/Services/Economy.rc`:

| Key | Type | Local default |
| --- | --- | --- |
| `crystalsPerMonster` | Integer | 5 |
| `upgradeBaseCost` | Integer | 100 |
| `upgradeGrowth` | Float | 1.35 |

Publish changes to **development**, then fully close and reopen the game to fetch them without rebuilding. Invalid values keep their local defaults. Remote values modify a runtime copy and do not rewrite the source ScriptableObject asset.

### Verification and submission

- Editor startup: anonymous sign-in authorized, cloud loading succeeded, and the three remote defaults were fetched.
- Local-cache checks: pending changes survive a new service instance and clear after successful upload; unchanged values do not trigger another save.
- Account-recovery test: 31 Editor checks passed using isolated test players. Linking kept the same Player ID; after removing only the test cache and starting a new guest, username/password sign-in restored crystals and both guitar upgrade levels. Wrong-password rejection retained the previous session. Progress changed during an upload triggered a follow-up upload with the latest snapshot. The original player was restored afterward.
- Live Remote Config check: published upgrade cost 101 was fetched into a runtime copy while the source asset stayed at 100. The published default was restored to 100. Allow time for published changes to propagate before checking a fresh fetch.
- Settings layout: safe-area bounds checked at three available portrait heights.
- Android Development APK built successfully on 2026-12-10 using the existing Mono/Android configuration: `HellRun/Builds/Milestone6/HellRun-streaming.apk`. This version streams the background music. Final build: 0 errors, 13 warnings (SDK source-list download warnings and the existing obsolete object-search call). Build outputs are ignored by Git.
- Phone checks still required: airplane-mode startup/play, offline earnings followed by online sync, and app restart.
- Record the required **30-60 second video: reinstall -> sign in -> progress restored**. Record only after verifying the account has synced. Test credentials/passwords must not appear in the video or repository.
- Submit the `milestone-6` branch and the team/repository link as required by the assignment.

### Phone recordings

- [Before uninstall](recordings/Before%20Uninstall.MOV) — 22.21 seconds.
- [After reinstall](recordings/After%20Reinstall.MOV) — 43.55 seconds.

Both original clips are stored in `recordings/` through Git LFS. Their combined duration is 65.76 seconds; trim the combined submission to the required 30-60 seconds.

Phone test predictions (record the actual results when testing):

| Test | Prediction | Phone result |
| --- | --- | --- |
| Start in airplane mode | Home opens and cached progress is playable. | Pending |
| Earn crystals offline, then finish another run online | Both runs are retained locally and uploaded at the next successful checkpoint. | Pending |
| Force-close and reopen | Same cached player and progress. | Pending |
| Clear storage while anonymous | A new player identity, without the previous guest's progress. | Pending |
| Reinstall, then sign into the linked account | The original Player ID, crystals and upgrades return. | Recordings supplied above |
| Use one account on two phones | The last successful complete snapshot wins; independent saves are not merged. | Pending |

