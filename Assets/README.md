# Project Platformer Feel
A project that focuses on making a very responsive 3D-platformer player and camera controller. In other words: it focuses only on game feel without juice. Based on observations of Super Mario Oddyssey and assumptions of how it is implemented.

Mostly written by me. A couple assets like Cinemachine is used.

It's recommended and intended to play with a controller.

## Features


### Player
- The player runs with L-stick or WASD
- The run (also called traverse) has acceleration and deceleration. It will maintain the speed when turning without stopping.
- Jump height is dependent on button held down.
- The player model will turn according to movement direction.

Technical
- The jump is split up into three parts: upward, top, downward. Each can be...
### Camera
- Is manually turned (smoothly) around the player with R-stick or the mouse.
- It's automatically turned to horizontal perpendicular player movement.
  - When the player moves perpendicular to the camera, the camera turns with them a little bit.
- Follows the player smoothly.
- Doesn't follow the player up when they jump. It only moves up when the player lands on a platform. (Unless the player moves out of the vertical ground range, then it follows them a little bit).

## Missing
- Camera collision avoidance
- The mouse camera movement is currently too fast

