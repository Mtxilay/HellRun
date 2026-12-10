# Hell Run

**Team:** Ilay Fridman
**Course:** Mobile Game Development, Shenkar

## The game in one sentence
A fast paced rouge like endless runner where the player tries to escape hell using the epic power of metal

## How to open and build
1. Open the project in Unity 6 LTS (the exact version is on Moodle).
2. File → Build Profiles → Android → Switch Platform.
3. Build and run on an Android phone.

## Repo map
| File | What it is |
| --- | --- |
| `pitch.md` | One-page pitch of the game |
| `DECISIONS.md` | Every real decision the team made, and why |
| `AGENTS.md` | Context for AI coding tools: architecture, rules, conventions |

## Architecture 14.11.26:

<img width="716" height="522" alt="HellRunArch141126" src="https://github.com/user-attachments/assets/22596c35-35dd-4389-a54d-5f3829ea419d" />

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

