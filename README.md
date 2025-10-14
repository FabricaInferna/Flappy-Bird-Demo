# Flappy Bird Demo

## Overview
Flappy Bird Demo is a Unity project that recreates the classic side-scrolling gameplay. It demonstrates a complete game loop, clear code structure, and extensive comments, making it suitable for study, rapid prototyping, or as a starting point for your own variations.

## Requirements
- Unity 2022 or newer (match the project version when possible)
- macOS, Windows, or Linux

## Getting Started
1. Clone or download this repository.
2. Open the project folder with Unity Hub.
3. Load the scene located at `Assets/Scenes/GameScene.unity` (if it exists in your clone).
4. Press the Play button in the Unity Editor.

## Controls
- `Space` / `W` / `Up Arrow` / Left Mouse Button: Make the bird flap
- Start: Press any flap key while on the menu screen
- Scoring: Pass through a pipe to gain points
- Game Over: After colliding with a pipe, the bird falls to the ground, then the game restarts automatically

## Project Structure
```
Assets/
  Audios/           Audio clips (both WAV and MP3 versions)
  Scripts/
    AudioManager.cs    Global audio playback manager
    BackgroundLoop.cs  Infinite scrolling background
    Bird.cs            Bird movement, input, collision
    GameConst.cs       Global constants
    GameManager.cs     Game state, score, and flow control
    Pipe.cs            Pipe movement, scoring, recycling
    PipeSpawner.cs     Pipe spawning and pooling
    ScoreDisplay.cs    Sprite-based score display
    UIController.cs    Menu, HUD, and game over UI
```

## License
This project is provided for unrestricted use. You may use, modify, and distribute the source and included assets without additional permission. (Please respect third-party licenses if you add external assets.)


