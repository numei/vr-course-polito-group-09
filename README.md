# Orbital Rescue

vr-course-polito-group-09

An astronaut restores a debris-damaged space station. The intended five-to-ten-minute VR experience follows a mission briefing, an airlock transition, debris collection and power-interface repair. A1 establishes the environment layout through a desktop first-person walkthrough.

[A0 working document](https://docs.google.com/document/d/1Pux0m5rE4q6pS4W2nduYv1G0DQx8AVyatSrTpV7JYqw/edit?tab=t.0#heading=h.nauhafqlymq3) · [References and floor plan](Docs/blockout-plan.png)

## Assignment 3: Interaction

**Scene to open:** `Assets/Scenes/A3-Interaction.unity`

**Setup:** Single scene containing the A2 environment and lighting, the XR Device Simulator, and the A3 interactions.

**Project type:** VR

Open the repository root from `assignment-3` in **Unity 6000.4.4f1**. After Unity imports the project, double-click `Assets/Scenes/A3-Interaction.unity` and press **Play**. The scene starts with its workspace, lighting and simulator loaded. A headset is optional for the Editor walkthrough.

[Course A3 checklist](https://cgvg-polito.notion.site/A3-3edc27e51e0f8100813acdd27ac2502c) · [Grab and release demo](https://vimeo.com/1254971738?share=copy&fl=sv&fe=ci) · [Target demo](https://vimeo.com/1254971735?share=copy&fl=sv&fe=ci) · [Tablet and UI demo](https://vimeo.com/1254971736?share=copy&fl=sv&fe=ci)

### Four decisions

- **Sensor:** A 0.3 metre sphere overlap around each hand detects nearby interactable props, so a player can discover objects within reach while moving either hand. XR Interaction Toolkit handles object selection and ray targeting.
- **Signifier:** A blue outline identifies a nearby interactable prop against the station scenery. It clears when both hands leave the sensing range.
- **Contract:** XR Interaction Toolkit supplies the shared `IXRInteractable` and `IXRSelectInteractable` interfaces. Hand and socket interactors use this selection contract for `XRGrabInteractable` props, and the XR ray uses the Toolkit's tracked-device UI input.
- **Feedback:** A held prop follows the hand, the socket takes the selected prop, and the tablet displays the chosen panel. The target adds a sound and a short-lived blue impact marker to make distant hits easy to see.

### Interactable objects (non-VR projects)

Not applicable. This is a VR project; see the XR Interaction Toolkit interactions below.

### XR Interaction Toolkit interactions (VR projects only)

| Object | Interaction used | What happens |
| --- | --- | --- |
| `BottleWater` and `Wrench` | XR Grab Interactable | Grab with either hand. The object follows the hand until released. While holding the main bottle, use the other hand to lift `CapPivot`. Release the cap to put it back. |
| `BottleWater (spare)` | XR Grab Interactable | A second bottle that follows the hand along the work surface. |
| `SockeInteraction` | XR Socket Interactor | Release a compatible prop inside the marked socket. The socket takes the prop and aligns it with its attachment point. |
| `volcanic-lava-rock 1` and `town-recycling-bin-kit_litter-bin` | XR Grab Interactable and bin trigger | Pick up a meteorite and drop it into the recycling bin. The meteorite disappears when it reaches the bin's trigger. |
| `Gun 1` and `darts (1)` | XR Grab Interactable and Activate | While holding the prop, use its controller trigger. A hit makes a sound and leaves a blue mark for three seconds. In the simulator, hold `Z` while the prop is held to see the scope. |
| `ControlTablet` and its holographic `Canvas` | XR Grab Interactable and right-hand XR ray for UI | Holding the tablet opens the interface. Use the right ray to move the panel with grip or click with the trigger. Explore spacecraft status, crew health and entertainment, including music playback and volume. Releasing the tablet closes the interface. |

### Notes for the reviewer

- The scene uses XR Interaction Toolkit 3.4.1 and Unity's Input System. Focus the Game view to control the built-in XR Device Simulator using your keyboard and mouse.
- Press `U` for body controls. Move with `WASD` and look with the mouse. If the simulator shows hand mode, press `H` to switch to controller mode.
- Press `T` for the left controller or `Y` for the right. From the default settings, tap `3` once to switch from joystick input to hand movement. Use `WASD` to move the hand, `Q` to lower it and `E` to raise it. Press `R` to switch the mouse between rotation and translation.
- The blue outline appears at 30 cm. Move the controller within 10 cm of the object, then press and hold `G`. If you pressed too early, release and press again. Release `G` to let go. Press `F` for the trigger.
- For two-handed interactions, hold `G` with the left controller selected, press `Y`, then release `G`. The left controller keeps holding the object. Aim the right ray and tap `F` to click a tablet button, or use `G` at the bottle cap. Press `T` with `G` released to let go with the left controller.

### Development limitations and future improvements

Due to limited access to VR headsets, implementing object interactions through keyboard-controlled hand inputs has been time-consuming and challenging. To meet the current development deadline, weightlessness scripts have not yet been attached to the interactive objects in this version. In the next development stage, we plan to borrow VR equipment from the university to further refine the existing interactions and implement additional interaction tasks.

## Assignment 1 walkthrough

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
