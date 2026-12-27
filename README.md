# Unbreakable Lockpicks

Lockpicking without the trial and error. The minigame still plays, but the lock turns all the way no matter where the pick is, so the pick never takes damage and never breaks.

## What it changes

- The lock turns fully at any pick position.
- Lockpicks no longer break. In vanilla a pick is only used up when it breaks, so one lockpick now lasts indefinitely.

## What it does NOT change

This is not an "open everything" mod. It only removes the angle check inside the minigame; every rule about which locks you may pick is the game's own.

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
| `Enabled` | `true` | Set to `false` to get vanilla lockpicking back without removing the mod. |

## How it works

A single Harmony prefix on the method that limits how far the lock may turn for the current pick angle. The limit is always set to fully open. No other game code is patched, so everything that happens after a lock opens is untouched.

## Troubleshooting

Check `BepInEx\LogOutput.log`. On success it contains `Unbreakable Lockpicks 1.0.0 loaded`. If it says the target method was not found, the game was updated and the mod needs an update too.
