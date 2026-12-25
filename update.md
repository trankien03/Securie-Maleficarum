# Securie Maleficarum: update

Everything that was changed, from the first check of the project until now (25 December 2026).
Unity version: 2021.3.45f1. Nothing has been committed to Git yet.

## Contents

1. [Controls](#1-controls)
2. [New features](#2-new-features)
3. [New user interface](#3-new-user-interface)
4. [Movement](#4-movement)
5. [Burning Axe skill](#5-burning-axe-skill)
6. [Maps and art](#6-maps-and-art)
7. [Glow effects](#7-glow-effects)
8. [Five new weapons](#8-five-new-weapons)
9. [Bugs fixed](#9-bugs-fixed)
10. [Code clean-up](#10-code-clean-up)
11. [Tests](#11-tests)
12. [Good to know](#12-good-to-know)

---

## 1. Controls

All keys can be changed in **Settings**. Each action can have two keys.

| Action | Key | Second key |
|---|---|---|
| Move | A / D | Left / right arrow |
| Slide down a wall faster | S | Down arrow |
| Jump | Space | |
| **Crouch** (new) | C | |
| **Drop through a platform** (new) | C + Space | |
| Attack | Left click | J |
| Dash | Left Shift | K |
| Parry | Q | |
| Throw sword | Right click | |
| Crystal | F | |
| Black hole | R | |
| **Burning axe** (new) | E | |
| Drink flask | 1 | |
| Character screen (**was C**) | I | |
| Crafting | B | |
| Skill tree | M | |
| Settings | N | |
| Pause | Esc | |
| Restart stage | Z | |

- Your key choices are saved separately from the save file, so "Clear data" does not reset them.
- The skill bar and the tutorial always show the keys you chose.
- The game now reads the keyboard and mouse only, no longer a joystick.

## 2. New features

These were missing from the game, so I added them:

- **Pause screen:** Esc used to freeze the game with nothing on screen. It now shows Continue, Settings, Restart stage and Return to main menu. Esc also closes any open screen.
- **Question before "Clear data":** it used to erase everything with one click. Now you choose between "Keep my progress" and "Erase everything".
- **Boss health bar:** appears above the skill bar in Stage 5 when the fight begins and disappears when the boss dies.
- **Low health warning:** the edges of the screen glow red below 30% health.
- **Player health bar on screen:** at the top left, together with your gold.
- **Fullscreen and screen shake switches** in Settings. Both choices are saved.
- **Forgiving jumps:** a jump still works 0.1 s after walking off a ledge, and a jump pressed up to 0.12 s before landing still happens.
- **Settings for the keys** (see [Controls](#1-controls)).
- **Light outline around characters** (see [Maps and art](#6-maps-and-art)).

## 3. New user interface

Every screen has a new dark gothic look: night-blue panels with iron edges, blood-red banners, pixel art throughout.

- **New screens:** main menu, stage selection, tutorial, character, skill tree, crafting, settings, pause, victory and defeat.
- **In the game:** timer and goal on a banner, health and gold at the top left, skill bar with keys at the bottom.
- **Stage selection** shows your best score and rating for each stage.
- **Skill tree** is sorted into named columns, with lines that show which skill unlocks the next.
- **Tutorial** showed some wrong keys. They are correct now.
- **Fonts:** Jacquard 24 for titles and Jersey 15 for text, both free to use.
- Spelling mistakes in the names of stats and skills are fixed.

## 4. Movement

- **Slopes:** 45° and about 27°. The gentler one is the usual pixel-art version of 30°: it rises one pixel for every two, which keeps the edge clean.
- **On a slope** the character tilts with the ground and slides down when not moving. Attacking or aiming holds the position. Enemies tilt too, but don't slide.
- **Platforms:** you can jump up through them from below, and drop down with crouch + jump.
- **Crouch:** new kneeling pose with a lower body, so you fit under low ceilings. You only stand up again where there is room.

## 5. Burning Axe skill

- Press **E** to set the axe on fire, using the pictures from `Inquisitor/body flame resize`.
- The flames are placed on the axe separately for each pose, and they tilt with the character on slopes. Embers rise from the blade.
- It lasts for **12 hits**, then the axe turns back to normal. Only swings that hit an enemy count, and one swing counts once. The skill bar shows how many hits are left.
- Each hit adds 20 fire damage. After the flames go out, it takes 15 s until you can use it again.
- You unlock it in the skill tree (column "Axe"). It is free, like most skills.
- To change the numbers: `BurningAxe_Skill` on the SkillManager object, in each stage.

## 6. Maps and art

- **Slopes and hills in all five stages**, plus new wooden platforms. The rest of each level keeps its layout.
- **Star Fall Forest (Stage 3):**
  - Stretched backgrounds replaced by evenly repeated ones.
  - Trees repaired; they had doubled and wrong tiles.
  - The messy soil is now calm and even, with clean cliff walls and a few tufts of grass.
- **Other tile maps:** leftover tiles inside the ground cleaned up, missing wall tiles filled in, and Stage 4 has a left wall now (there was none).
- **Characters are easier to see:**
  - Backgrounds and scenery are darker and calmer in every stage, and the cave wall in Stage 1 no longer has the same colour as the ground.
  - The player has a thin pale outline and enemies a thin warm red one, so dark knights stand out in the dark castle.
- **Pits** kill you across the whole width of every stage. Before, the kill zone ended too early in the longer stages.
- The player starts 4 tiles further left in Stages 1 and 2, to make room for the first hill.
- **For your own maps:** use the tile palette **"Slopes and platforms"**. Paint slopes on the `Ground` tilemap and jump-through platforms on the `Platforms` tilemap. `Soil` is only decoration.

None of your original pictures were changed.

## 7. Glow effects

All made with Unity's particle system:

- Embers rising in the main menu.
- Glowing lamps and candles in Stages 2 to 5, with small sparks around the lamps.
- Star Fall Forest: the hanging stars twinkle and small lights drift through the air.
- Embers and a halo on the burning axe.

## 8. Five new weapons

The weapon tab in crafting pointed to deleted files. It now has five new weapons, all free to craft:

| Weapon | Damage | Extra |
|---|---|---|
| Steel Saber | 30 | +25 crit chance, +25 crit power, +5 agility |
| Ember Blade | 25 | +10 fire damage, fire effect on hit, +1 intelligence |
| Frost Edge | 25 | +10 ice damage, ice effect on hit, +1 intelligence |
| War Axe | 42 | +2 strength |
| Duality Blade | 24 | +6 fire and +6 ice damage, fire and ice on every 3rd attack, +3 intelligence |

Golden ring and Amulet of God use Golden bar in place of a deleted material.

## 9. Bugs fixed

**Saves**
- Entering Stage 2 wiped the save file: scores, gold, skills and items.
- Items could double when a stage was restarted.

**Fighting**
- One enemy attack counted as two hits in the score.
- Characters survived at exactly 0 health.
- The Stage 5 boss could not teleport, because its arena was missing and in the wrong place.
- The boss could get stuck between a platform and a ledge after teleporting. He now lands only where he fits.
- A lightning strike on an archer, a shady or the boss caused an error.

**Skills and items**
- Skills took your gold without unlocking, or a second time if you already had them.
- The multi-crystal skill checked the wrong button.
- Some skill buttons had dead links.
- Crafting used only one of each material, and a full inventory swallowed your materials.
- Clicking a flask in crafting caused an error, and the craft button did nothing.

**Menus and stages**
- "Next stage" after Stage 5 tried to load a stage that doesn't exist. It returns to the main menu now.
- The rating in the main menu did not match the results screen.
- The main menu read the save file about 50 times per second. It now takes 0.12 ms per frame, down from 4.18 ms.
- Falling into the last pit of Stage 4 never ended, because the kill zone stopped just before it.
- Menu keys no longer work on the victory and defeat screens.
- A leftover test key (V) made the boss teleport. Removed.

## 10. Code clean-up

- **Clear names:** 119 unclear or misspelled names changed, for example `cd` → `bodyCollider`, `rb` → `rigidBody`, `facingDir` → `facingDirection`, `aimSowrd` → `aimSwordState`, `choosenKey` → `chosenKey`. All values stored in scenes and prefabs were carried over and compared: nothing was lost.
- **Shared enemy code:** the copied enemy scripts now share common classes, down from 2,213 lines to 1,280. That is why Git shows some old enemy scripts as deleted.
- **Shared manager code:** eight of the nine managers use one common class.

New scripts worth knowing:

| Script | What it does |
|---|---|
| `Managers/GameInput.cs` | All keys of the game, in one place |
| `Managers/GameSettings.cs` | Fullscreen and screen shake |
| `Skills/BurningAxe_Skill.cs`, `Player/AxeFlame.cs` | Burning Axe |
| `Player/PlayerCrouchState.cs` | Crouching and dropping through platforms |
| `UI/UI_KeyBinding.cs`, `UI/UI_KeyLabel.cs` | Changing and showing keys |
| `UI/UI_BossHealth.cs`, `UI/UI_LowHealthWarning.cs` | Boss bar and red edges |
| `Effects/CharacterOutline.cs` | Outline around characters |

## 11. Tests

The finished version was played automatically in Unity, using simulated keys and mouse clicks:

- **203 checks** of the game: every button and screen, all five stages with fights, crafting, saving, winning and losing. All pass, with no errors from the game.
- All five stages were walked from start to end using only the keys, over the slopes, pits and platforms on the way.
- **166 checks** of movement: slopes, crouching, platforms, changed keys and the Burning Axe. All pass.

What a test can't judge is how it feels. Difficulty, jump feeling, volume and colours are worth trying yourself.

## 12. Good to know

These were like this before, and I left them alone because they may be on purpose:

- Running out of time does not make you lose, it only costs score.
- Stage 1 needs only 2 defeated enemies, the other stages 12 to 15 (Stage 5: the boss).
- You get 458 gold at the start of every stage.
- No enemy drops crafting materials, so Golden ring and Amulet of God can't be crafted yet.
- Flasks have no recipe, so they are free.
- Each stage loads 110 to 134 MB of audio, and part of it is music that never plays. This is the easiest way to save memory.

**Backup:** the files this last big update replaced are in `D:\Unity\Proj\Securie-Maleficarum backup before update`. You can delete that folder once you are happy with the new version.
