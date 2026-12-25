# Animated Train Scene

## Run in Visual Studio (Windows)
1. Install Visual Studio 2022 with the ".NET desktop development" workload (.NET 8 SDK).
2. Unzip, then open `TrainScene.csproj`.
3. NuGet restores OpenTK 4.8.2 and NAudio 2.2.1 automatically (internet needed once).
4. Press F5. Needs a graphics driver with OpenGL 3.3 or newer.

## Keys
Space pause/resume, Up/Down speed (0-300), Left/Right direction,
N day/night, W whistle, Esc exit.

## Sounds
`Sounds/whistle.wav` and `Sounds/train.wav` are included. You can replace them
with your own WAV files using the same names. The app runs without them.

## Structure
    TrainScene/
      TrainScene.csproj  Program.cs  Game.cs  Shader.cs  Renderer.cs  Shapes.cs
      Train.cs  House.cs  Tree.cs  Bird.cs  Cloud.cs  Scenery.cs  AudioManager.cs
      Shaders/shader.vert  Shaders/shader.frag
      Sounds/whistle.wav   Sounds/train.wav
