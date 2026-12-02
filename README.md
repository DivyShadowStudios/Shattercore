# Shattercore

A 2D top-down dungeon shooter in progress, built with Unity 6 and C#. Dash through procedurally generated rooms, grab whatever the crates give you, and make your way to the next floor. THE TONK is waiting :p

> **Heads up:** this repository currently contains gameplay scripts, not the complete Unity project or a playable build. The scenes, prefabs, project settings, packages and game assets needed to run it aren't in the public repo yet. The systems below describe the code and development direction, not a tested release.

## The game

The idea: explore a dungeon, clear rooms, scoop up loot, and find the portal to the next floor. Doors close when combat starts and reopen when a room is cleared. Smash a crate by dashing into it for credits or a chance at a weapon.

The current scripts include:

- **Procedural floors:** connected rooms and hallways, a final-room portal, a fresh layout on the next floor, and a minimap that rebuilds. The generator targets an extra room per floor by default and defines enemy and reward scaling values.
- **Combat:** steerable dashes with invincibility enabled by default, mouse aiming, projectiles, and a weapon-data system for things like fire rate, spread, magazine size and reload time.
- **Enemies:** Stalker, Sentry, Bulwark (THE TONK), Skitter, Wraith and Bomber, plus delayed spawn effects that warn you before enemies appear.
- **Loot and UI:** breakable crates, weapon and money pickups, a credits counter and a heart HUD.

Bosses and minibosses are planned, not finished. This is still a work in progress, so things can change or need more wiring up.

## Controls

These are the controls in the current scripts; they haven't been playtested from this repository alone.

| Input | Action |
| --- | --- |
| WASD | Move |
| Mouse | Aim |
| Left mouse button | Fire equipped weapon |
| Space | Dash |
| E | Pick up a nearby weapon |
| Q | Switch weapons |
| R | Reload |
| Z | Drop equipped weapon |

## Gameplay

**Gameplay GIF:** _Coming soon — add a GIF of a run here._

**Screenshot:** _Coming soon — add a screenshot of the dungeon here._

## Running the project

You can't run the game by cloning this repository alone yet. It doesn't include `ProjectSettings`, `Packages`, a scene, or the prefabs and assets referenced by the scripts. The exact Unity editor version is also not recorded here. `Assets/Scripts/Enemies/EnemyHealth` contains C# code but currently has no `.cs` extension, so Unity won't compile it as a script as checked in.

Once the complete Unity project is available, open its project folder in Unity Hub with its matching Unity 6 editor version, open the gameplay scene, and press Play. Those steps depend on the missing project files and haven't been verified here. No download or browser build is linked in this repository yet.

## What's in this repo?

- `Assets/Scripts/Player` — movement, dash and health
- `Assets/Scripts/Weapons` and `Combat` — weapon data, pickup, firing and projectiles
- `Assets/Scripts/Dungeon` — dungeon generation, rooms, portal, crates and currency
- `Assets/Scripts/Enemies` — enemy behaviours and spawning
- `Assets/Scripts/UI` — hearts, credits and minimap

## Credits

Made by [DivyShadowStudios](https://github.com/DivyShadowStudios). This public repository doesn't currently contain audio, art or other third-party asset files, so their creators and licences can't be verified from it. Credits for any assets used in the full project will be added when those assets and their sources are available.
