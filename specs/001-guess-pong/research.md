# research.md — Guess-Pong Phase 0 Research

## Purpose

Resolve open technical decisions that affect architecture and implementation.

## Questions and Decisions

1. Engine Choice

- Choice: Godot 4.x with Mono (C#) support. Rationale: Godot is lightweight, exports efficiently to HTML5, and supports C# for a familiar workflow.

2. HTML5 Build Size

- Observation: Godot HTML5 exports are generally smaller than Unity WebGL. The spec's web-size constraint becomes more feasible, but asset budgeting (audio compression, minimal shaders) remains important.

3. Slow-Motion Implementation

- Choice: Manual velocity easing on BallController instead of global engine time scale. Rationale: Avoids side-effects on audio/timers and gives deterministic control over the ball's motion.

4. Input System

- Choice: Godot InputEvent handling for touch and pointer; implement drag detection with smoothing and simple gesture thresholds for strike angle/force.

5. AI Algorithm

- Approach: Predict landing X using a discrete simulation of the ball's current velocity and position including bounces against side walls. During slow-motion window, AI uses predicted X and moves to intercept; probabilistic miss based on difficulty level.

6. Visuals

- Approach: Procedural primitives (CircleShape2D, Rectangle) + Line2D for trails. Use lightweight CanvasItem shaders for glow and trail fade. Avoid large texture atlases.

7. Audio

- Strategy: Minimal SFX + short background loop. Compress audio (OGG), persist toggles in a `user://` config file.

## Open Questions (NEEDS CLARIFICATION)

- Confirm acceptable HTML5 build size target for Godot exports.
- Confirm specific Godot + Mono version to lock CI/build agents.
- Confirm whether any external analytics/telemetry or A/B frameworks are required.

## Recommendations

- Proceed with Godot 4.x (Mono) and plan for HTML5 optimizations. If an ultra-small web package (<5MB) is strictly required, consider a hand-coded HTML5 prototype; otherwise Godot is recommended for rapid cross-platform iteration.

---

Generated: February 21, 2026
