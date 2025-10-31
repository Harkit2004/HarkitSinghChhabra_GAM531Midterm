# 3D Hallway Exploration with Flashlight

A first-person 3D hallway exploration application built with OpenTK (OpenGL for C#). Navigate through a zig-zag corridor with realistic lighting and collision detection.

## Demo

https://github.com/user-attachments/assets/f1adb2cc-7f7d-4c29-970a-fa3726f0a405

## Description

This project demonstrates 3D graphics programming using OpenGL through OpenTK. Features include textured geometry rendering, Phong lighting with a toggleable flashlight, first-person camera controls, and wall collision detection. The player explores a dark hallway using a spotlight that can be turned on and off.

## Gameplay Instructions

### Controls
- **W/A/S/D** - Move forward/left/backward/right
- **Mouse** - Look around (first-person view)
- **E** - Toggle flashlight on/off
- **ESC** - Exit

### Objective
Navigate through the zig-zag hallway using your flashlight to see in the darkness. Collision detection prevents walking through walls.

## Features Implemented

### Core Features
- **Window & Rendering Loop**: OpenTK GameWindow with continuous rendering and depth testing
- **Geometry**: 6 connected hallway sections with 80+ vertices using VAO/VBO/EBO
- **Texturing**: Brick texture applied to all surfaces with proper UV mapping
- **Phong Lighting**: 
  - Ambient: Low 0.07 strength for dark atmosphere
  - Diffuse: Distance-based attenuation
  - Specular: Reduced highlights (0.3 strength)
- **Camera Control**: Mouse look (pitch/yaw) + WASD movement on horizontal plane
- **Interaction**: Toggle flashlight with 'E' key, affecting real-time lighting
- **Code Structure**: Clean class separation (Game, Camera, Shader, Texture) with documentation

### Bonus Features
- **Collision Detection**: Physics-based boundary checking prevents wall clipping
- **Advanced Lighting**: Spotlight cone (25° inner, 35° outer) with smooth falloff and distance attenuation
- **Enhanced Interaction**: Dynamic light position based on camera orientation

## How to Build/Run

### Prerequisites
- .NET 6.0 or higher
- Visual Studio 2022, VS Code, or Rider (optional)

### NuGet Dependencies
- OpenTK (v4.7.7+)
- StbImageSharp (v2.27.14+)

### Build Instructions

**Using Visual Studio:**
1. Open solution file
2. Restore NuGet packages
3. Build (F6) and Run (F5)

**Note**: Ensure shader files (`.glsl`) and texture assets are set to "Copy to Output Directory" in file properties.

**Using .NET CLI:**
```bash
dotnet restore
dotnet build
dotnet run
```

### Project Structure
```
GAMMidterm/
├── Game.cs
├── Program.cs
├── Utility/
│   ├── Camera.cs
│   ├── Shader.cs
│   └── Texture.cs
├── Shaders/
│   ├── vertex.glsl
│   └── fragment.glsl
└── Assets/
    └── brick-wall.jpg
```
