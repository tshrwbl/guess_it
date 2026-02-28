# Guess-Pong Project Constitution

**Version**: 1.0 | **Ratified**: February 21, 2026 | **Last Amended**: February 21, 2026

## Core Principle: Autonomy with Technical Gates

### I. Process Autonomy

This project operates with **NO organizational process constraints** (no mandatory TDD, no testing coverage thresholds, no formal code review process). Implementation teams have autonomy to choose development methodology, testing strategy, and code review practices that suit their workflow.

**Rationale**: Lightweight indie game project; rapid iteration and experimentation valued over process rigor for MVP delivery.

### II. Technical Gates (Non-Negotiable)

The following technical constraints are **MANDATORY** and supersede all other decisions:

#### Gate 1: Engine & Language

- **MUST**: Use Godot 4.x with Mono (C#) for core gameplay logic
- **RATIONALE**: User requirement; ensures lightweight, multi-platform deployment

#### Gate 2: HTML5 Build Size

- **TARGET**: <5MB for HTML5 export (including code, assets, audio)
- **STRATEGY**: Procedural rendering (no sprite sheets), compressed audio (<2.5MB), Godot's native compression
- **FALLBACK**: If <5MB cannot be achieved through optimization, consider pivot to pure HTML5/Canvas prototype
- **RATIONALE**: Web delivery requires small file size for fast load times and accessibility

#### Gate 3: Performance

- **MUST**: Achieve 60 FPS target on web browsers and mobile devices
- **MUST**: Input latency <50ms for drag-angle gestures (perceived responsiveness)
- **RATIONALE**: Core gameplay mechanic depends on precise, responsive input and smooth visual feedback

#### Gate 4: Orientation & Platforms

- **MUST**: Landscape-only orientation (width > height)
- **MUST**: Support HTML5 (primary), Android, iOS exports via Godot
- **RATIONALE**: User specification for touch-based gameplay across devices

### III. Physics Model Clarification (Arcade)

**Decision**: Game uses **arcade physics with NO gravity**. Ball motion is purely velocity-based (linear motion without gravitational acceleration).

- No gravitational force or vertical acceleration
- Ball velocity vector (vx, vy) updates via strike angle/force and bounce reflections only
- Slow-motion implemented via easing curves on velocity, not time scaling

**Rationale**: Arcade pong feel, predictable ball trajectories for trajectory prediction AI, simplicity and performance.

### IV. AI Difficulty Specification (Locked)

**Decision**: Three fixed difficulty levels with defined miss rates:

- **Easy**: 25% miss rate (75% catch rate)
- **Medium**: 50% miss rate (50% catch rate)
- **Hard**: 70% miss rate (30% catch rate)

Difficulty advances/downgrades on 3-win/loss streaks. Consistent between spec, plan, data-model, and tasks.

**Rationale**: Fixed values simplify testing, tuning, and reproducibility; range-based would add unpredictability.

### V. Input Validation Specification (Locked)

**Decision**: Drag-angle gesture validation and force mapping:

- Minimum validation threshold: **15px** (drag must be ≥15px to register as valid)
- Minimum force trigger: **20px** (20px maps to 10% power)
- Force range: **15-150px** maps to **5%-100%** power (proportional)
- Maximum drag: **150px or more** = 100% power

**Rationale**: 15px validation prevents accidental strikes; 20px minimum force provides intuitive mapping; proportional 5% at 15px gives feedback on short drags.

## Governance

**Constitution supersedes all other decision documents** (spec.md, plan.md, tasks.md). If a conflict arises between this constitution and other documents, this constitution is authoritative.

**Amendments require**:

1. Documentation of the change with rationale
2. Verbal/written confirmation from project lead
3. Update to this file with new "Last Amended" date

**Compliance responsibility**: Implementation teams self-certify compliance with technical gates (build size, FPS, input latency). Verification occurs during Phase 9 (Testing & Optimization).

---

## Decisions Locked for Implementation

| Decision                            | Gate          | Status    |
| ----------------------------------- | ------------- | --------- |
| Godot 4.x Mono C#                   | Gate 1        | ✅ Locked |
| HTML5 <5MB target                   | Gate 2        | ✅ Locked |
| 60 FPS + <50ms latency              | Gate 3        | ✅ Locked |
| Landscape + Web/Mobile              | Gate 4        | ✅ Locked |
| Arcade (no gravity) physics         | Physics Model | ✅ Locked |
| AI difficulties 25/50/70%           | AI Spec       | ✅ Locked |
| Input 15px validation, 20px force   | Input Spec    | ✅ Locked |
| Process autonomy (no mandatory TDD) | Process       | ✅ Locked |

---

## Process Notes

- **No code review mandate**: Teams may choose peer review, pair programming, solo review, or no review
- **No testing mandate**: Teams may choose TDD, BDD, test-after, manual testing, or none
- **No commit message format**: Teams may choose conventional commits, simple messages, or PR-based tracking
- **No branch strategy**: Teams may use feature branches, trunk-based development, or other strategies

**Only constraint**: Comply with technical gates and resolve issues identified in Phase 9 QA checklist.

---

## Ratification

This constitution was ratified on **February 21, 2026** to clarify project decision authority and technical constraints prior to Phase 0 (Foundation Cleanup) implementation.

**Signed Off By**: Specification Analysis Report (Analysis Run Feb 21, 2026)

---
