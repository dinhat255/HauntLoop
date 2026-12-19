# HauntLoop: Endless Waves

HauntLoop: Endless Waves is a Halloween-themed 2D survival arena prototype built in Unity. The player survives escalating enemy waves, fights with a sword slash, collects EXP gems, levels up during a run, and records high scores on a local leaderboard.

## Overview

- Engine: Unity `6000.3.16f1`
- Render stack: Universal Render Pipeline, 2D renderer workflow
- Genre: 2D endless survival arena
- Input: Unity Input System
- UI: uGUI mesh and pixel atlas at 384 × 216
- Main scenes:
  - `Assets/Scenes/MenuScene.unity`
  - `Assets/Scenes/GamePlayScene.unity`

## Play & Demo

[Existing itch.io page](https://dinhat255.itch.io/hauntloopendlesswaves)

The enemy expansion is a local build. Use WASD to move. Hold the left mouse button to aim manually or Space to target the nearest enemy. Press Escape to pause. Release Space to pick a card with 1, 2 or 3. Chase ranged enemies when they stop outside sword reach.

## Gameplay programming sample

Enemies steer around neighbors, flank the player and anticipate movement. Each prefab controls its own approach. Groups of three consecutive spawns alternate between pincers, open fans and interception.

| Enemy | Tell | Counterplay |
|---|---|---|
| Bat | A short dashed line | Sidestep the dive, then follow the retreat |
| Pumpkin | A crouch before a bite | Back up and punish the recovery |
| Warlock | A fixed firing direction | Strafe, then close the distance |
| Candle Ghost | A circle at your last position | Leave before the flame ignites |
| Candy Golem | A raised foot and warning ring | Stay in the safe center or retreat beyond the edge |
| Count Tick-Tock | Bells, then a moving clock hand | Avoid the ring and move behind the sweep. Watch for three orbs in phase two |

The first wave introduces Bat, Pumpkin and Warlock. Wave two adds Candle Ghost and Candy Golem. Wave three opens with the Count and limits escorts to two while the boss is alive. At half HP the Count finishes its current attack, transitions once and adds a volley. Later waves continue without repeating the boss.

See [enemy movement](Assets/Scripts/Enemy/Movement), [attack components](Assets/Scripts/Enemy/Combat/Attacks) and [steering checks](Assets/Editor/EnemySteeringChecks.cs).

## Core Loop

1. Start from the main menu.
2. Move around the arena and aim attacks with the mouse.
3. Defeat Halloween enemies with sword slashes.
4. Collect EXP gems dropped by enemies.
5. Level up, heal and choose damage, move speed or maximum HP.
6. Survive progressively larger and harder waves.
7. Save the final score and survival time after game over.

## Implemented Features

- Player movement, mouse-facing, melee combat, slash animation, weapon data, and weapon hitbox handling
- Player health, invulnerability flash, death VFX, game-over flow, score saving, and HUD event binding
- Enemy spawning by wave, timed enemy unlocks, difficulty scaling, enemy AI, attack hitboxes, and EXP drops
- Object pooling for enemies, magic orbs, EXP gems and slash effects
- HUD for wave, timer, points, health, level, EXP, damage, and speed
- Menu, tutorial overlay, pause toggle, boss meter and local leaderboard
- Scene-aware audio manager for menu/gameplay music and SFX

## Project Structure

```text
Assets/
  Anim/              Animation assets and controllers
  Art/               Game art assets
  Audio/             Music and sound assets
  Prefabs/           Player, enemy, UI, VFX, and gameplay prefabs
  Resources/         Runtime-loaded Unity resources
  Scenes/            MenuScene and GamePlayScene
  Scripts/           Game-owned C# runtime code
  Settings/          URP and project rendering settings
  SimplePixelUI/     Imported UI/font assets
  TextMesh Pro/      TextMesh Pro resources
  Tilemap/           Tilemap palettes and tiles
Packages/            Unity package manifest and lock file
ProjectSettings/     Unity editor, build, input, physics, and render settings
```

## Important Scripts

- `Assets/Scripts/GameManager.cs` - run timer state, game-over event, score saving, restart/menu navigation
- `Assets/Scripts/Enemy/Spawning/EnemyManager.cs` - wave lifecycle, spawn timing, enemy unlocks, scaling, and enemy/EXP pool setup
- `Assets/Scripts/Enemy/Core/EnemyAgent.cs` - spawn state, health, physics, death and EXP drops
- `Assets/Scripts/Enemy/Core/EnemyBrain.cs` - movement and attack selection
- `Assets/Scripts/Enemy/Core/EnemyDefinition.cs` - shared tuning and clip keys
- `Assets/Scripts/Player/Core/PlayerController.cs` - player input, movement, facing, animation parameters, and movement SFX state
- `Assets/Scripts/Player/Combat/PlayerCombat.cs` - EXP collection, level-up, damage scaling, healing, and stat-change events
- `Assets/Scripts/Player/Combat/PlayerHealth.cs` - gameplay health state, damage, invulnerability, death routine, and health/death events
- `Assets/Scripts/Player/Weapons/WeaponHolder.cs` - current weapon ownership, attack input, aim direction, and equip flow
- `Assets/Scripts/Player/Weapons/WeaponBase.cs` - shared runtime base class for reusable weapons
- `Assets/Scripts/Player/Weapons/WeaponData.cs` - ScriptableObject config for weapon identity, damage multiplier, cooldown, range, and knockback
- `Assets/Scripts/Player/Weapons/SwordWeapon.cs` - sword-specific animation, slash pooling, slash flip events, and hitbox activation
- `Assets/Scripts/Player/Weapons/WeaponHitbox.cs` - player weapon collision and per-swing enemy hit tracking
- `Assets/Scripts/UI/MoonlitInterface.cs` - event binding for menus, player stats and boss health
- `Assets/Scripts/UI/MoonlitGraphic.cs` - pixel UI rendering, navigation and pointer hit testing
- `Assets/Scripts/UI/SaveManager.cs` - local top-five score persistence through `PlayerPrefs`
- `Assets/Scripts/Audio/AudioManager.cs` - persistent scene-aware music and SFX playback

## Development Setup

1. Open the project folder in Unity Hub.
2. Use Unity `6000.3.16f1` or a compatible Unity 6 editor.
3. Open `Assets/Scenes/MenuScene.unity` or `Assets/Scenes/GamePlayScene.unity`.
4. Let Unity restore packages from `Packages/manifest.json`.
5. Press Play in the editor.

## Validation

For code or documentation changes, prefer the closest practical validation:

- Open the project in Unity and wait for script compilation.
- Check the Console for C# compile errors and missing serialized references.
- Play `MenuScene` to confirm menu navigation.
- Play `GamePlayScene` to confirm movement, attack, enemy spawning, EXP pickup, level-up, pause, game over, and leaderboard save.
- For documentation-only edits, confirm Markdown renders cleanly.

## Future Development Ideas

- Modular weapon system for new weapons such as wand, aura, bomb, or scythe
- Boss waves every few waves
- Pickup radius, dash, damage popups, screen shake, and stronger hit feedback
- Meta progression and unlockable characters

## Notes

Generated Unity folders such as `Library/`, `Temp/`, `Logs/`, `obj/`, and local IDE folders are not source-of-truth project content. Avoid editing them unless a task explicitly requires it.
