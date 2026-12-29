# Decision log

## 2026-12-27 — Optional rewarded crystals

Chose: place Watch & Earn on Home so it stays optional and never interrupts combat, available every 24 hours after a successful reward. Scale crystals with lifetime earnings, round down to tens, and configure the base, percentage and cap through UGS. The current maximum is 300 crystals. Keep an Inspector cooldown for testing and one shared ticker for countdown displays.
AI: implemented the services and badge; Ilay chose the rules and confirmed the phone ad/reward callback.
Who: Ilay.

## 2026-12-25 — Purchasable second guitar

Chose: Hellfire Guitar starts locked at 2,000 crystals, with 150 base damage and durability. Keep its price, stats and picture in its guitar asset. Buying equips it; switching owned guitars is free and saved.
AI: generated the picture and reused the existing cards/save system; Ilay will playtest.
Who: Ilay.

## 2026-12-25 — Folder-based run music

Chose: `RandomMusic` loads Streaming tracks from `Assets/Resources/Music`, chooses randomly each run and continues with another track when one ends. Avoid consecutive repeats. Remove the Metallica cover and add Ilay's four supplied MP3s; record creators in CREDITS.
AI: implemented the player and imported supplied files; no YouTube audio was downloaded.
Who: Ilay.

## 2026-12-24 — Rapid chord attacks

Chose: allow rapid taps; after eight shots without a matching-color hit, pause shooting for 0.5 seconds. A matching hit resets the shared counter and cooldown. Wrong-color attacks deal 20% damage. This keeps successful combat responsive while limiting blind tapping.
AI: compared roguelite attack rules and updated the existing attack scripts; Ilay will playtest.
Who: Ilay.

## 2026-12-24 — Fix earlier milestone feedback

Chose: address the lecturer's requested fixes from previous milestones on `feedback-fixes`, keeping the Milestone 8 submission unchanged. Update the architecture, scope, credits, evidence links and portrait UI. Focus the pitch on the current combat runner; rhythm, bosses and three areas are future work. Keep minimum API 26 for the LG Q7 instead of the requested API 29, and document this compatibility exception.
AI: reviewed the feedback against the current project and implemented the approved fixes.
Who: Ilay.

## 2026-12-18 — Phone interruptions and reminders

Chose: a killed run counts as death. Save collected crystals locally on focus loss and pause; a fresh launch awards the saved total once and returns Home. A surviving session returns paused. Ask "Want a reminder?" after the first completed run, then request Android permission only after Yes. Schedule one reminder 24 hours after leaving, within 09:00–22:00: "Ready for another run? Your guitar is waiting in Hell." Cancel on return; no repeating reminders. Settings can disable reminders and vibration.
AI: implemented the lifecycle checkpoints and native services; Ilay chose the killed-run reward rule.
Who: Ilay.

## 2026-12-12 — Keep run endings simple

Chose: record death and returning Home with `end_reason`. Use Unity's standard `gameEnded` for normal session closure; skip custom app-kill tracking and recovery for this milestone.
AI: explained the mobile quit-callback limitation; Ilay chose the smaller scope.
Who: Ilay.

## 2026-12-12 — Measure easier run growth

Chose: test `runSpeedGrowth` 1.1 versus 1.05 through the 50% development Game Override "Lessen Difficulty". The same value controls movement acceleration and shorter spawn intervals. Watch average kills per run, split by end reason; guard against average death-run survival falling more than 20%. Observe for seven days without claiming significance from team tests.
AI: suggested the event plan and implementation; Ilay chose the easier value and added the sharing toggle.
Who: Ilay.

## 2026-12-12 — Analytics through one service

Chose: five custom events through `IAnalyticsService`: run start/end, shop opened, upgrade bought and config assigned. Run end already includes earned crystals. Sharing is off by default, saved locally, and controlled by the existing Checkmark.
AI: implemented the approved service wrapper and event hooks.
Who: Ilay.

## 2026-12-10 — Stream background music

Chose: stream the long music track to avoid decoding the whole song at startup. Keep short sound effects decompressed for quick playback.
AI: explained Streaming and compressed the MP3.
Who: Ilay.

## 2026-12-10 — Cloud saves and offline play

Chose: keep progress locally and sync at checkpoints. The last successful cloud upload wins; merging maximum crystal balances could refund spent crystals. Keep caches separate per player.
AI: implemented the service adapters; Ilay approved the plan.
Who: Ilay.

## 2026-12-10 — Android test builds

Chose: API 28 and Mono for test builds on the older LG Q7.
AI: shortened the wording.
Who: Ilay.

## 2026-12-05 — Distinct monster and projectile artwork

Chose: green cyclops for E, purple bat demon for B, and amber rock demon for A. Use matching projectile colors to make enemies easier to recognize.
AI: generated the approved artwork.
Who: Ilay.

