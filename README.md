# Securie Maleficarum

A 2D action platformer with RPG elements, made in Unity. You play an inquisitor with a giant axe who fights through five stages, from the Golden Field to the chamber of the Demon King.

This is my graduation project (đồ án tốt nghiệp).

**[Demo and build on Google Drive](https://drive.google.com/drive/folders/1mkNHly37365jQ_swLJBAWOiVFBa2tW3_)** (an older version, from before the changes in [update.md](https://github.com/trankien03/Securie-Maleficarum/blob/maingame/update.md))

![Main menu](docs/screenshots/main-menu.jpg)

| Golden Field | Demon King Fortress |
|---|---|
| ![Fighting in the Golden Field](docs/screenshots/golden-field.png) | ![Inside the Demon King Fortress](docs/screenshots/demon-king-fortress.png) |

## Features

- **Five stages** with slopes, jump-through platforms and deadly pits
- **Enemies:** skeletons, archers, shadies, night borns, slimes that split when they die, and the Death Bringer as the final boss
- **Skill tree:** throw your sword, leave mirages behind, place crystals, dash, parry, dodge, open a black hole, or set your axe on fire
- **Equipment:** weapons, armor, amulets and flasks with their own stats, many with a special effect
- **Crafting** and a character screen with all your stats
- **Fire, ice and lightning damage**, each with its own effect on the target
- **Score and rating** from C to SS for every stage
- **Your own keys:** every key can be changed in the settings
- Progress is saved automatically

## How to play

Defeat the number of enemies shown at the top of the screen. In the last stage, defeat the boss.

Enemies drop gold. Spend it in the skill tree: a skill's key only works once you have unlocked the skill.

### Controls

| Action | Key |
|---|---|
| Move | A / D or arrow keys |
| Jump | Space |
| Crouch | C |
| Drop through a platform | C + Space |
| Attack | Left click or J |
| Dash | Left Shift or K |
| Parry | Q |
| Throw sword (hold to aim) | Right click |
| Crystal | F |
| Black hole | R |
| Burning axe | E |
| Drink flask | 1 |
| Character / Crafting / Skill tree / Settings | I / B / M / N |
| Pause | Esc |
| Restart stage | Z |

### Score

| You get | For |
|---|---|
| 1000 | clearing the stage |
| 1000 | having more than 2 minutes left |
| 1000 | taking 20 hits or fewer |
| Bonus | every second left and every hit avoided |

| Rating | C | B | A | S | SS |
|---|---|---|---|---|---|
| Points | under 2000 | from 2000 | from 2500 | from 3000 | from 3500 |

![Skill tree](docs/screenshots/skill-tree.png)

## Open the project

You need **Unity 2021.3.45f1**.

1. Get the code. The newest version is on the `maingame` branch:

   ```
   git clone -b maingame https://github.com/trankien03/Securie-Maleficarum.git
   ```

2. In Unity Hub, choose **Add** and select the folder. The first start takes a while, because Unity imports all pictures and sounds.
3. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

To make your own build, use **File > Build Settings > Build**. The scenes are already in the list.

## Where to find things

| Folder | Content |
|---|---|
| `Assets/Scenes` | Main menu and the five stages. `MainScene` and `MainScene 1` are old test levels. |
| `Assets/Scripts/Player`, `Enemy` | Movement and fighting, one script for each state |
| `Assets/Scripts/Skills` | The skills |
| `Assets/Scripts/Items and Inventory` | Items, crafting, inventory |
| `Assets/Scripts/Managers` | Game flow, keys (`GameInput.cs`), sound |
| `Assets/Scripts/Save and Load` | Save file |
| `Assets/Data` | Values of all items and their effects |
| `Assets/Prefabs` | Player (`Inquisitor`), enemies, effects, user interface |

To build or change a map, use the tile palette **Slopes and platforms**. Paint slopes on the `Ground` tilemap and jump-through platforms on the `Platforms` tilemap.

The save file on Windows is `%USERPROFILE%\AppData\LocalLow\NahooAkaKeng\Securie-Maleficarum\data.securiemaleficarum`.

## What changed

[update.md](https://github.com/trankien03/Securie-Maleficarum/blob/maingame/update.md) lists all recent changes: new user interface, movement, skills, maps, bug fixes and tests.

## Credits

- Game: Kien Tran
- Fonts: [Jacquard 24](https://github.com/scfried/soft-type-jacquard) and [Jersey 15](https://github.com/scfried/soft-type-jersey) by The Soft Type Project Authors, SIL Open Font License 1.1
- Oak Woods art: [brullov](https://twitter.com/brullov_art)

All other art, music and sounds belong to their own authors. Please check their terms before you reuse anything from this project.
