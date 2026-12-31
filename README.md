# DARENA06, stage 1

## Run
1. Unity Hub: new project with the **3D (URP)** template (Unity 2022.3 LTS or Unity 6).
2. Copy `Assets/` and `Blender/` into the project root.
3. Optional, for the Blender models: `blender --background --python Blender/generate_assets.py`
   from the project root. Without them the game uses primitive shapes.
4. Edit > Project Settings > Player > Active Input Handling: **Both**.
5. Menu **DARENA06 > Setup Project**, then Play.

Editor controls: WASD move, drag right side to look, E interact / next line, Shift run, Space jump.

## iOS build (needs a Mac with Xcode)
1. File > Build Settings > iOS > Switch Platform.
2. Player Settings: set a Bundle Identifier. Scripting backend IL2CPP, ARM64.
3. Build, open the Xcode project, choose your Team under Signing & Capabilities.
4. Connect the iPhone and Run.

## What is in it
See PROGRESS.md. Driving: joystick up/down for gas and reverse, left/right to steer,
brake and exit buttons on the right (editor: WASD, Space brake, E exit).
The map is a compressed, approximate Béjaïa, not a survey.
