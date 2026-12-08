# Crossy_roads
Small Crossy Roads game clone with Unity

## About it
This is a small clone of Crossy Roads, that is implemented as a school project.
It is compound of a welcome screen, a game scene and a game over panel. 
You can change the volume of music and sfx in the game over menu and in the main menu.

## Chore development 
This game is made with unity and with C# language. 
The chore component for the script is GameManager.cs, in which all the game controls are managed (game over, score, etc.).
The terrain generation is managed in LaneGenerator.cs, which takes as children prefabs GrassLine, a parallelogram of grass, on which the script manage generation of trees, which are also prefabs. This script also takes the prefab RoadLane, wich is genuinely an asphalt-grey parallelogram representing the road, and attached to it, there is the script RoadSpawner.cs that manage the spawn of vehicles on this road. So it also takes the prefabs of the deferents vehicles present in the game. 
Vehicles prefabs are open-source low-poly 3D assets (as well as the trees) and to those prefabs is attached a script VehiclesMover.cs, managing the movement, speed and collisions of vehicles. 
The player is a small chicken, handmade, and moves thanks to the script PlayerController.cs, the controller of the player. 
The camera is fixed on the player, so the script CameraFollows.cs get the position of the player, and calculate its position to the player, to stay at the exact same distance. 

Sfx are generated in a script, RetroSoundsGenerator.cs, to create this 8-bits sounds thats gives the retro charms. 
The music is free of rights.


## How to play
Uses "z", "q","s" and "d" to move the little chicken across the road, try to beat your best score!

Click the button "Quit" at anytime to completely quit the game.
