# Implementation Plan: Guess-Pong (Godot C#)

**Branch**: `001-guess-pong` | **Date**: February 21, 2026 | **Spec**: [specs/001-guess-pong/spec.md](specs/001-guess-pong/spec.md)
**Input**: Feature specification for Guess-Pong (turn-based ping-pong vs AI with slow-motion prediction windows)

## Summary

Create a lightweight, cross-platform (HTML5 export, Android, iOS) 2D ping-pong game built with Godot using C# (Mono) for scripting. Core mechanics: drag-angle strikes, slow-motion prediction window (300ms trigger, 500ms decision), AI opponent with dynamic difficulty, procedurally rendered minimalist visuals, and toggle-able minimal audio. Deliverables: playable Godot scene(s), configurable physics constants as Resource files, AI controller, UI, and export templates for HTML5/Android/iOS.

## Technical Context

- **Engine/Version**: Godot 4.x with Mono support (C#). Use latest stable Godot 4 LTS if available.
- **Language**: C# (Godot Mono) for gameplay logic; GDScript may be used for small editor tools if needed.
- **Primary Packages/Tools**: Godot built-in systems (InputEvent, Physics2DServer), Godot's animation/easing utilities, optional GUT (Godot Unit Test) for testing.
- **Physics**: Godot 2D physics (PhysicsBody2D, Area2D, CollisionShape2D); implement manual velocity easing for slow-motion (avoid global engine time scale side-effects).
- **Storage**: `ConfigFile` or `File` in `user://` for audio preferences and settings; Resource scripts (`.tres`) for tunable configs (PhysicsConfig, AIConfig, AudioConfig).
- **Testing**: Godot's unit testing frameworks (GUT or built-in); manual playtests on HTML5 and mobile exports.
- **Target Platforms**: HTML5 (primary), Android, iOS (export templates via Godot). Godot HTML5 builds are typically smaller than Unity WebGL.
- **Project Type**: Godot 2D project, single main scene for MVP (res://scenes/Gameplay.tscn).
- **Performance Goals**: 60 FPS target on web and mobile where available; responsive input <50ms perceived latency.
- **Constraints**: Keep export size small (minimize audio, procedural visuals) and ensure HTML5 load time acceptable.

## Constitution Check

- **Constitution Decision**: No organizational constitution constraints are enforced for this project. Teams have autonomy over TDD, testing coverage, and review processes. Compliance gates are limited to: (1) Godot 4.x Mono C#, (2) HTML5 export <5MB target (soft limit, best effort), (3) 60 FPS performance target, (4) Landscape-only orientation.

**Build Size Gate**: HTML5 target <5MB (including all code, assets, audio). Achievable with Godot + procedural visuals + compressed audio. If target cannot be met, pivot to simpler prototype (pure HTML5/Canvas).

## Project Structure (Godot) — ACTUAL

```text
guess_it/                          # Repo root
├── .specify/                      # Plan infrastructure
├── specs/001-guess-pong/          # Spec & design docs
├── project.godot                  # Godot project config
├── Pong with C#.csproj            # C# project
├── Pong with C#.sln               # Visual Studio solution
├── pong.tscn                       # Main gameplay scene (CREATED)
├── Logic/                          # Game scripts (CREATED)
│   ├── Ball.cs                    # Ball physics & movement
│   ├── Paddle.cs                  # Paddle input & collision
│   ├── Wall.cs                    # Left/right wall bounces
│   └── CeilingFloor.cs            # Ceiling/floor bounces
├── assets/                         # Game assets (CREATED)
│   ├── ball.png                   # Ball sprite
│   ├── paddle.png                 # Paddle sprite
│   └── separator.png              # Center line
├── .godot/                        # Godot cache
└── README.md                      # Project description

**TO CREATE** (Phase 2):
├── Logic/
│   ├── GameManager.cs             # State machine & game flow
│   ├── InputManager.cs            # Drag-angle gesture detection
│   ├── AIController.cs            # AI & trajectory prediction
│   ├── SlowMotionManager.cs       # Slow-motion easing & timing
│   ├── TrailRenderer.cs           # Ball trail visualization
│   ├── AudioManager.cs            # Sound & music
│   └── HUD.cs                     # UI & score display
├── resources/                     # Config files (.tres)
│   ├── PhysicsConfig.tres
│   ├── AIConfig.tres
│   ├── AudioConfig.tres
│   └── VisualConfig.tres
├── audio/                         # Sound files (SFX + loop)
└── tests/                         # GUT or playtest suite
```

## Complexity Tracking

| Violation                 | Why Needed                                             | Simpler Alternative Rejected Because                                                |
| ------------------------- | ------------------------------------------------------ | ----------------------------------------------------------------------------------- |
| HTML5 size budget unknown | Need confirmation that Godot exports meet expectations | If strict <5MB is required, consider a pure HTML5/Canvas prototype instead of Godot |

## Phase Plan

Phase 0 — Research & Decisions (deliverable: `research.md`) (0.5-1 day)

- Confirm Godot Mono version and HTML5 export considerations (Emscripten settings, compression).
- Decide Input approach: use Godot InputEvent and pointer/touch handling; implement drag detection with gesture smoothing.
- Decide slow-motion implementation: manual velocity easing on BallController during slow-motion window.
- Decide AI algorithm: closed-form trajectory prediction using current velocity/position and wall bounce simulation.
- Decide ease curves: recommend using Godot's built-in Tweens or AnimationCurve resources; example ease values: ease-in steepness ~0.3, ease-out steepness ~0.6.
- Output `research.md` with decisions and open questions.

Phase 1 — Design & Contracts (deliverables: `data-model.md`, `contracts/*`, `quickstart.md`) (1-2 days)

- Design core data models and Resource config files: PhysicsConfig.tres, AIConfig.tres, VisualConfig.tres, AudioConfig.tres.
- Define JSON schema for tunable parameters (`contracts/game-config.schema.json`) (already added).
- Create `data-model.md` describing classes, fields, and interactions (update to Godot Resources).
- Create `quickstart.md` with environment setup (Godot + Mono) and run instructions.

Phase 2 — Implementation & Tests (deliverables: playable scene, unit and integration tests) (4-8 days)

- Scaffold Godot project and create scene `Gameplay.tscn`.
- Implement core systems: GameManager (state machine), BallController (velocity, trail via Line2D), PaddleController (input + movement lock), Collision detection, AIController, AudioManager, HUD.
- Implement slow-motion easing curves and movement lock logic (AnimationPlayer or Tween for ease curves).
- Implement drag-angle input with visual feedback (Line2D/Arrow) and input validation thresholds.
- Implement AI difficulty manager (Easy/Medium/Hard, 3-streak rules) and probabilistic miss behavior.
- Add unit and playtests via GUT or built-in test harness; manual cross-platform playtesting (HTML5 + Android + iOS).

Phase 3 — Polish & Export (deliverables: exports for HTML5/Android/iOS, playtest report) (1-3 days)

- Add audio (SFX + loop) and audio toggles persisted in `user://` config file.
- Optimize visuals for performance and reduce export size (compress audio, procedural trails, optimize shaders).
- Prepare HTML5 export and test load times; enable compression (Brotli/Gzip) on server.
- Create export presets for Android/iOS.

## Risks & Mitigations

- HTML5 size and memory limits on browsers: mitigate by minimizing audio and procedural effects, compressing builds, and lazy-loading assets if needed.
- C# Mono compatibility across platforms: verify Mono support for target Godot version and ensure build templates for HTML5 with Mono are available (HTML5 + Mono might require specific build tooling).
- Touch input variability across devices: use Godot input filtering and calibration constants exposed in `PhysicsConfig`.

## QA Checklist

- Drag-angle input: angle mapping and force mapping validated across devices and resolutions.
- Slow-motion: triggers at ~300ms, lasts 500ms, ease-in/out curves verified.
- AI: difficulty transitions (3-win/lose streaks) tested, miss rate within expected ranges.
- Audio: toggles persist and do not affect frame rate.
- Performance: stable 60 FPS on test devices; no frame spikes during slow-motion.

## Deliverables (files created by this planning step)

- `specs/001-guess-pong/plan.md` (this file)
- `specs/001-guess-pong/research.md` (Phase 0)
- `specs/001-guess-pong/data-model.md` (Phase 1)
- `specs/001-guess-pong/quickstart.md` (Phase 1)
- `specs/001-guess-pong/contracts/game-config.schema.json` (Phase 1)

## Current Project Status (Feb 21, 2026)

### ✅ Completed (Foundation Phase)

- **Godot project initialized** with C# (Mono) — `Pong with C#.csproj`
- **Scene architecture created** — `pong.tscn` with:
  - Ball (Area2D) with physics controller (`Ball.cs`)
  - Two Paddles (Left/Right, Area2D) with input handling (`Paddle.cs`)
  - Walls (LeftWall, RightWall) with reset logic (`Wall.cs`)
  - Ceiling/Floor collision handlers (`CeilingFloor.cs`)
  - Background, sprites, and collision shapes set up
- **Basic physics** — Ball acceleration, paddle movement (WASD), wall bounces

### 🔄 In Progress → Pivot to Guess-Pong Mechanics

The current codebase is a **standard Pong foundation** but does NOT yet implement Guess-Pong's turn-based AI mechanics. Required pivot:

#### Phase 2 Extended — Guess-Pong Mechanics (4-8 days)

**2a. Refactor for Turn-Based Game State** (Priority 1)

- [ ] Create `GameManager.cs` (state machine: Initializing → WaitingForStrike → SlowMotion → BallInFlight → StrikeResolve → UpdatingScore → Paused)
- [ ] Implement `InputManager.cs` to replace WASD with **drag-angle gesture detection**:
  - Detect mouse/touch drag start from paddle position
  - Calculate angle and force magnitude
  - Visual feedback: render strike angle preview (Line2D arrow)
- [ ] Modify `Paddle.cs` to support **two modes**: PlayerControlled (drag-angle) and AIControlled

**2b. Implement AI & Slow-Motion Window** (Priority 1)

- [ ] Create `AIController.cs` with:
  - Trajectory prediction (closed-form ray-cast with wall bounce simulation)
  - Difficulty levels: Easy (80% miss), Medium (50% miss), Hard (10% miss)
  - 3-streak rules for difficulty transitions
- [ ] Create `SlowMotionManager.cs`:
  - Trigger at ~300ms after ball enters flight
  - 500ms decision window with ease-in/out curves
  - Manual velocity easing (not global time scale)
  - Lock player input during outcome phase

**2c. Ball Trail & Prediction Visualization** (Priority 2)

- [ ] Extend `Ball.cs`:
  - Maintain circular buffer of recent positions (trailBuffer)
  - Use `Line2D` to render trail for visual prediction feedback
  - Update trail every frame
- [ ] Create `TrailRenderer.cs` to handle line segment updates

**2d. Audio & UI** (Priority 2)

- [ ] Create `AudioManager.cs` (SFX for strike, bounce, score, miss; loop music)
- [ ] Create `HUD.cs` (score display, difficulty indicator)
- [ ] Persist audio toggle preference in `user://` config file

**2e. Testing & Optimization** (Priority 3)

- [ ] Add unit tests (GUT) for AI prediction accuracy
- [ ] Manual playtest: drag mechanics, slow-mo timing, AI decisions
- [ ] Profile on HTML5 export; optimize trail rendering if needed

### Refactoring Notes

- **Keep existing collision/physics** from foundation (reusable)
- **Replace input handling**: WASD → drag-angle gesture
- **Add to Ball.cs**: trail buffer management, slowMotion state
- **New files needed**: GameManager, InputManager, AIController, SlowMotionManager, TrailRenderer, AudioManager, HUD, tests
- **No scene restructuring needed**: reuse `pong.tscn` node hierarchy

## Next Steps (immediate)

1. **2a-1: Create GameManager.cs** with state machine logic and orchestrate game flow.
2. **2a-2: Create InputManager.cs** to handle drag-angle gesture detection and visual feedback.
3. **2b-1: Create AIController.cs** with trajectory prediction and difficulty management.
4. **Playtest**: verify drag mechanics and slow-motion window timing before full implementation.
5. Continue with 2c/2d as features stabilize.
