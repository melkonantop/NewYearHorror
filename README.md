# New Year Horror — Unity prototype

A first-person New Year horror prototype for Unity 6. The apartment is generated at runtime by scripts, so this repository currently contains source code rather than a finished Unity project with imported art assets and a ready-made scene.

## What is in this build

- First-person movement, mouse look, sprint and crouch.
- Interact system with on-screen prompts.
- Runtime apartment blockout with living room props, bedroom props, kitchen counter, fridge, Christmas tree and balcony.
- Open/close doors, room light switches and windows.
- Two staged power outages and a hallway fuse-box interaction.
- Optional dumpling-cooking sequence in the kitchen.
- Intro quest chain: take off outerwear, get the decorations box from the balcony, decorate the tree, collect delivery, put groceries away.
- Five hidden mandarin collectibles and a counter.
- Flashlight on F.
- Closet and under-bed hiding interactions. The closet is safe; the bed is deliberately unsafe.
- A hooded intruder with basic patrol, sight and running-noise awareness. It is activated after the intro quest chain.
- A small original Snake mini-game on the computer.
- Procedurally generated, original low-volume winter ambience.
- Main menu with New Game, Continue, Settings and Exit.
- Settings for ambience volume and mouse sensitivity, saved between launches.
- PlayerPrefs objective-stage and collectible-count save helpers.
- PlayerPrefs stage and collectible-count save helpers.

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

This is a larger playable foundation, not the finished full-length game yet. It has not been opened or tested in the user's Unity editor from this repository. The detailed apartment recreation, full delivery/food/tea sequences, final escape to the Alfa RM3, police ending, polished models/materials/lighting, main menu/settings, and full save/continue flow remain to be built and tested.