# 🚀 Space Museum – Interactive 3D Space Exploration (Unity)

An interactive 3D experience built with **Unity 6** where the player explores a science museum, collects items, crafts potions, assembles a rocket piece by piece, and finally launches it into space to discover the planets of the Solar System.

## 🎬 Demo

Full gameplay demo (4 min 15) – press play to watch it directly here:

https://github.com/user-attachments/assets/3aeb3351-7475-430e-b7b1-9620e1ba2ec5

> If the player doesn't load, [download the original video (demo.mp4)](demo.mp4).

<p align="center">
  <img src="docs/demo-preview.gif" alt="Space Museum demo preview" width="720">
</p>

<p align="center">
  <img src="docs/thumb.jpg" alt="Rocket assembly area in the Space Museum" width="720">
</p>

---

## ✨ Features

- **Main menu** – Start, Guide and About panels, plus an in-game pause menu (Continue / Switch scene / Quit).
- **Museum exploration** – first-person movement with mouse look, interactive objects with hover tooltips and descriptions.
- **Inventory & hotbar system** – pick up items, drag & drop between slots, equip items in hand, drop them.
- **Crafting system** – ScriptableObject-based recipes (e.g. *Fly potion*, *Speed boost*).
- **Fly potion** – temporarily lets the player fly around the museum.
- **Rocket assembly** – drag rocket parts (stages, fairing, fuel tank…) and snap them onto glowing "ghost" placeholders.
- **Rocket launch** – arc flight with engine flame, rocket scaling with altitude and a dedicated rocket camera.
- **Space scene** – free rocket piloting (thrust, pitch, yaw, autopilot) and clickable planets showing name and description panels with floating labels.

## 🎮 Controls

| Action | Key |
|---|---|
| Move | `W` `A` `S` `D` |
| Look around | Mouse |
| Pick up item | `E` |
| Open / close inventory | `Tab` |
| Drop equipped item | `G` |
| Fly up / down (with fly potion) | `V` / `Left Ctrl` |
| Drag a rocket part | Left mouse button |
| Launch / thrust rocket | `Space` |
| Steer rocket | Arrow keys |
| Rocket autopilot | `Tab` (space scene) |
| Unlock cursor | `Esc` |

## 🗂️ Project structure

```
Assets/
├── Scenes/            MainMenu, SampleScene (museum), space scene
├── scripts/           Gameplay scripts (C#)
│   ├── inventory/     Inventory, Slot, Item, ItemSO, Recipe, PlaceableObject
│   ├── PlayerMovement.cs, MouseMovement.cs, PlayerFlying.cs
│   ├── SelectionManager.cs, TooltipSystem.cs, HoverDescription.cs
│   ├── SnapToPlace.cs, partMover.cs          (rocket assembly)
│   ├── RocketArcFlight.cs, RocketController.cs, RocketCamera.cs, RocketScaler.cs
│   ├── PlanetInfo.cs                         (planet info panels)
│   └── MainMenu.cs, MuseumMenu.cs, LaunchButton.cs, CameraToggle.cs
├── recipe/            Crafting recipes (ScriptableObjects)
├── items/             Museum items & rocket parts
└── animations/        Character animations
demo.mp4               Gameplay video (landscape, 4 min)
docs/                  Demo GIF preview & thumbnail
certificate/           Unity Essentials certificate
```

## 🛠️ Tech stack

- **Unity 6** (`6000.3.5f2`) – HDRP / URP render pipelines
- **C#** gameplay scripts
- Unity Input System, Cinemachine, TextMeshPro, AI Navigation, glTFast, Shader Graph

## ▶️ Getting started

1. Install **Unity Hub** and the editor version **6000.3.5f2**.
2. Clone the repository:
   ```bash
   git clone https://github.com/ayoub-kochtben/unity-project.git
   ```
3. Open the folder in Unity Hub (*Add project from disk*).
4. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

> **Note:** Large 3D models/textures (space station, planets, characters…) and Unity Asset Store packages are **not included** in this repository because of their size (several GB) and their licenses. Re-import them from their original sources (Unity Asset Store / Sketchfab) if you want to rebuild the full scenes.

## 🏅 Certificate

This project was built while completing the **Unity Essentials** pathway (Unity Learn), certified by **Unity Technologies**.

[![Unity Essentials certificate](certificate/Unity-Essentials-Certificate.png)](https://www.credly.com/go/5gmPEQuD)

- **Issued by:** Unity Technologies
- **Issued on:** December 18, 2026
- **Verify:** [credly.com/go/5gmPEQuD](https://www.credly.com/go/5gmPEQuD) · [PDF](certificate/Unity-Essentials-Certificate.pdf)

## 👤 Author

**Ayoub Kochtben**
