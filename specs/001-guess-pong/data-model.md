# data-model.md — Guess-Pong

## Purpose

Describe core data entities, their fields, and relationships for implementation.

## Entities

- Ball (BallController.cs / Resource config)
- position: Vector2
- velocity: Vector2
- radius: float
- speedMultiplier: float (cumulative 1% per bounce)
- trailBuffer: circular buffer of recent positions (for rendering trail)

- Paddle (PaddleController.cs)
  - x: float (horizontal position)
  - width: float
  - height: float
  - isPlayerControlled: bool
  - isMovementLocked: bool

- GameState (GameManager.cs)
  - enum { Initializing, WaitingForStrike, BallInFlight, SlowMotion, Approaching, StrikeResolve, UpdatingScore, Paused }
  - currentState: GameState
  - scoreTop: int
  - scoreBottom: int
  - rallyCount: int

- AIController (AIController.cs)
  - difficultyLevel: enum { Easy (25% miss), Medium (50% miss), Hard (70% miss) }
  - consecutivePlayerWins: int (resets on win streak of 3 or first loss)
  - consecutivePlayerLosses: int (resets on loss streak of 3 or first win)
  - missRate: float (derived from difficulty: 0.25, 0.50, 0.70 respectively)

- PhysicsConfig (Godot Resource .tres)
  - baseSpeed: float (initial ball speed, pixels/second)
  - bounceElasticity: float (velocity multiplier on wall bounce, typically 1.0 for perfect reflection)
  - slowMotionTriggerMs: int (300 - distance in ms before ball reaches paddle)
  - slowMotionDurationMs: int (500 - decision window length)
  - slowMotionEaseInCurve: AnimationCurve (deceleration curve, steepness ~0.3)
  - slowMotionEaseOutCurve: AnimationCurve (acceleration curve, steepness ~0.6)
  - Note: NO gravity (arcade physics; motion is purely velocity-based)

- AudioConfig (Godot Resource .tres)
  - musicOn: bool
  - sfxOn: bool
  - musicVolume: float (0.0-1.0)
  - sfxVolume: float (0.0-1.0)

## Relationships

- GameManager owns instances of Ball, two Paddle prefabs, AIController and references to config ScriptableObjects.
- BallController updates trailBuffer every frame; renderer uses it to draw trail.

## Serialization

- Use Godot Resource (.tres) files for tuning (PhysicsConfig, AIConfig, AudioConfig)
- Use ConfigFile in `user://` directory for persistable user settings (audio toggles, game preferences)
- All resources support hot-reload during playtesting for rapid iteration

---
