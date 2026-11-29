# Orbital Rescue

vr-course-polito-group-09

An astronaut restores a debris-damaged space station. The intended five-to-ten-minute VR experience follows a mission briefing, an airlock transition, debris collection and power-interface repair. A1 establishes the environment layout through a desktop first-person walkthrough.

[A0 working document](https://docs.google.com/document/d/1Pux0m5rE4q6pS4W2nduYv1G0DQx8AVyatSrTpV7JYqw/edit?tab=t.0#heading=h.nauhafqlymq3) · [References and floor plan](Docs/blockout-plan.png)

## Run

1. Check out `assignment-1` and add the repository root to Unity Hub.
2. Open with **Unity 6000.4.4f1** and allow Package Manager to resolve dependencies.
3. Open **`Assets/Scenes/Blockout.unity`** and press **Play**. Click the Game view if the mouse is not captured.
4. Walk through the mission area, airlock and exterior platform, then return.

| Action          | Keyboard / mouse | Gamepad               |
| --------------- | ---------------- | --------------------- |
| Move            | WASD / arrows    | Left stick            |
| Look            | Mouse            | Right stick           |
| Sprint          | Hold Shift       | Hold left stick press |
| Release cursor  | Escape           | Start (toggle)        |
| Resume          | Left click       | South button / Start  |
| Return to spawn | R                | Select / back         |

## Environment

![Blockout overview](Docs/Overview.png)

One Unity unit equals one metre. The mission area is 8×12 m, the airlock 4×4 m and the exterior deck 12×12 m. The open hatches provide 2.4×2.6 m clearance. The player capsule is 1.8 m high, with the camera 1.65 m above its origin. Walking speed is 2.5 m/s; sprint speed is 4.5 m/s.

Equipment and debris are static blockout placeholders. VR locomotion, grabbing, interactive doors, repair logic, sound and final art are later milestones. The exterior deck is an A1 walking aid.

## Repository

| Path               | Contents                                             |
| ------------------ | ---------------------------------------------------- |
| `Assets/Scenes`    | Editable Blockout scene                              |
| `Assets/Prefabs`   | Reusable Player prefab                               |
| `Assets/Scripts`   | First-person controller and control legend           |
| `Assets/Input`     | New Input System action asset                        |
| `Assets/Materials` | Flat blockout materials                              |
| `Assets/Settings`  | URP renderers, quality pipelines and volume defaults |
| `Packages`         | Package manifest and dependency lockfile             |
| `ProjectSettings`  | Unity project configuration                          |
| `Docs`             | Reference images, floor plan and scene overview      |


## External assets
All external assets are imported into assets.

- [3D Free Modular Kit — Barking Dog](https://assetstore.unity.com/packages/3d/environments/3d-free-modular-kit-85732)

- [Modern LED Lighting Pack](https://assetstore.unity.com/packages/3d/props/electronics/modern-led-lighting-pack-340786) 

- [Control tablet](https://sketchfab.com/3d-models/rugged-tablet-01-7df208afa36a41d0a7592ae83cde8979).

- [floating object_1](https://sketchfab.com/3d-models/sci-fi-container-96fb7ded0eb44cd18dd5c1e7bb3eb74f).

- [floating object_2](https://sketchfab.com/3d-models/sci-fi-crate-game-asset-78439b748da04864bfb17e2d52777f2a).

- [SuperComputer](https://sketchfab.com/3d-models/sci-fi-supercomputer-9464e880c35e4fd29c0cdb6fefe5ebba).

- [waterBottle](https://sketchfab.com/3d-models/water-bottle-free-5fff38c0cdb94695b58ee31a2eda8866).

- [Dartboard](https://sketchfab.com/3d-models/game-ready-darts-asset-27412ae932354f26b162addc3ac39581).

- [Wrench](https://science.nasa.gov/3d-resources/wrench/).

- [International Space Station (ISS) (E) (Internal)](https://github.com/nasa/NASA-3D-Resources/tree/11ebb4ee043715aefbba6aeec8a61746fad67fa7/3D%20Models/International%20Space%20Station%20(ISS)%20(E)%20(Internal))

- [Stylized Sci-fi Lockers](https://sketchfab.com/3d-models/stylized-sci-fi-lockers-8187cf235d7d4b5aab04c55d16fbb5f9)

- [Sci fi desk](https://www.fab.com/listings/db1b0eca-c4aa-422f-8442-014340461e7b)

- [animated screen](https://sketchfab.com/3d-models/mounted-tv-animated-screen-0c2f07dd08294fa7879c424e084f5d71)

- [sci fi monitor](https://sketchfab.com/3d-models/sci-fi-monitor-cc2f49493806480e95faeef4042f206c)

- [TV with a wall mount](https://sketchfab.com/3d-models/tv-with-a-wall-mount-a705d9f31bb04b17b6da244e6ea38e2f)

- [sci-fi seat](https://sketchfab.com/3d-models/sci-fi-seat-71e4f630a37741f29b8a46f04249a92f)

- [First Aid Box](https://sketchfab.com/3d-models/first-aid-box-10f0dbf1f1b046f4b8b30dea420d1c3b)

- [Cosmic Retro](https://assetstore.unity.com/packages/3d/environments/sci-fi/free-low-poly-sci-fi-mess-hall-environment-demo-cosmic-retro-325596)