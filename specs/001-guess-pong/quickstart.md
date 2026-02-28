# quickstart.md — Guess-Pong (Godot 4 C#) Quickstart

## Prerequisites

- Godot 4.6+ with .NET/C# support installed
- .NET 8 SDK installed (`dotnet --version`)
- Optional: Godot export templates for HTML5, Android, iOS

## Open the Project

1. Clone the repository and checkout branch `001-guess-pong`.
2. Open Godot and import project folder `guess_it` (repo root).
3. Verify main scene is `res://pong.tscn`.

## Run the Game

1. Press `F5` in Godot to run.
2. Drag from the player paddle area to strike the ball.
3. Press `Esc` to open/close pause menu.

## Build and Validate C# Scripts

Run from repository root:

```powershell
dotnet build "Pong with C#.csproj"
```

## Config Tuning

Update these resources in Godot Inspector or text:

- `res://resources/PhysicsConfig.tres`
- `res://resources/AIConfig.tres`
- `res://resources/AudioConfig.tres`

## Export Targets

In Godot:

1. Project -> Export.
2. Add presets for HTML5 / Android / iOS.
3. Export each target and run smoke tests (input, audio toggles, slow-motion timing, scoring).
