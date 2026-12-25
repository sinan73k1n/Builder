# Builder

A stacking game for Android, built in Unity. Published on Google Play.

A glowing ghost block jumps around the faces of the last block; tap, and the next block sticks where the
ghost is. Each block has a time limit, so waiting for the perfect spot is not an option. Physics decides the
rest: every off-centre block moves the tower's centre of mass, a dot on the ground shows where it is, and
when it leaves the base the tower comes down.

> **Play Store:** the published build lives on my
> [developer page](https://play.google.com/store/apps/dev?id=5968286876093646143).

---

## What is worth reading

The scripts I wrote are under [`Assets/_SCRIPTS/`](Assets/_SCRIPTS); the rest of the project is scenes,
sprites, fonts and imported packages.

| File | Lines | What it does |
|---|---:|---|
| `Game/GameManager.cs` | 342 | The whole round: placing blocks, the block timer, scoring, pausing and the collapse |
| `Game/DENGE.cs` | 123 | The balance marker: centre of mass against the convex hull of the blocks touching the ground |
| `UI/GOKYUZU.cs` | 171 | The living sky: what drifts past at which height |
| `Game/Cube.cs` | 131 | A single block — placement, material, and the faces that report contact |
| `UI/CANVAS_UI.cs` | 131 | In-game HUD |
| `Statics/KYTGameFree.cs` | 70 | Persistent state: best scores, chosen block material |
| `Game/FaceSensor.cs` + `SensorCollapse.cs` | 44 | Collapse detection — the cubes carry sensors on their faces rather than the manager polling every block each frame |
| `SoundPack/SoundBox.cs` | 53 | Audio playback by enum name instead of string lookups |
| `_PREFABS/Game/CameraLooks.cs` | 76 | Orbiting camera that backs away so the tower always fits under the HUD |

### How collapse is detected

The obvious way to check whether a tower is still standing is to ask every block, every frame. This project
does the opposite: each cube carries sensors on its faces (`FaceSensor`), and a cube reports upward only when
its contact state actually changes. `SensorCollapse` turns those reports into a single "the stack broke"
event. Work happens when something happens, not sixty times a second.

Enums do the naming throughout — `NameOfCubeMaterial`, `NamesOfSound`, `TagsOfGO`, `Scenes`. A typo in a
material or scene name becomes a compile error instead of a silent null at runtime.

---

## Building it

```
Unity 2022.3 LTS or newer, Android build support
```

Open the folder as a Unity project and let it import. The Android build needs a signing keystore, which is
**not** in this repository — set your own under *Project Settings → Player → Publishing Settings*.

## Layout

```
Assets/_SCRIPTS/      gameplay, UI, sound, persistent state
Assets/_PREFABS/      prefabs and the scripts attached to them
Assets/_FONTS/        fonts used by the UI
Assets/TextMesh Pro/  imported package, not my code
ProjectSettings/      Unity project configuration
```

## Notes

Some class names are shouted (`CANVAS_UI`, `STCube`) and some are English-Turkish mixed — that is how the
project was written, and renaming it now would only add noise to a shipped game's history.

The Photoshop source of the icon is not versioned here: it is a 50 MB file that nothing in the build needs.

The art, sound and the published build are mine and are not offered for reuse. The code is here to be read.
