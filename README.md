# New Year Horror — Unity project

Playable first-person prototype source for Unity 6.

## Setup
1. Open your Unity project.
2. In the repository, open `Assets/Scripts`.
3. Create the same folder in your Unity project's `Assets` folder.
4. Download the C# files from this repository into that folder.
5. In Unity, create an empty GameObject named `NewYearBootstrap` and add the `NewYearBootstrap` component.
6. Press Play. The bootstrap builds a small apartment scene at runtime.

## Controls
- WASD — move
- Mouse — look
- Left Shift — run
- E — interact
- Escape — release/capture mouse

## Current scope
This first uploaded build is a playable foundation: first-person movement, a generated apartment blockout, doors, lights, interaction prompts, and a small objective sequence. It is not yet the complete story game described in the design brief. More rooms, detailed props, quests, enemy AI, save system, minigame, and ending still need to be added and tested in Unity.

## Compatibility
Uses Unity's built-in 3D physics and legacy Input API. Set **Active Input Handling** to **Both** or **Input Manager (Old)** in Project Settings > Player.
