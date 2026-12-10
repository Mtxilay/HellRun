# Decision log

## 2026-12-05 — Distinct chord monster and projectile artwork

Chose: E uses a green cyclops, B a purple bat demon, and A an amber rock demon, with small/big idle and attack states. Keep D/G original artwork. Add green comet, purple crystal-bolt and amber flame-bolt player projectiles; big monsters use matching chord projectile colors through a sprite override on their existing attacker, preserving the shared projectile prefab settings and rotation. Ilay approved generated sprite sheets rather than a new recoloring shader; original source images and existing behavior/hitboxes stay intact.
AI: generates and imports the approved visual variants and tests the complete run progression afterward.
Who: Ilay Fridman.

## 2026-12-05 — Per-run chord unlocks and combat sound effects

Chose: D/G start unlocked; E unlocks at 100 kills, B at 300, A at 500. All reset each run. Locked buttons stay visible, darkened and disabled, and the attack code also blocks locked chords. New chord colors enter the encounter pool only once unlocked. A separate two-second notification announces unlocks without replacing the double-damage banner. Reuse existing monster prefab families with recolored idle/attack sprite copies; Ilay chose copies rather than a new shader. Add monster-hit, player-hit and fireball-launch MP3s using one AudioSource on the existing LevelManager; guitar audio remains outside the project.
AI: implements the approved plan using existing scripts and one new ChordButtonsUI component.
Who: Ilay Fridman.

## 2026-12-05 — Chord buttons D, E, G, A, B

Chose: replace the F chord slot with B and support A, keeping the existing numeric values of D/E/G so monster chord assignments stay intact. Use D, E, G, A, B as the requested chord set for the Drop-D guitar theme. Match the upper-row button sizes and visual settings to the existing 250 x 250 lower-row buttons, and wire every chord to its corresponding attack. Reuse the existing blue projectile as a fallback where a chord has no dedicated artwork. Keep audio previews outside the project until approved.
AI: updates the existing enum, projectile sprite lookup, button callbacks, and layout; no new scripts or objects.
Who: Ilay Fridman.

## 2026-12-05 — Remove monster walking animation and its controller

Chose: monsters display their idle sprite while moving, with only windup and strike frames during attacks. Remove the walking loop from MonsterAnimation. Plan to move the remaining attack routine and its sprite/timing references into MonsterAttacker, then delete MonsterAnimation and the eight walking sprites. That prefab-reference migration and deletion are pending because automatic approval review hit the account usage limit; retain the existing controller/prefab wiring until it can be performed through Unity. Preserve monster movement, projectile behavior, and the user-edited UI.
Player correction: taking damage keeps the player's running frames active; the red blinking remains for two seconds, including during double damage. No idle pose on damage.
AI: removes walking behavior and updates the player feedback in existing components; no replacement script or object.
Who: Ilay Fridman.

## 2026-12-05 — Spawn pauses shrink on the level speed curve

Chose: on each LevelManager speed-update tick, divide the generator's maximum encounter pause by the same growth factor used to increase movement speed. Clamp it at Min Spawn Interval. This restores progressively more frequent spawning without a separate curve or timer. With the current scene settings, the tick is every five seconds and the factor is 1.1. Pattern-length spacing remains in place.
AI: restores the requested behavior in the existing LevelManager speed update.
Who: Ilay Fridman.

## 2026-12-05 — Double-damage bonus does not prevent damage

Chose: enlarge the activation banner and label it DOUBLE DAMAGE. Keep automatic activation, the five-second duration, doubling attack damage, fire feedback, and the draining meter. Remove durability protection; enemy attacks still damage the guitar during the bonus, and the existing idle/red-blink hit reaction remains visible over the warm Rage tint.
AI: applies Ilay's revised bonus rules using existing scripts and UI objects.
Who: Ilay Fridman.

## 2026-12-05 — Automatic Rage and continuous monster movement

Chose: Rage starts immediately when its meter fills; remove manual activation and the TAP RAGE prompt. Keep the five-second duration, draining bar, damage bonus, and fire feedback. Monsters continue moving through ranged and melee animations rather than pausing against the scrolling ground. Projectiles preserve their authored prefab rotation; remove the extra 90-degree rotation from the spawn code. Preserve Ilay's updated chord buttons and progress-bar layout.
AI: implements Ilay's corrections in existing components, without adding scripts or objects.
Who: Ilay Fridman.

## 2026-12-05 — Big monster fire projectiles reuse existing attack scripts