## 2026-12-05 — Chord unlocks and combat sounds

Chose: start with D/G; unlock E at 100 kills, B at 300, and A at 500. Reset each run. Unlocks add colors to the random enemy pool. Add hit and fireball sounds; leave guitar audio for later.
AI: implemented the approved logic and sounds.
Who: Ilay.

## 2026-12-05 — Drop-D chord buttons

Chose: D, E, G, A, B, replacing F with B. Make all buttons the same size for easier tapping.
AI: updated the buttons and chord assignments.
Who: Ilay.

## 2026-12-05 — Simpler monster animation

Chose: monsters use idle while moving and animate only their attacks. The player keeps running while blinking red after damage. Removing the old monster controller and unused walking sprites remains pending.
AI: removed the walking behavior and changed player hit feedback.
Who: Ilay.

## 2026-12-05 — Faster spawning as speed increases

Chose: shorten the maximum spawn interval using the same curve as movement speed, stopping at the minimum interval.
AI: updated LevelManager.
Who: Ilay.

## 2026-12-05 — Double damage without protection

Chose: label Rage as DOUBLE DAMAGE and enlarge the banner. Double attack damage for five seconds, but keep durability damage active.
AI: updated the existing Rage logic and UI.
Who: Ilay.

## 2026-12-05 — Automatic Rage and continuous movement

Chose: activate Rage automatically when full. Monsters keep moving while attacking, and projectile rotation comes from the prefab.
AI: updated the existing scripts.
Who: Ilay.

## 2026-12-05 — Big monster fire attacks

Chose: big monsters fire downward every few seconds. Base their projectile prefab on the player's attack and reuse the existing attack scripts.
AI: implemented the attacks using the supplied fire sprite.
Who: Ilay.

## 2026-12-05 — Larger monsters and hit feedback

Chose: base big monsters on the existing red/blue monsters, with wider hitboxes, more health and more damage. Add attack windup and red blinking when the player is hit.
AI: implemented the supplied sprites and feedback.
Who: Ilay.

## 2026-12-05 — Pixel HUD and visible Rage

Chose: square pixel buttons and progress bars. Show Rage with animated fire sprites and a draining bar, keeping the safe area and avoiding expensive lighting effects on the LG Q7.
AI: implemented the UI and fire feedback.
Who: Ilay.

## 2026-12-05 — Encounters and Rage first

Options: more monster colors / more varied encounters and Rage.
Chose: start with random encounter patterns, stronger red/blue monsters, repair/Rage pickups and double damage. Leave rhythm timing, bosses and traps for later.
AI: suggested the first pass; Ilay approved it.
Who: Ilay.

## 2026-12-05 — Running frames and lane slides

Chose: alternate two running sprites and move between lanes in about 0.12 seconds instead of snapping. Keep the implementation simple, without an Animator controller.
AI: implemented the animation and movement.
Who: Ilay.

## 2026-11-28 — Target 30 FPS on Android

Options: 30 FPS / 60 FPS.
Chose: 30 FPS for the LG Q7's 33.33 ms frame budget. Disabling Optimized Frame Pacing improved measured gameplay from 20.0 to 29.9 FPS.
AI: helped profile and compare the results.
Who: Ilay.

Add an entry every time the team makes a real choice: a tool, a design, a trade-off.
About 1–2 entries a week. Newest at the top. Write the reasoning yourselves; AI may fix the wording.

## Template
```
## YYYY-MM-DD — [The decision, in a few words]
Options: [A] / [B] / [C]
Chose: [what] — [why]
AI: [what the AI suggested, and what you did with it — or "not used"]
Who: [name(s)]
```

## Example
```
## 2026-11-20 — Save progress locally first
Options: PlayerPrefs / JSON file / Cloud Save
Chose: JSON file now, Cloud Save later
Why: works offline, easy to move later
AI: suggested a SQLite database — rejected, too heavy for one save file
Who: Yuval
```


## 31/10/2026 — Decided what the game is and how it will be played.
Options: Hell Run / Fantasy Run
Chose: I Chose Hell Run because fantasy run sounds regular, but escaping from hell with metal sounds much more fun
AI: AI mainly helped me organize the idea into a coherent game concept
Who: Ilay

## 11/11/2026 — decided API version is level 36
Options: 37/36
Chose: i chose 36 to allow some supports for older versions
Who: Ilay

## 14/11/2026 — Implemented Services using AI
Options: Code myself/Let AI Code
Chose: i let the ai create the code because that is how the industry works today and i need to practice code reviewing AI
Who: Ilay

## 14/11/2026 — Guitar data saved as assets
Options: save guitars as monobehaviour/c# script/scriptable object
Chose: allwos easy access to data and to create multiple variations of guitars
Who: Ilay
```
