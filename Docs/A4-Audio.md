# Orbital Rescue · A4 audio glossary

This table describes [A4-Feedback](../Assets/Scenes/A4-Feedback.unity). Each sound links to its source or its original project clip. All spatial sounds follow the named object. Non-spatial sounds stay with the listener.

| Sound | Object or event | Spatial? | Purpose |
| --- | --- | --- | --- |
| [Plastic handling](https://freesound.org/people/SpliceSound/sounds/145397/) · SFX | Pick up the main or spare water bottle | Yes, at the bottle | Identify the material and distinguish the spare by its higher pitch. |
| [Cap lift](https://freesound.org/people/lucaslara/sounds/154406/) · SFX | Lift the main bottle cap | Yes, at the cap | Confirm the cap is in the second hand. |
| [Cap return](https://freesound.org/people/lucaslara/sounds/154406/) · SFX | Release the cap | Yes, at the cap | Mark the cap returning to the bottle. |
| [Sip and swallow](https://freesound.org/people/Nickisawsome74/sounds/667132/) · SFX | Bring the open bottle to the mouth | No | Confirm one drink per approach. |
| [Metal handling](https://freesound.org/people/dynamique/sounds/554733/) · SFX | Grab the wrench or practice blaster | Yes, at the prop | Give the wrench a lower, heavier sound. |
| [Stone handling](../Assets/Audio/A4/Rock.wav) · SFX | Pick up the meteorite | Yes, at the rock | Distinguish debris from tools and bottles. |
| [Prop release](../Assets/Audio/A4/Release.wav) · SFX | Release a prop or the panel | Yes, at the prop | Confirm the hand has let go. |
| [Socket lock](../Assets/Audio/A4/Socket.wav) and [removal](../Assets/Audio/A4/Release.wav) · SFX | Attach a prop to the socket or take it out | Yes, at the socket | Distinguish a successful placement from an ordinary release. |
| [Debris accepted](https://freesound.org/people/SamsterBirdies/sounds/581603/) · SFX | The recycling bin collects the meteorite | No | Confirm recovery even after the rock disappears. |
| [Placement error](../Assets/Audio/A4/Error.wav) · SFX | An incorrect grabbable prop enters the bin | Yes, at the bin | Indicate that the prop was rejected. |
| [Sci-fi pulse](https://opengameart.org/content/sci-fi-sounds) · SFX | The virtual practice prop activates | Yes, at the prop | Confirm each registered shot. |
| Target Destroyed · SFX | The practice target registers a hit | Yes, at the target | Connect the impact sound with the blue marker. |
| [Scope ticks](../Assets/Audio/A4/Tick.wav) · SFX | The scope overlay appears or disappears | No | Indicate the overlay state with a high or low click. |
| [Device handling](https://freesound.org/people/samijoslapaho/sounds/463344/) · SFX | Pick up the control tablet | Yes, at the tablet | Give the device its own tactile sound. |
| [Projection startup](https://freesound.org/people/Qvantor/sounds/878250/) · SFX | The holographic display opens | Yes, at the display | Direct attention to the newly visible interface. |
| [Panel grab](../Assets/Audio/A4/Tick.wav) · SFX | Grab the projected panel to move it | Yes, at the panel | Confirm selection before repositioning. |
| [Touch confirmation](https://freesound.org/people/Jofae/sounds/367997/) · SFX | Select a page, return or press Play | Yes, at the tablet | Confirm a registered tap and distinguish back and play commands by pitch. |
| [Pause and volume ticks](../Assets/Audio/A4/Tick.wav) · SFX | Pause playback or move the volume control | Yes, at the tablet | Make changes audible even when music is muted. |
| [Teleport sweep](https://freesound.org/people/Qvantor/sounds/878250/) and [jump cue](../Assets/Audio/A4/Release.wav) · SFX | A teleport or jump starts | No | Confirm movement without anchoring the sound to the previous position. |
| [Server hum](https://freesound.org/people/Qvantor/sounds/883869/) · SFX | The cabin supercomputer runs | Yes, at the cabinet | Help the player locate the equipment. |
| [Fan loop](https://freesound.org/people/loganzsound/sounds/873136/) · SFX | The ceiling fan runs | Yes, overhead | Give the ventilation system a local sound. |
| [Cabin ambience](https://freesound.org/people/Tim_Verberne/sounds/576097/) · Environment | Inside the station | No | Maintain a continuous background across the cabin. |
| [Suit breathing](https://freesound.org/people/Mediasaur/sounds/788056/) · Environment | Cross the outer hatch onto the deck | No | Replace cabin noise with sound heard inside the helmet. |
| [Opening music](https://freesound.org/people/DZeDeNZ/sounds/546390/) · Music / Intro | The scene starts | No | Introduce the station, then fade into ambience. |
| Space Oddity · Music | The tablet plays the existing A3 track | No | Provide player-controlled music independent of the opening. |

## Clip credits

The new clips are in [Assets/Audio/A4](../Assets/Audio/A4). Freesound excerpts use the high-quality MP3 previews. The Kenney clip comes from the Sci-Fi Sounds pack. The five synthesized effects were created for this project. The existing A3 target sound and tablet song remain separate from these new assets.

| Clip | Source | License | Preparation |
| --- | --- | --- | --- |
| [Accepted.wav](../Assets/Audio/A4/Accepted.wav) | [Beep confirmation OK by SamsterBirdies](https://freesound.org/people/SamsterBirdies/sounds/581603/) | CC0 | HQ MP3 preview, mono, level and fades |
| [Bottle.wav](../Assets/Audio/A4/Bottle.wav) | [Plastic Bottle Handling by SpliceSound](https://freesound.org/people/SpliceSound/sounds/145397/) | CC0 | HQ MP3 preview, handling excerpt 37.13–37.46s |
| [Breath.wav](../Assets/Audio/A4/Breath.wav) | [Masked_Breathing_Loop by Mediasaur](https://freesound.org/people/Mediasaur/sounds/788056/) | CC0 | HQ MP3 preview, peak control and crossfaded mono helmet loop |
| [Cabin.wav](../Assets/Audio/A4/Cabin.wav) | [S_L_2_Scifi_Room_Ambience_05.wav by Tim_Verberne](https://freesound.org/people/Tim_Verberne/sounds/576097/) | CC0 | HQ MP3 preview, crossfaded stereo loop |
| [CapClose.wav](../Assets/Audio/A4/CapClose.wav) | [BottleCap Open:Close_1-2.aif by lucaslara](https://freesound.org/people/lucaslara/sounds/154406/) | CC0 | HQ MP3 preview, return excerpt 6.538–6.975s |
| [CapOpen.wav](../Assets/Audio/A4/CapOpen.wav) | [BottleCap Open:Close_1-2.aif by lucaslara](https://freesound.org/people/lucaslara/sounds/154406/) | CC0 | HQ MP3 preview, opening excerpt 1.415–1.963s |
| [Computer.wav](../Assets/Audio/A4/Computer.wav) | [Server Room Ambience by Qvantor](https://freesound.org/people/Qvantor/sounds/883869/) | CC0 | HQ MP3 preview, crossfaded mono loop |
| [Drink.wav](../Assets/Audio/A4/Drink.wav) | [Drinking/swallowing by Nickisawsome74](https://freesound.org/people/Nickisawsome74/sounds/667132/) | CC0 | HQ MP3 preview, sip and swallow excerpt 0.225–1.70s |
| [Error.wav](../Assets/Audio/A4/Error.wav) | Orbital Rescue | Original | Synthesized tones and filtered noise |
| [Hologram.wav](../Assets/Audio/A4/Hologram.wav) | [UI Panel Slide In by Qvantor](https://freesound.org/people/Qvantor/sounds/878250/) | CC0 | HQ MP3 preview, mono, level and fades |
| [Intro.wav](../Assets/Audio/A4/Intro.wav) | [Intro-ambient by DZeDeNZ](https://freesound.org/people/DZeDeNZ/sounds/546390/) | CC0 | HQ MP3 preview, level and fades |
| [Laser.wav](../Assets/Audio/A4/Laser.wav) | [Sci-fi Sounds, laserSmall_003.ogg by Kenney](https://opengameart.org/content/sci-fi-sounds) | CC0 | mono, level and fades |
| [Metal.wav](../Assets/Audio/A4/Metal.wav) | [Small metal objects moving by dynamique](https://freesound.org/people/dynamique/sounds/554733/) | CC0 | HQ MP3 preview, handling excerpt 25.515–25.995s |
| [Release.wav](../Assets/Audio/A4/Release.wav) | Orbital Rescue | Original | Synthesized tones and filtered noise |
| [Rock.wav](../Assets/Audio/A4/Rock.wav) | Orbital Rescue | Original | Synthesized tones and filtered noise |
| [Socket.wav](../Assets/Audio/A4/Socket.wav) | Orbital Rescue | Original | Synthesized tones and filtered noise |
| [Tablet.wav](../Assets/Audio/A4/Tablet.wav) | [hands on phone noise.mp3 by samijoslapaho](https://freesound.org/people/samijoslapaho/sounds/463344/) | CC0 | HQ MP3 preview, handheld excerpt 7.115–7.452s |
| [Tick.wav](../Assets/Audio/A4/Tick.wav) | Orbital Rescue | Original | Synthesized tones and filtered noise |
| [Touch.wav](../Assets/Audio/A4/Touch.wav) | [Sci Fi Interface by Jofae](https://freesound.org/people/Jofae/sounds/367997/) | CC0 | HQ MP3 preview, mono, level and fades |
| [Vent.wav](../Assets/Audio/A4/Vent.wav) | [Old Air Conditioner Loop by loganzsound](https://freesound.org/people/loganzsound/sounds/873136/) | CC0 | HQ MP3 preview, crossfaded mono loop |