Chose: use Ilay's fiery projectile sprite for downward shots from big monsters, with a 2.5-second interval after each attack animation and a short initial delay. Fire only while visible and above the player, using windup/strike frames. Reuse MonsterAttacker for the timer and NormalAttack for projectile travel/impact; no additional attack script or controller object. Small monsters retain contact attacks. At Ilay's request, the fire prefab inherits the player projectile's settings and scale, with only the supplied sprite changed (20 units/second currently). Downward direction is selected in code, and the big monster supplies its 15 damage. Killing a monster during windup cancels its attack; leaving melee contact before the strike avoids that hit.
AI: implements the reuse after Ilay supplied the sprite and requested timed shots.
Who: Ilay Fridman.

## 2026-12-05 — Supplied monster states, larger variants, and hit feedback

Chose: one reusable MonsterAnimation component for idle, two walking frames, attack windup, and strike on all four monsters. Big monsters remain prefab variants of their red/blue originals, use the supplied large artwork, occupy 1.5 lane widths visually and in their hitbox, and start at 150 health and 15 damage rather than the earlier 250/20 prototype. With the existing player hitbox, a middle-lane big monster must be fought; a side-lane big monster can be avoided via the opposite lane.
Chose: show melee windup before dealing contact damage, then remove the monster after its strike. Extend PlayerRunAnimation with a two-second idle/red-blink reaction on actual durability loss; repair events do not trigger it, movement remains available, and blinking does not grant invulnerability. No separate damage-feedback script or extra player object.
UI: use the supplied idle/pressed button states and separate bar frames/fill strips. Keep the existing button hit areas and safe-area hierarchy; do not import unused full/composited bar previews.
AI: implements Ilay's supplied art and requested behavior; tuning remains subject to playtesting.
Who: Ilay Fridman.

## 2026-12-05 — Pixel HUD and visible Rage feedback

Chose: chunky square chord buttons and shaded pixel frames for both progress bars, keeping the existing safe-area hierarchy, button sizes, and hidden chord slots. Use small point-filtered pixel sprites stored in the HUD sprite folder. Show Rage with animated pixel flames, a warm halo/player tint, and a RAGE! banner, while the bar drains over its existing five-second duration. Use a handful of unlit sprite renderers rather than enabling HDR, bloom, or real-time lights on the LG Q7.
AI: implements the visual treatment from Ilay's references; monster animation states will be supplied separately.
Who: Ilay Fridman.

## 2026-12-05 — Encounters and Rage before more chord colors

Options: new monster colors and chord buttons / stronger red and blue monsters and a more varied run.
Chose: stronger red and blue variants first, keeping the two existing buttons. Add randomly selected encounter patterns, repair and Rage pickups, and an activated Rage ability. This gives the player threats, choices, and a payoff without another persistent currency.
Starting Rage tuning: 100 maximum, 10 per kill or 15 for a matching-chord kill, five seconds of double damage and protection from durability damage. These are initial playtest values, not final balance.
Starting content tuning: four encounter templates with mirrored lane placement; split formations after five kills; a 25% chance of replacing a normal monster with its heavy variant after ten kills. Heavy variants start at 250 health, 20 collision damage, and double crystal/Rage rewards. Repair pickups restore 20 durability; Rage pickups give 25 Rage. Monster drops have an 8% repair chance and a 12% Rage chance, in addition to crystals. Reuse existing art for this first pass.
Scope: retain crystals and guitar upgrades; defer rhythm timing, new chord colors, bosses, traps, two-lane enemies, and fire attacks. Ilay explicitly chose to add traps and larger/fire enemies later.
AI: suggested the implementation and initial tuning; Ilay approved this first pass and requested the decision entry.
Who: Ilay Fridman.

## 2026-12-05 — Simple running frames and quick lane slides

Chose: alternate the existing left-foot and right-foot sprites using a small script, with idle restored when animation is disabled. Move between fixed lane targets over roughly 0.12 seconds instead of snapping. Keep the existing sprite size and swipe input. This adds visible movement without an Animator controller or extra dependencies.
AI: implements the script and scene references using the sprites Ilay supplied.
Who: Ilay Fridman.

## 2026-11-28 — Target 30 FPS on Android

Options: target 30 FPS / target 60 FPS.
Chose: 30 FPS, as agreed during LG Q7 testing. A 33.33 ms frame budget is a more realistic target for this phone than the 16.67 ms needed for 60 FPS. Keep Android Optimized Frame Pacing disabled: the recorded gameplay improved from 50.073 ms (20.0 FPS) to 33.402 ms (29.9 FPS) after disabling it. This result applies to the LG Q7 and should be checked on other devices before release.
Implementation: `Application.targetFrameRate = 30` in `HellRun/Assets/Scripts/Game/Crystals/RunCrystalCounter.cs`; `androidUseSwappy: 0` in `HellRun/ProjectSettings/ProjectSettings.asset`.
AI: helped investigate the captures, ran the final phone recording, and drafted the measurements and wording. Ilay chose the target and disabled Optimized Frame Pacing.
Who: Ilay Fridman.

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
