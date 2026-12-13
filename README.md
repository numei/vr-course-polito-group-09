# Orbital Rescue

vr-course-polito-group-09

An astronaut restores a debris-damaged space station. The intended five-to-ten-minute VR experience follows a mission briefing, an airlock transition, debris collection and power-interface repair. A1 establishes the environment layout through a desktop first-person walkthrough.

[A0 working document](https://docs.google.com/document/d/1Pux0m5rE4q6pS4W2nduYv1G0DQx8AVyatSrTpV7JYqw/edit?tab=t.0#heading=h.nauhafqlymq3) · [References and floor plan](Docs/blockout-plan.png)

## Run

1. Check out `assignment-1` and add the repository root to Unity Hub.
2. Open with **Unity 6000.4.4f1** and allow Package Manager to resolve dependencies.
3. Open **`Assets/Scenes/Blockout.unity`** and press **Play**. Click the Game view if the mouse is not captured.
4. Walk through the mission area, airlock and exterior platform, then return.

| Action          | Keyboard / mouse | Gamepad                                          |
| --------------- | ---------------- | ------------------------------------------------ |
| Move            | WASD / arrows    | Left stick                                       |
| Look            | Mouse            | Right stick                                      |
| Sprint          | Hold Shift       | Hold left stick press                            |
| Release cursor  | Escape           | Start (toggle)                                   |
| Resume          | Left click       | South button / Start                             |
| Return to spawn | R                | Select / back                                    |
| Activate UI     | SPACE            |                                                  |
| Trigger the gun | F                |Trigger unnder the single hand controling model   |
| Trigger the ray | F                |Trigger                                           |


## Assignment 3: Interaction

**Scene to open:** `Assets/Scenes/A3-Interaction.unity`  
**Setup:** Single scene containing the A2 environment, lighting and A3 interactions.  
**Project type:** VR

[Watch VR Interaction Demo]
**Grad&Release Objects:** (https://vimeo.com/1254971738?share=copy&fl=sv&fe=ci)
**Gun Shooting:** (https://vimeo.com/1254971735?share=copy&fl=sv&fe=ci)
**Tablet&UI:** (https://vimeo.com/1254971736?share=copy&fl=sv&fe=ci)

### Four decisions

- **Sensor:** Proximity-based overlap detection using `Physics.OverlapSphere`, with a radius of 0.3 metres around each hand. XR Interaction Toolkit interactors, including grab and ray interactors, detect and select objects for interaction.
- **Signifier:** A blue outline highlight appears when either hand approaches an interactable object within 0.3 metres, indicating that the object is available for interaction. Introduction prompts provide additional guidance.
- **Contract:** The XR Interaction Toolkit Interactor–Interactable interaction model, using components such as `XRGrabInteractable`, `XRRayInteractor` and `XRSocketInteractor` to provide a consistent interaction mechanism.
- **Feedback:** Interactions provide immediate, perceivable feedback through object movement, holographic UI changes, visual effects, animations and audio cues. Shooting interactions provide additional feedback through shooting sounds and blue hit marks.

### Interactable objects (non-VR projects)

Not applicable. This is a VR project; see the XR Interaction Toolkit interactions below.

### XR Interaction Toolkit interactions (VR projects only)

The following table describes the interactable objects organised in the Unity Hierarchy and the interactions implemented in the scene.

| Object | Interaction used | What happens |
| --- | --- | --- |
| BottleWater | XR Grab Interactable | Grab, move and release the bottle using either hand. The bottle follows the hand movement while being held. |
| SocketInteraction | XR Socket Interactor | Detects compatible interactable objects when they are placed inside the socket area and triggers the corresponding socket interaction. |
| town-recycling-bin-kit_litter-bin | XR Socket Interactor / Socket Interaction | Allows the user to place compatible objects, such as the bottle, into the recycling bin. |
| Wrench | XR Grab Interactable | Grab, move and release the wrench using either hand. |
| Gun 1 | XR Grab Interactable + New Input System | Grab the gun with one hand. Press Z to enter aiming mode and release Z to return to the normal view. Press F to fire a bullet with a shooting sound. |
| darts (1) (Shooting Target) | Bullet Collision Detection | Detects bullet impacts. A blue hit mark appears instantly at the collision point and automatically disappears after 3 seconds. The target can be hit repeatedly, triggering the hit mark effect each time. |
| ControlTablet | XR Grab Interactable + XR Ray Interactor | Grab the tablet to activate its interaction. The tablet displays a holographic interface with three sections: spacecraft status, astronaut health status, and entertainment. Use the right-hand ray interactor to select UI buttons, switch between panels, and control music playback. |

### Notes for the reviewer

- The project can be tested in Unity Play Mode using the XR Interaction Simulator, without a physical VR headset.
- Both left and right hands can be used to interact with objects.
- Blue outline highlights indicate which interactable objects are within the hand proximity detection range.
- Follow the in-scene introduction prompts to discover the available interactions.
- The project uses XR Interaction Toolkit version 3.4.1.

### Development limitations and future improvements

Due to limited access to VR headsets, implementing object interactions through keyboard-controlled hand inputs has been time-consuming and challenging. To meet the current development deadline, weightlessness scripts have not yet been attached to the interactive objects in this version. In the next development stage, we plan to borrow VR equipment from the university to further refine the existing interactions and implement additional interaction tasks.