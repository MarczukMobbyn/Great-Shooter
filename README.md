# Great Shooter (with even greater name)

A First-Person Shooter (FPS) developed in Unity, focusing on precise gunplay, resource management, and scope-based combat mechanics in a sci-fi environment.

## Gameplay Preview
![Gameplay Preview](Media/gameplay.gif)
![Screenshot](Media/screenshot1.png)

## Key Technical Features

* **First-Person Combat System:** Implementation of a responsive first-person controller coupled with precise shooting mechanics (raycast hit detection).
* **ADS & Scope Mechanics:** Dynamic field of view restriction and visual masking to simulate aiming down sights or through a tactical visor, increasing combat tension.
* **UI & Game State Management:** Real-time heads-up display tracking shield capacity, active ammunition, and manager tracking remaining enemies.
* **Enemy Entities:** 3D enemy integration with hit detection and progression logic tied directly to the elimination of hostile targets within the level.

## Built With

* **Unity Engine:** Core gameplay loop, 3D rendering, and physics.
* **C# Scripting:** Player controller, weapon systems, and UI updates.

## Project Structure

* `/Assets/Scripts:` Core C# logic for movement, shooting, and UI management.
* `/Assets/Prefabs:` Reusable assets for enemies, weapons, and canvas elements.
* `/Media:` Project documentation assets.

## How to Run

1. Clone this repository.
2. Open the project in Unity (Version 6000.0.28f1).
3. Load the main scene located in the `Assets/Scenes` folder.
4. Press Play. Use WASD to move, Mouse to look around, and Left Click to shoot.

## Author
* **Szymon Marczuk** - [GitHub Profile](https://github.com/MarczukMobbyn)
