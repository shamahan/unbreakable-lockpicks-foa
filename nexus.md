## Title

Unbreakable Lockpicks

## Category

Quality of Life

## Short description

Keeps the lockpicking minigame, but the lock turns at any pick position and your lockpick never breaks. Does not skip the minigame and does not open key-only locks. Mono branch, BepInEx 5.

## Description

[size=5][b]Unbreakable Lockpicks[/b][/size]

Lockpicking without the trial and error. The minigame still plays, but the lock turns all the way no matter where the pick is, so the pick never takes damage and never breaks.

[size=4][b]What it changes[/b][/size]
[list]
[*]The lock turns fully at any pick position.[/*]
[*]Lockpicks no longer break. In vanilla a pick is only used up when it breaks, so one lockpick now lasts indefinitely.[/*]
[/list]

[size=4][b]What it does NOT change[/b][/size]
This is not an "open everything" mod. It only removes the angle check inside the minigame; every rule about which locks you may pick is the game's own.
[list]
[*][b]Key-only locks stay locked.[/b] If the game does not let you pick a lock, the minigame never starts and this mod never runs.[/*]
[*][b]You still need a lockpick[/b] in your inventory to start picking.[/*]
[*][b]The minigame is not skipped.[/b] You still turn the lock yourself, and locks with several layers still have to be opened layer by layer.[/*]
[*][b]Lockpicking is still a crime[/b] wherever it is a crime in vanilla.[/*]
[*]Nothing is unlocked automatically, and nothing happens to locks you do not interact with.[/*]
[*]No save data is changed. You can add or remove the mod at any point in a playthrough.[/*]
[/list]

[size=4][b]Requirements[/b][/size]
[list]
[*]The game's [b]Mono[/b] branch (Steam: Properties > Betas > mono). The default IL2CPP build is not supported.[/*]
[*][url=https://www.nexusmods.com/taintedgrailthefallofavalon/mods/50]BepInEx 5 (Mono)[/url][/*]
[/list]

[size=4][b]Installation[/b][/size]
[list=1]
[*]Install BepInEx 5 (Mono) and run the game once.[/*]
[*]Put [b]UnbreakableLockpicks.dll[/b] into [i]<Game folder>\BepInEx\plugins[/i], or install with Vortex.[/*]
[/list]

[size=4][b]Configuration[/b][/size]
[i]BepInEx\config\unbreakablelockpicks.cfg[/i] is created on first launch.
[list]
[*][b]Enabled[/b] (default: true). Set to false to get vanilla lockpicking back without removing the mod.[/*]
[/list]

[size=4][b]How it works[/b][/size]
A single Harmony prefix on the method that limits how far the lock may turn for the current pick angle. The limit is always set to fully open. No other game code is patched, so everything that happens after a lock opens is untouched.

[size=4][b]Troubleshooting[/b][/size]
Check [i]BepInEx\LogOutput.log[/i]. On success it contains "Unbreakable Lockpicks 1.0.0 loaded". If it says the target method was not found, the game was updated and the mod needs an update too.

## AI Usage

The code and the description of this mod were written with an AI assistant (Claude by Anthropic), directed by me.

What the AI did:
- Read the game's Mono assemblies to find the method that checks the lockpick angle.
- Wrote the BepInEx plugin and its single Harmony patch, and compiled it.
- Checked in the game code which locks can be picked at all, so the claims on this page are accurate.
- Drafted this description.

What I did:
- Came up with the idea and chose how the mod should behave (keep the minigame, remove the angle check).
- Tested the mod in the game.
- Reviewed and published it.

The banner image on this page was drawn by the AI as well. No AI-generated assets are included in the mod itself.