# TP1 — 2D Pixel Platformer

A small **2D pixel-art platformer** built with Unity. Run and jump through a level, collect cherries to raise your score, and enjoy chiptune background music.

## Features

- 2D character movement with run + jump (animated sprite)
- Collectible cherries with an on-screen score counter (`Cherries: N`)
- Jump and collect sound effects
- Chiptune background music that persists across scene loads
- Built with the [Pixel Adventure](https://assetstore.unity.com/) 2D asset pack

## Controls

| Action | Keys |
|--------|------|
| Move left / right | `A` / `D` or `←` / `→` |
| Jump | `Space` |

## Tech Stack

- **Unity version:** 6000.3.25f1 (Unity 6.3) — opens on any Unity 6000.x editor
- **Render pipeline:** Built-in
- **Project type:** 2D (`com.unity.feature.2d`)
- **Input:** Legacy Input Manager (`Active Input Handling: Input Manager (Old)`)
- Uses **TextMesh Pro** for UI text

## Requirements

- **Unity 6000.3.25f1** (or another Unity 6000.x) installed via **Unity Hub**
- **Git LFS** installed before cloning (the project stores audio/images/models via Git LFS)

## Getting Started

```powershell
# Install Git LFS once, then clone
git lfs install
git clone https://github.com/Impolitto/tp1.git
```

1. Open the folder in **Unity Hub** with **Unity 6000.3.25f1**
2. Wait for Package Manager to resolve and assets to import (first open takes a few minutes)
3. Open the main scene: `Assets/Pixel Adventure 1/Scenes/Demo.unity`
4. Press **Play**

> `Library/` is not tracked in Git — Unity regenerates it automatically on first open.

## Building

1. **File → Build Settings**
2. Choose a platform (Windows, macOS, Linux, WebGL, Android, iOS)
3. **Switch Platform**, then **Build** (or **Build And Run**)

The main scene (`Assets/Pixel Adventure 1/Scenes/Demo.unity`) is already in the build scene list.

## Project Structure

```
Assets/
  8Bit Music - 062022/            # Chiptune background tracks
  Game Sound Solutions - 8 bits Elements/  # Sound effects
  Pixel Adventure 1/             # 2D platformer art + main Demo scene
  TextMesh Pro/                  # TextMesh Pro package assets
  Scenes/                        # (scene folder)
  tp1.unity                      # Development/testing scene
  BackgroundMusic.cs             # Persistent background music (singleton)
  ItemCollector.cs               # Cherry pickup + score (global namespace)
  ItemmCollector.cs              # Cherry pickup + score (namespace TP1)
  Player_mouvement.cs            # Player run/jump controller
  Cherries.prefab                # Cherry collectible prefab
  PressStart2P-Regular.ttf       # Pixel font
Packages/
  manifest.json                  # Unity package dependencies
ProjectSettings/                 # Unity project configuration
```

## Scripts

- **`Player_mouvement.cs`** — `Rigidbody2D`-based run/jump, sprite flipping, run animation, jump SFX.
- **`ItemCollector.cs` / `ItemmCollector.cs`** — detect cherry pickups (`OnTriggerEnter2D`) and update the UI counter; play a collect sound.
- **`BackgroundMusic.cs`** — singleton that keeps music playing across scene loads.

## Third-Party Assets

This project bundles several third-party asset-store packages:

- **Pixel Adventure** (art/scenes)
- **8Bit Music – 062022** (music)
- **Game Sound Solutions – 8 bits Elements** (SFX)
- **TextMesh Pro** (Unity package)

These assets are governed by their **original asset-store / vendor licenses** and are **not** covered by the MIT license below. If you reuse them, check each asset's license on the Unity Asset Store.

## License

The project's own source code (the scripts in the project root) is released under the **MIT License** — see [LICENSE](LICENSE).
