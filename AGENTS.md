# AGENTS.md — context for AI coding tools

AI tools read this file before working on the repo. Keep it short, accurate, and up to date.

If using Claude Code, also create a `CLAUDE.md` containing one line: `@AGENTS.md`.

## The game

Hell Run is a metal-themed, three-lane combat runner for Android, played in portrait mode with one thumb. The player dodges monsters, collects crystals and fires color-matched guitar attacks. Guitar durability ends the run; Rage automatically grants temporary double damage. Kills unlock more chord colors and enemy varieties during each run. Between runs, crystals buy guitars and separate damage and durability upgrades. Basic Guitar is free; Hellfire Guitar starts locked at 2,000 crystals. The current scope is one endless environment; rhythm timing, bosses, traps, additional areas and special guitar abilities are future work.

## Tech

- Engine: Unity 6 LTS, C#
- Target: Android (portrait)
- UI: Bloodlines - Dark UI
- Art style: 8-bit pixel art, strictly top-down 2D

## Architecture

- Scenes: start at `Assets/Scenes/BootStrap.unity`, then Home for menus/upgrades and Level for the run. `ScreenFlow` handles navigation. The persistent `BootStrap` creates services, initializes UGS, loads progress/configuration with bounded network waits, then opens Home.
- Assemblies: `Assets/Scripts/Services/Services.asmdef` contains service interfaces and implementations. `Assets/Scripts/Game/Game.asmdef` references Services for gameplay. `Assets/Scripts/Menu/` uses Unity's default `Assembly-CSharp`; the imported Bloodlines UI has its own assembly.
- Service access: the static `Services` class exposes save, settings, config, analytics, haptics and notifications. `UgsService` initializes Authentication in the `development` environment. Keep SDK calls inside service implementations.
- Persistence: `CloudSaveService` writes per-player local PlayerPrefs snapshots and syncs completed progress to Cloud Save. `RunCrystalCounter` checkpoints unfinished crystals on interruptions; a killed run is awarded once at startup. `SettingsService` stores device preferences through `PlayerPrefsSaveService`.
- Configuration: defaults live in `Assets/Scripts/Services/EconomyConfig.asset`; `ScriptableObjectConfigService` applies Remote Config to a runtime copy. Per-guitar pictures, purchase prices, base stats and upgrade increments live in `GuitarData` assets under `Assets/Scripts/Game/Player/Guitars/`. `MetaManager` purchases/equips guitars and separate saved damage/durability levels; `GuitarCard` displays them. `PlayerGuitar` loads the saved choice from its configured guitar list.
- Gameplay: `LevelManager` controls speed growth, kills and chord unlocks; `MonsterGenerator` spawns encounters. Player scripts handle swipes, lane movement, attacks, durability and Rage. Use scaled game time so Settings can pause the run.
- Music: `RandomMusic` uses the existing Level AudioSource and loads the playlist from `Assets/Resources/Music/`. It chooses a random track at run start and another when it ends, avoiding consecutive repeats where possible. Keep long tracks imported as Streaming.
- Android: `AndroidHaptics` uses JNI; `AndroidNotificationService` schedules the optional reminder. Minimum API 26 is retained for the LG Q7; target API is resolved by Unity's Automatic setting. Do not raise the minimum without checking phone compatibility.

## Rules for AI

- Follow the existing folder structure and naming. Don't create new top-level folders.
- Don't invent APIs. If unsure about an SDK or Unity API, say so and refer to the documentation.
- Don't change Player Settings, package name, API levels, or build settings unless asked.
- Keep changes small and explain what changed and why.
- Never commit secrets (keystores, passwords, API keys).
- Always use the Ponytail plugin when available. Follow its principles of simple, minimal, maintainable code.
- Avoid unnecessary abstractions, dependencies, and overengineering.
- Reuse existing components and Unity functionality when possible.
- Don't implement additional features beyond the requested scope without approval.
- Prioritize color-matched guitar combat; rhythm timing is deferred.

## Conventions

Follow existing naming conventions, code style, and script locations.

Prefer small, focused components with clear responsibilities.

Additional conventions will be defined as development progresses.
