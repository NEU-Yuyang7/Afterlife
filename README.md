# Afterlife

**Afterlife** is a grid-based dual-character puzzle game developed with **Unity 6**.  

Players must control both a **Cyber runner** and a **Hacker**, navigating a cyberpunk-themed board while obeying strict color-based movement rules to reach their respective goal tiles.

This project is fully playable and designed for course submission, portfolio showcase, or demonstration purposes.

> **Note:** The project repository is named *CyberRunner*, while the final game release is titled **Afterlife**.

---
Demo Video (Google Drive)
Click the link below to watch the final demonstration video:
https://drive.google.com/file/d/1gnQ5PgCYmTpRp6fHzzZGKrojyy9NK5wN/view?usp=drive_link
---

## Gameplay Overview

- The game world is a **5 × 5 grid**
- Tiles are either **Cyber** or **Physical**
- Each player can only stand on tiles matching their own color
- Special movement rules allow **tile color swapping**
- A level is completed when **both players stand on their own goal tiles simultaneously**

---

##  Core Mechanics

### Tile Type Swap Rule

When a player attempts to move in a direction:

- If the **next tile** is a different type
- And the **tile after that** matches the player's type
- Then the types of the two tiles are swapped  
- The player (or both players) moves forward accordingly

This rule forms the core puzzle mechanic and requires careful planning and coordination.

---

## Controls

### Cyber runner

- Move: `W / A / S / D`

### Hacker

- Move: `↑ / ↓ / ← / →`

### Global Controls
- `R` — Restart current level  

---

## Features

### Audio

- Separate **BGM for main menu and gameplay**
- Footstep sound effect on each movement
- Victory sound effect when a level is completed
- Smooth **fade-out → reload → fade-in** scene transitions

### UI System

- Main Menu (Start / Quit)
- Level title displayed at the top of the screen
- Keyboard and mouse support

### Level Management

- Multi-level structure (`Stage1`, `Stage2`, ...)
- Automatic transition to the next level upon completion
- Instant level restart support

---

## Technical Details

- **Engine**: Unity 6 (6000.2.5f1)
- **Language**: C#
- **Key Systems**:
  - Grid-based movement and logic
  - Tile–Player–LevelManager decoupled architecture
  - Global AudioManager using `DontDestroyOnLoad`
  - UI built with TextMeshPro
  - Coroutine-driven animations, audio, and transitions

---

  ## Licensing

All animation assets, sprite sheets, and source PSD files were created by **Yuyang Wang** using Photoshop and Unity.

All scripts and animation logic are authored by **Yuyang Wang** unless explicitly stated in the “Referenced Code” section.

Licensed under the **MIT License**.

---

## AI-Assisted Asset Creation and Tooling

Several AI-based tools were used to assist the asset creation process in this project:

- **Midjourney** was utilized to generate initial character concept images.
- **Suno AI** was used for generating background music (BGM).
- **ElevenLabs Sound Effects** was used to generate sound effects.
- **Hunyuan 3D** was used as a supporting tool for 3D model generation.

All generated assets were further reviewed, adapted, and integrated manually.  

The use of AI tools was limited to asset assistance and did not replace core game logic, system design, or implementation.

------

## Project Structure

```text
CyberRunner/
├─ Assets/              # Game assets and scripts
├─ Packages/            # Unity package dependencies
├─ ProjectSettings/     # Project configuration
├─ .gitignore
└─ README.md
```

> Auto-generated folders such as `Library`, `Temp`, and `Logs` are intentionally excluded.

---

## Deployment / Build & Distribution

**Afterlife** is built and deployed using **Unity 6 (Build Profiles)**.  

The project repository is named **CyberRunner**, while the exported game and final release are titled **Afterlife**.

### Prerequisites

- Unity Hub + Unity 6 (6000.6000.2.5f1)
- (Optional) Visual Studio / Rider for C# scripting

### 1) Configure Scenes (Build Profiles)
1. Open **File → Build Profiles…**
2. Open **Scene List** and ensure scenes are included in the correct order:
   1. `Main Menu` 
   2. `Stage1`
   3. `Stage2`
   4. `Stage3`
   5. `Stage4`
   6. `Stage5`
   7. `END`

### 2) Build for Windows

1. In **Build Profiles**, select **Windows** and set it to **Active**
2. Recommended settings:
   - Architecture: `x86_64`
   - Development Build: **Off** 
3. Click **Build**, then choose an output folder (e.g., `Builds/Windows/`)

**Output (Windows):**
- `Afterlife.exe`
- `Afterlife_Data/` 

### 4) Run the Build

- **Windows**: run `Afterlife.exe

---
