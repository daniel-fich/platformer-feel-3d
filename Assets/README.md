# Project Platformer Feel
By Daniel Fich

A project / tech-showcase that focuses on making a very responsive 3D-platformer player- and camera controller. In other words: it focuses only on game feel without juice. Based on observations of Super Mario Oddyssey and assumptions of how parts of it is implemented.

It's recommended and intended to play with a controller.

This project is not intended to be a game. However, there are also coins to collect. A win screen will appear when they are all collected.

Project is played from `Main.unity` scene.

## Assets used
The project is very code heavy and uses few outside libraries. The following libraries etc. were used.
- Cinemachine
- TextMeshPro
- InputSystem
- (Universal render pipeline)

All the code is written by me. Various documentation, forum posts and YouTube tutorials have been supportive, but no major code blocks have been copied in. The following folders contains code I have written:
- Camera
- Player
- Misc
- Utility

## Features
### Player
- The player runs with L-stick or WASD
- The run (also called ground traverse) has acceleration and deceleration. It will maintain the speed when turning without stopping.
- Moving during a jump (aireal traverse) works differently than the ground traverse in terms of acceleration and deceleration.
- Jump height is dependent on button held down.
- The player model will turn according to movement direction.
- Jump buffering: Pressing jump slightly before landing will still cause a jump
- Coyote time: Jumping slightly after leaving a platform is possible

Technical
- The jump is split up into three parts: upward, top, downward. Each can be...
### Camera
- Is manually turned (smoothly) around the player with R-stick or the mouse.
- It's automatically turned to horizontal perpendicular player movement.
  - When the player moves perpendicular to the camera, the camera turns with them a little bit.
- Follows the player smoothly.
- Doesn't follow the player up when they jump. It only moves up when the player lands on a platform. (Unless the player moves out of the vertical ground range, then it follows them a little bit).
- Avoids collisions
  - Let's objects go inbetween the player and camera.
  - On collision: the camera will be pulled forward, until there are no more collisions between the player and camera.

## Notes
Camera collision avoidance not implemented because
- `CinemachineDecollider`
  - Let's the camera go behind objects
  - Pulls the camera to the side on collision (Not what I want)
- `CinemachineDeoccluder`
  - Doesn't let the camera go behind objects (Not what I want)
  - Pulls the camera forward on collision/occlusion
- My `CustomCinemachineDecollider`
  - Let's the camera go behind objects
  - Pulls the camera forward on collision
