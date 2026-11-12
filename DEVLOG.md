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
*   Implemented a melee attack system using `Physics.OverlapSphere` with a visual Gizmo.
*   Created `EnemyHealth.cs` with visual damage feedback (flashing red) and death logic.
*   Created `EnemyAI.cs` allowing the enemy to detect, rotate toward, and chase the player.
*   Created `PlayerHealth.cs` (ready to implement damage-taking logic next).

### Srishti (India)
*   *(Add what you accomplished this week here).*

---

## Week 4: UI
**Dates:** Nov 10 - Nov 16

### Agasthya (Canada)
*   Designed and implemented the Player Health UI (Canvas + TextMeshPro), linking it to the damage system.

### Srishti (India)
*   *(Add what you accomplished this week here).*


---
