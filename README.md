# Unbreakable Lockpicks

Your lockpick never breaks. By default the lock also turns all the way no matter where the pick is, so there is no trial and error either. Prefer to find the right angle yourself? Turn that part off and keep the unbreakable pick.

## What it changes

- Lockpicks no longer break. In vanilla a pick is only used up when it breaks, so one lockpick now lasts indefinitely.
- The lock turns fully at any pick position. This is optional: with `IgnorePickAngle` set to `false` you look for the right angle as in vanilla. The pick still shakes when the angle is wrong, but it does not break.

## What it does NOT change

This is not an "open everything" mod. It only changes how the minigame treats your pick; every rule about which locks you may pick is the game's own.

- **Key-only locks stay locked.** If the game does not let you pick a lock, the minigame never starts and this mod never runs.
- **You still need a lockpick** in your inventory to start picking.
- **The minigame is not skipped.** You still turn the lock yourself, and locks with several layers still have to be opened layer by layer.
- **Lockpicking is still a crime** wherever it is a crime in vanilla.
- Nothing is unlocked automatically, and nothing happens to locks you do not interact with.
- No save data is changed. You can add or remove the mod at any point in a playthrough.

## Requirements

- The game's **Mono** branch (Steam: Properties > Betas > mono). The default IL2CPP build is not supported.
- [BepInEx 5 (Mono)](https://www.nexusmods.com/taintedgrailthefallofavalon/mods/50)

## Installation

1. Install BepInEx 5 (Mono) and run the game once.
2. Put `UnbreakableLockpicks.dll` into `<Game folder>\BepInEx\plugins`, or install with Vortex.

## Configuration

`BepInEx\config\unbreakablelockpicks.cfg` is created on first launch.

| Setting | Default | Description |
| --- | --- | --- |
| `Enabled` | `true` | Lockpicks never break. Set to `false` to get vanilla lockpicking back without removing the mod. |
| `IgnorePickAngle` | `true` | Locks open at any pick position. Set to `false` to look for the right angle yourself. Has no effect when `Enabled` is `false`. |

## How it works

Two Harmony patches. The first restores the pick's durability every time the game damages it, so it never reaches the breaking point. The second, active while `IgnorePickAngle` is on, always sets the limit of how far the lock may turn to fully open. No other game code is patched, so everything that happens after a lock opens is untouched.

## Troubleshooting

Check `BepInEx\LogOutput.log`. On success it contains `Unbreakable Lockpicks 1.1.0 loaded`. If it says that a method was not found or could not be patched, the game was updated and the mod needs an update too.
