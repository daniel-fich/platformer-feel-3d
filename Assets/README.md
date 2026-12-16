# Project Platformer Feel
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
- Is moved (smoothly) around the player with R-stick or the mouse.
- Follows the player smoothly.
- Doesn't follow the player up when they jump. It only moves up when the player lands on a platform. (Unless the player moves out of the vertical ground range, then it follows them a little bit).

## Missing
- Camera collision avoidance
- The mouse camera movement is currently too fast

