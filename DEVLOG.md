# Development Log

This is a weekly log of our progress on the project.

## Week 1: Project Setup & Foundations
**Dates:** Oct 25 - Oct 31

### Agasthya (Canada)
*   Installed Unity Hub and Unity 6.3 LTS (URP).
*   Created the GitHub repository and cloned it locally.
*   Configured `.gitignore` to exclude Unity's `Library` folder which reduced file count from 40k to 61.
*   Set up the initial 3D scene, wrote and implemented the first C# script (`PlayerMovement.cs`) for WASD movement.

### Srishti (India)
*   *(Add what you accomplished this week here).*

---

## Week 2 & 3: Gameplay Prototyping & Combat
**Dates:** Nov 1 - Nov 9

### Agasthya (Canada)
*   Switched the IDE to VS Code and enabled the new Input System (set to "Both").
*   Added a smooth camera follow system (`CameraFollow.cs`).
*   Upgraded player movement to use Rigidbody physics and added a jump mechanic.
*   Designed the first 3D arena with walls and colored materials.
*   Added a fall-detection respawn system to the player.
*   Implemented a melee attack system using `Physics.OverlapSphere` with a visual Gizmo, including enemy knockback.
*   Created `EnemyHealth.cs` with visual damage feedback (flashing red) and death logic.
*   Created `EnemyAI.cs` allowing the enemy to detect, rotate toward, and chase the player.
*   Created `PlayerHealth.cs` and implemented a Dash mechanic for the player.

### Srishti (India)
*   *(Add what you accomplished this week here).*

---

## Week 4: UI & 3D Assets
**Dates:** Nov 10 - Nov 16

### Agasthya (Canada)
*   Designed and implemented the Player Health UI (Canvas + TextMeshPro), linking it to the damage system.
*   Imported a 3D Warrior model from Quaternius to replace the placeholder Player cube.
*   Imported the Universal Animation Library and configured the model's Rig (Generic).
*   Set up the `WarriorAnimator` Animator Controller with Idle and Run states, transitions, and an `isRunning` Bool parameter.
*   Updated `PlayerMovement.cs` to send movement data to the Animator.
*   *WIP:* Debugging why the animations are not triggering on the 3D model during gameplay.

### Srishti (India)
*   *(Add what you accomplished this week here).*

---

## Week 5: Boss Fights, Game States & Menus
**Dates:** Nov 17 - Nov 23

### Agasthya (Canada)
*   Replaced the placeholder cylinder enemy with a 3D Imp model.
*   Created and implemented `BossAI.cs`, featuring a telegraphed Ground Slam AoE (Area of Effect) attack.
*   Added a Boss Health UI (TextMeshPro) to the top-center of the screen, updating dynamically based on the Boss's remaining health.
*   Implemented a full Win/Lose state system ("YOU DIED" with a 2-second respawn timer, and "VICTORY!").
*   Added Camera Shake (Screen Shake) to the camera system for player attacks and boss slams to improve game feel.
*   Created a new `MainMenu` scene with a Title Screen and a "Play" button.
*   Wrote `MainMenu.cs` to handle scene loading and configured the Build Profiles to load the menu first.

### Srishti (India)
*   *(Add what you accomplished this week here).*

---

## Week 6: Environment Design & Animations
**Dates:** Dec 6 - Dec 13

### Agasthya (Canada)
*   Imported the Kenney "Castle Kit" 3D asset pack into the project.
*   Replaced the placeholder cube walls with modular 3D stone walls and pillars.
*   Began assembling the new Greek temple arena.

### Srishti (India)
*   Completed the Kenney modular temple arena in `SampleScene.unity` (tiled floor, 4-sided walls/pillars, corner towers, South gate, banners, and exterior props) and enabled mesh colliders on environment assets.
*   Switched `Warrior.fbx` and the UAL1 animation libraries to Humanoid rigs (`animationType: 3`) for animation retargeting.
*   Fixed `WarriorAnimator.controller` by replacing the T-Pose states with `Idle_Loop 0`, `Jog_Fwd_Loop 0`, and `Sword_Attack 0` transitions driven by `isRunning` and `attack`.
*   Updated `PlayerMovement.cs` to drive `Animator` states, rotate toward movement direction, and support jumping on Kenney floor tiles.

## Week 7: Victory/Defeat Screens & Game State UI
**Dates:** Jann 1 - Jan 7

### Agasthya (Canada)
*   Created `GameStateUI.cs` with `ShowDefeat()`, `ShowVictory()`, `RestartGame()`, and `GoToMainMenu()` methods.
*   Built a full-screen `GameStatePanel` UI (dark overlay with TitleText, SubtitleText, RestartButton, MainMenuButton) and disabled it by default.
*   Wired `RestartButton` and `MainMenuButton` to `GameStateUI` via Button On Click events.
*   Replaced the old `GameStateText` (flashing win/lose text) with the new panel-based system and removed the old object.
*   Updated `PlayerHealth.cs` to call `GameStateUI.Instance.ShowDefeat()` on death, pause the game with `Time.timeScale = 0`, and stop camera shake.
*   Updated `EnemyHealth.cs` to call `GameStateUI.Instance.ShowVictory()` on boss defeat and pause the game.
*   Added `StopShake()` to `CameraFollow.cs` and triggered camera shake when the player takes damage.
*   Verified full game loop: Main Menu → Arena → Victory/Defeat panel → PLAY AGAIN / MAIN MENU.

### Srishti (India)
*   *(Add what you accomplished this week here).*

---
