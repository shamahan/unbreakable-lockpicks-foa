## Title

Unbreakable Lockpicks

## Category

Quality of Life

## Short description

Your lockpick never breaks. By default the lock also turns at any pick position; turn that off to find the right angle yourself. Does not skip the minigame and does not open key-only locks. Mono branch, BepInEx 5.

## Description

[size=5][b]Unbreakable Lockpicks[/b][/size]

Your lockpick never breaks. By default the lock also turns all the way no matter where the pick is, so there is no trial and error either. Prefer to find the right angle yourself? Turn that part off and keep the unbreakable pick.

[size=4][b]What it changes[/b][/size]
[list]
[*]Lockpicks no longer break. In vanilla a pick is only used up when it breaks, so one lockpick now lasts indefinitely.[/*]
[*]The lock turns fully at any pick position. This is optional: with [b]IgnorePickAngle[/b] set to false you look for the right angle as in vanilla. The pick still shakes when the angle is wrong, but it does not break.[/*]
[/list]

[size=4][b]What it does NOT change[/b][/size]
This is not an "open everything" mod. It only changes how the minigame treats your pick; every rule about which locks you may pick is the game's own.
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
[*][b]Enabled[/b] (default: true). Lockpicks never break. Set to false to get vanilla lockpicking back without removing the mod.[/*]
[*][b]IgnorePickAngle[/b] (default: true). Locks open at any pick position. Set to false to look for the right angle yourself. Has no effect when Enabled is false.[/*]
[/list]

[size=4][b]How it works[/b][/size]
Two Harmony patches. The first restores the pick's durability every time the game damages it, so it never reaches the breaking point. The second, active while [b]IgnorePickAngle[/b] is on, always sets the limit of how far the lock may turn to fully open. No other game code is patched, so everything that happens after a lock opens is untouched.

[size=4][b]Troubleshooting[/b][/size]
Check [i]BepInEx\LogOutput.log[/i]. On success it contains "Unbreakable Lockpicks 1.1.0 loaded". If it says that a method was not found or could not be patched, the game was updated and the mod needs an update too.

## Changelog

1.1.0
- Lockpicks are now truly unbreakable: the pick's durability is restored whenever the game damages it.
- New setting IgnorePickAngle (default: true). Set it to false to look for the right angle yourself without risking the pick.
- Nothing changes with the default settings.

1.0.0
- Initial release.

## AI Usage

The code and the description of this mod were written with an AI assistant (Claude by Anthropic), directed by me.

What the AI did:
- Read the game's Mono assemblies to find the methods that check the lockpick angle and damage the pick.
- Wrote the BepInEx plugin and its two Harmony patches, and compiled it.
- Checked in the game code which locks can be picked at all, so the claims on this page are accurate.
- Drafted this description.

What I did:
- Came up with the idea and chose how the mod should behave (keep the minigame, never break the pick, make ignoring the angle optional).
- Tested the mod in the game.
- Reviewed and published it.

The banner image on this page was drawn by the AI as well. No AI-generated assets are included in the mod itself.