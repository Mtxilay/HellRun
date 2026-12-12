# Milestone 7: event plan

Environment: `development`. Analytics SDK 6.3.0. Event names and parameter types below must match Event Manager exactly.

The current playable loop is an endless run, death or a return to Home, then guitar upgrades. Record both endings through `run_ended`, distinguished by `end_reason`. Do not report unimplemented bosses or level victories.

| Event | When it is sent | Parameters and types | Question |
| --- | --- | --- | --- |
| `run_started` | Once when Level starts | `guitar_id: int`, `damage_level: int`, `durability_level: int`, `assignment_id: string`, `run_speed_growth: float` | Which guitar upgrades do players enter runs with? |
| `run_ended` | Once on death or return to Home from Settings | `duration_sec: int`, `monsters_killed: int`, `crystals_collected: int`, `end_reason: string` (`death` or `quit_to_menu`), `assignment_id: string`, `run_speed_growth: float` | How long do players play, how many enemies do they defeat, and do they die or leave? |
| `shop_opened` | Each time the guitar collection opens | `source: string` (`home`), `assignment_id: string`, `run_speed_growth: float` | Do players visit upgrades after playing? |
| `upgrade_bought` | After a successful purchase | `guitar_id: int`, `upgrade_type: string` (`damage` or `durability`), `upgrade_level: int`, `price: int`, `crystals_left: int`, `assignment_id: string`, `run_speed_growth: float` | Which upgrades do players buy, and can they afford them? |
| `config_assigned` | After startup config loading finishes | `assignment_id: string`, `run_speed_growth: float` | Which config assignment and difficulty value did the player receive? |

C# `int` maps to Dashboard **Integer**, `float` to **Float**, and `string` to **String**. Automatic SDK identity/session fields are not custom parameters. No usernames, passwords, or other personal details are added.

## Funnel

The ordered funnel in Analytics > Funnels, in `development`, is:

`run_started` -> `run_ended` -> `shop_opened` -> `upgrade_bought`

This measures the path from playing runs to buying an upgrade. It is a player funnel, not a count of every run or transaction; a purchase can follow several runs. Pause time is excluded from `duration_sec`. `crystals_collected` is the run's pickup total; the existing game awards it to the saved balance only on death, so a menu exit does not bank that amount.

Custom app-close and interruption tracking were explicitly dropped on 2026-12-12. Unity Analytics provides the standard `gameEnded` event for normal session closure; abrupt Android termination is not guaranteed to send it. A run closed this way has no custom `run_ended` and appears as a drop-off in this funnel. No analytics checkpoints or app-kill recovery are added.

## Difficulty override

- Remote Config key: `runSpeedGrowth` (**Float**).
- Control/default: `1.1`; easier override: `1.05`, confirmed by Ilay on 2026-12-12.
- Keep the existing speed increase interval and maximum speed. The same growth value also reduces the maximum monster spawn interval, down to its existing minimum.
- Game Override: **Lessen Difficulty**, in `development`, all players, rollout **50%**, `runSpeedGrowth = 1.05`. Ilay enabled it on 2026-12-12. Statistical A/B testing is off for this class exercise.
- Hypothesis: gentler difficulty growth lets players survive longer and defeat more monsters.
- Goal metric: average `monsters_killed` per `run_ended`, compared by assignment/value and split by `end_reason`.
- Guard metric: average `duration_sec` for `end_reason = death`; investigate if the override reduces survival by more than 20% versus control.
- Observe for seven days before drawing conclusions; the team's test sessions demonstrate delivery, not statistical significance.

The applied assignment ID and growth value accompany all five events, so run outcomes and purchases can be split directly by the received config. Cached config retains its assignment; local defaults use `assignment_id = "local"`.

## Consent and verification

The existing Share Data Checkmark controls `AnalyticsIntent`. Sharing defaults to off. Bootstrap restores the locally saved choice before UGS initialization, so a previously denied choice cannot start collection during initialization. Turning sharing off stops collection immediately; turning it on also records the current config assignment, even if startup happened while sharing was off. Consent stays local to the device, separate from cloud progress. Turning collection off does not request deletion of previously collected data.

Gameplay calls only `Services.Analytics` (`IAnalyticsService`). `UgsAnalytics` contains the SDK calls; the five typed event classes live together in `AnalyticsEvents.cs`. The SDK handles batching. If UGS has not initialized, analytics is skipped and play remains available.

All five schemas are enabled in development Event Manager. The original `run_started` schema was copied from production; its original production definition is preserved. `end_reason` is a String parameter on `run_ended`; only `death` and `quit_to_menu` are currently emitted.

All five custom event names arrived in Event Browser on 2026-12-12. Ilay inspected their data and confirmed the parameters are present. The shared menu-exit payload reports `end_reason = quit_to_menu`; its assignment ID and growth value match the corresponding `run_started`. Event Browser and reporting data appear after processing, rather than immediately.

The Editor fetched `1.05` after the override was enabled, and Ilay's received event payloads contain the same value and a populated assignment ID. The funnel shows one user completing all four steps (100% completion). Both screenshots are embedded in README. These checks verify event delivery, configuration delivery and the funnel; one user cannot establish a difficulty improvement. Testing another player identity or device is optional further verification; random rollout does not guarantee different assignments on the first two identities.
