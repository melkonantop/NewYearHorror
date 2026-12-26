# New Year Horror — Unity prototype

A first-person New Year horror prototype for Unity 6. The apartment is generated at runtime by scripts, so this repository currently contains source code rather than a finished Unity project with imported art assets and a ready-made scene.

## What is in this build

- First-person movement, mouse look, sprint and crouch.
- Interact system with on-screen prompts.
- Runtime apartment blockout with living room props, bedroom props, kitchen counter, fridge, Christmas tree and balcony.
- Open/close doors, room light switches and windows.
- Two staged power outages and an in-apartment fuse-box interaction.
- Optional dumpling-cooking sequence in the kitchen.
- Intro quest chain: take off outerwear, get the decorations box from the balcony, decorate the tree, collect delivery, put groceries away.
- Six hidden mandarin collectibles and a counter.
- Flashlight on F.
- Closet and under-bed hiding interactions. The closet is safe; the bed is deliberately unsafe.
- A hooded intruder with basic patrol, sight and running-noise awareness. It is activated after the intro quest chain.
- An outdoor escape path and a basic Alfa RM3 interaction that triggers a simple ending screen once the intruder is active.
- A small original Snake mini-game on the computer.
- Procedurally generated, original low-volume winter ambience.
- Main menu with New Game, Continue, Settings and Exit.
- Settings for ambience volume and mouse sensitivity, saved between launches.
- PlayerPrefs objective-stage and collectible-count save helpers.

## Setup in an existing Unity 6 project

1. Download this repository as ZIP.
2. Copy the `Assets/Scripts` folder into the `Assets` folder of your Unity project.
3. In the scene, create an empty GameObject named `GameManager`.
4. Add the `NewYearBootstrap` component to it.
5. In **Edit → Project Settings → Player → Active Input Handling**, choose **Both** (or **Input Manager (Old)**), then restart Unity if requested.
6. Press Play.

The bootstrap creates the apartment and player at runtime. Remove or disable any old prototype generator so that only one player and one bootstrap are active.

## Controls

| Key | Action |
|---|---|
| WASD | Move |
| Mouse | Look |
| Left Shift | Run |
| Left Ctrl | Crouch |
| E | Interact / enter or leave a hiding place |
| F | Toggle flashlight |
| Escape | Release / recapture mouse |
| Arrow keys | Play the computer Snake mini-game |
| Enter | Restart Snake after game over |

## Important status

This is a larger playable foundation, not the finished full-length game yet. It has not been opened or tested in the user's Unity editor from this repository. The apartment is still a primitive blockout, not a detailed recreation. Delivery, food and tea are represented only by simple quest interactions; the dumpling activity is a separate optional mini-sequence. The escape interaction currently triggers a simple ending screen, not a full motorcycle-driving section or police dialogue. The bathroom is only a placeholder hiding spot, the intruder AI is basic, and the save system does not yet restore the full world state. Polished models, materials, lighting, full narrative sequences and thorough playtesting remain outstanding.