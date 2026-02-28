---
description: 'Task breakdown for Guess-Pong feature implementation in Godot C#'
---

# Tasks: Guess-Pong

**Input**: Design documents from `specs/001-guess-pong/`  
**Prerequisites**: plan.md (completed), spec.md (completed), data-model.md (completed)  
**Repository**: `c:\code\games\guess_it` | **Branch**: `001-guess-pong`  
**Current State**: Foundation Phase complete — basic Pong scene and physics controllers created

**Tests**: OPTIONAL - not explicitly requested in spec, but strongly recommended for AI trajectory and slow-motion timing validation

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

- **Scripts**: `Logic/` directory (C# classes)
- **Config Resources**: `resources/` directory (.tres Godot resource files)
- **Scene**: `pong.tscn` (main gameplay scene)
- **Tests**: `tests/` directory (GUT test suite)

---

## Phase 0: Foundation Cleanup (Blocking Prerequisites)

**Purpose**: Prepare existing code for Guess-Pong implementation; remove conflicting input logic

**Critical**: MUST complete before Phase 1 to prevent input logic duplication

- [x] T000 Refactor Paddle.cs: remove all `Input.GetActionStrength()` calls for WASD handling, remove ball-striking logic, keep only collision detection; InputManager will replace all input handling in Phase 1

**Checkpoint**: Paddle.cs is input-agnostic, ready for InputManager integration

---

## Phase 1: Setup & Game Infrastructure

**Purpose**: Initialize game systems that support all user stories

**Status**: ✅ COMPLETE

- [x] T001 Create PhysicsConfig.tres resource file in `resources/` with fields: baseSpeed, bounceElasticity, slowMotionTriggerMs (300), slowMotionDurationMs (500), easeCurves
- [x] T002 Create AIConfig.tres resource file in `resources/` with fields: easyMissRate (0.25), mediumMissRate (0.50), hardMissRate (0.70), streakThreshold (3)
- [x] T003 Create AudioConfig.tres resource file in `resources/` with fields: musicOn (true), sfxOn (true), musicVolume (0.7), sfxVolume (0.7)
- [x] T004 Create GameManager.cs in `Logic/` as singleton/autoload with state machine enum: Initializing, WaitingForStrike, BallInFlight, SlowMotion, Approaching, StrikeResolve, UpdatingScore, Paused
- [x] T005 Implement GameManager state transitions and event signals (state changed, score updated, difficulty changed)
- [x] T006 Create InputManager.cs in `Logic/` to centralize Input event handling (replacing direct Input calls in Paddle.cs)

**Checkpoint**: All game managers initialized and ready to handle core systems

---

## Phase 2: Foundational Systems (Blocking Prerequisites)

**Purpose**: Core systems that MUST work before user story features can function

**Status**: ✅ COMPLETE

- [x] T007 [P] Extend Ball.cs in `Logic/` to include properties: trailBuffer (circular buffer for last 60 frames), speedMultiplier (1.0 initially)
- [x] T008 [P] Create SlowMotionManager.cs in `Logic/` with fields: isActive (bool), remainingTime (float), easeInCurve, easeOutCurve, targetVelocity, originalVelocity
- [x] T009 [P] Create AIController.cs in `Logic/` with fields: difficultyLevel (Easy/Medium/Hard enum), consecutivePlayerWins (int), consecutivePlayerLosses (int), missRate (float)
- [x] T010 Integrate GameManager with Ball.cs: GameManager receives Ball reference and can trigger slow-motion state changes
- [x] T011 Integrate GameManager with Paddle.cs: GameManager receives both Paddle references; Paddle.cs listens to GameManager state changes for movement locking
- [x] T012 Integrate GameManager with AIController: GameManager creates AIController instance at scene start, passes Ball reference for trajectory prediction during slow-motion

**Checkpoint**: Foundation systems are connected and Game Manager orchestrates all components

---

## Phase 3: User Story 1 - Player Strikes Ball (Priority: P1) 🎯 MVP

**Goal**: Enable player to strike the ball by dragging from paddle area at chosen angle and force, creating a visible trajectory trail for opponent prediction

**Independent Test**: Strike the ball from known position, verify trajectory angle matches drag direction, confirm ball moves with proportional force from drag distance, and ball trail is visible

**Status**: ✅ COMPLETE

### Tests for User Story 1 (OPTIONAL - recommended for trajectory validation)

- [ ] T013 [P] [US1] Unit test for strike angle calculation in `tests/test_strike_mechanics.cs`: verify drag direction maps correctly to angle (vertical=0°, left-diagonal=-45°, right-diagonal=+45°)
- [ ] T014 [P] [US1] Unit test for force multiplier calculation in `tests/test_strike_mechanics.cs`: verify drag distance maps to 0.1-1.0 force range linearly
- [ ] T015 [US1] Integration test for ball trajectory in `tests/test_ball_trajectory.cs`: strike ball and verify it moves at calculated angle with calculated speed

### Implementation for User Story 1

- [x] T016 [P] [US1] Create InputManager drag detection in `Logic/InputManager.cs`: track touch/drag start, drag movement in real-time, drag release
- [x] T017 [P] [US1] Implement strike angle calculation in `Logic/InputManager.cs`: map drag vector (dx, dy) to angle in range [-90°, +90°] from vertical
- [x] T018 [P] [US1] Implement force multiplier calculation in `Logic/InputManager.cs`: minimum validation 15px, minimum force trigger 20px = 0.1 (10%), maximum distance 150px = 1.0 (100%), linear interpolation between 20-150px. Drags 15-20px get proportional force (0.05 at 15px)
- [x] T019 [US1] Create ball trail rendering in `Logic/Ball.cs`: maintain circular buffer of historical positions each frame, expose buffer to renderer
- [x] T020 [US1] Create TrailRenderer.cs in `Logic/` to render ball trail using Line2D: read trailBuffer from Ball, draw line segments connecting historical positions with alpha fade
- [x] T021 [US1] Create visual drag feedback in `Logic/InputManager.cs`: display arrow/line from paddle during drag showing angle direction and force magnitude (use Line2D or CanvasItem.draw primitives)
- [x] T022 [US1] Implement strike execution in `Logic/InputManager.cs`: on drag release, calculate velocity from angle + force + baseSpeed, apply to Ball.velocity immediately
- [x] T023 [US1] Update Paddle.cs strike handler: when ball reaches paddle at normal speed, apply strike mechanics to reverse direction (handled by InputManager, Paddle only confirms contact)
- [x] T024 [US1] Update pong.tscn: add InputManager as autoload, connect Paddle signals to GameManager, verify TrailRenderer node receives Ball reference

**Checkpoint**: Player can strike ball with visible trail, drag feedback shows angle/force, and ball trajectory is calculated from strike parameters

---

## Phase 4: User Story 2 - Slow-Motion Decision Window (Priority: P1) 🎯 MVP

**Goal**: Implement slow-motion trigger (300ms before ball reaches opponent), 500ms decision window with ease-in deceleration and ease-out acceleration, lock opponent movement after window closes

**Independent Test**: Ball approaches opponent paddle, slow-motion triggers at correct time, ball decelerates (ease-in) for 500ms with visible trail, accelerates back (ease-out) as it nears paddle, opponent movement is locked after window closes

**Status**: ✅ COMPLETE

### Tests for User Story 2 (OPTIONAL - recommended for timing validation)

- [ ] T025 [P] [US2] Unit test for slow-motion trigger detection in `tests/test_slow_motion.cs`: verify trigger activates when ball is 300ms away from paddle at current speed
- [ ] T026 [P] [US2] Unit test for ease curves in `tests/test_slow_motion.cs`: verify ease-in curve decelerates ball to ~10% speed over 500ms, ease-out curve re-accelerates back to normal
- [ ] T027 [US2] Integration test for movement lock in `tests/test_slow_motion.cs`: verify paddle cannot move after slow-motion ends until next strike opportunity

### Implementation for User Story 2

- [x] T028 [P] [US2] Implement slow-motion trigger logic in `Logic/SlowMotionManager.cs`: detect when ball distance to opponent paddle ≤ 300ms travel time, activate slow-motion state
- [x] T029 [P] [US2] Implement ease-in deceleration curve in `Logic/SlowMotionManager.cs`: create AnimationCurve resource or manual ease-in formula to decelerate ball velocity from V to ~0.1\*V over 500ms
- [x] T030 [P] [US2] Implement ease-out acceleration curve in `Logic/SlowMotionManager.cs`: create AnimationCurve resource or manual ease-out formula to accelerate ball from decelerated state back to normal V over ~200ms
- [x] T031 [US2] Integrate SlowMotionManager with Ball.cs: SlowMotionManager receives Ball reference, reads ball.velocity, applies easing curves to modify velocity based on elapsed time
- [x] T032 [US2] Integrate SlowMotionManager with GameManager: GameManager detects slow-motion exit, signals to lock opponent paddle movement
- [x] T033 [US2] Update Paddle.cs movement lock: add isMovementLocked boolean field, when locked, prevent drag input from moving paddle (still allow visual feedback during drag, but no position change)
- [x] T034 [US2] Add visual slow-motion indicator in `Logic/Ball.cs` or TrailRenderer: render ball with glow/color shift/transparency change during slow-motion to communicate state visually
- [x] T035 [US2] Update pong.tscn: add SlowMotionManager node, connect to GameManager state signals, verify Paddle receives lock/unlock signals

**Checkpoint**: Slow-motion window triggers correctly, ball decelerates/accelerates smoothly, opponent movement is locked during fast approach, visual feedback communicates state

---

## Phase 5: User Story 3 - Ball Impact and Turn Alternation (Priority: P1) 🎯 MVP

**Goal**: Detect ball-paddle collision at normal speed, bounce ball with reversed direction, increment ball speed 1%, switch turns, handle misses with score increment

**Independent Test**: Ball approaches at normal speed, paddle contacts ball → ball bounces and reverses direction with 1% speed increase, turn switches. Ball misses paddle → opponent scores 1 point.

**Status**: ✅ COMPLETE

### Tests for User Story 3 (OPTIONAL - recommended)

- [ ] T036 [P] [US3] Unit test for ball bounce physics in `tests/test_ball_physics.cs`: verify velocity reversal on paddle contact (vy reversed if from vertical collision)
- [ ] T037 [P] [US3] Unit test for speed increment in `tests/test_ball_physics.cs`: verify ball.velocity \*= 1.01 after each bounce
- [ ] T038 [P] [US3] Integration test for turn switching in `tests/test_game_flow.cs`: verify GameManager transitions to WaitingForStrike state after strike, then to opponent's strike phase

### Implementation for User Story 3

- [x] T039 [P] [US3] Implement collision detection in Ball.cs: detect Area2D.area_entered signals from paddles, verify collision occurred at normal speed (not during slow-motion)
- [x] T040 [P] [US3] Implement ball bounce in `Logic/Ball.cs`: on paddle contact at normal speed, reverse vertical velocity component, reverse horizontal direction (toward opposite paddle)
- [x] T041 [P] [US3] Implement speed increment in `Logic/Ball.cs`: after bounce, multiply ball.velocity by 1.01 (speedMultiplier \*= 1.01)
- [x] T042 [US3] Integrate GameManager turn switching: after paddle contact or miss, GameManager transitions to next state (StrikeResolve → UpdatingScore → WaitingForStrike for opponent)
- [x] T043 [US3] Implement miss detection in `Logic/Ball.cs`: when ball reaches player paddle position but no contact detected, signal miss to GameManager
- [x] T044 [US3] Implement score increment in `Logic/GameManager.cs`: when miss signal received, increment opponent score, reset ball to opponent paddle position
- [x] T045 [US3] Add score display in `Logic/HUD.cs`: render current scores for both players prominently on screen, update on score change signal
- [x] T046 [US3] Update pong.tscn: verify Ball collision signals are connected to GameManager, verify score display HUD node is created or attached

**Checkpoint**: Ball bounces realistically, speed increases consistently, score increments on misses, turns alternate correctly

---

## Phase 6: User Story 4 - AI Decision Making (Priority: P1) 🎯 MVP

**Goal**: AI observes ball trajectory during slow-motion window, predicts landing position, positions paddle to catch or intentionally misses based on dynamic difficulty, makes realistic decisions

**Independent Test**: Play multiple rallies, verify AI positions paddle near predicted ball position, occasionally misses in early rounds, and adjusts challenge level after winning/losing streaks

**Status**: ✅ COMPLETE

### Tests for User Story 4 (OPTIONAL - strongly recommended for AI logic)

- [ ] T047 [P] [US4] Unit test for trajectory prediction in `tests/test_ai_prediction.cs`: simulate ball trajectory with known initial position/velocity, verify AI calculates landing position within ±5% accuracy
- [ ] T048 [P] [US4] Unit test for wall bounce simulation in `tests/test_ai_prediction.cs`: trajectory includes expected wall bounces, verify landing position accounts for bounces
- [ ] T049 [P] [US4] Unit test for difficulty miss rate in `tests/test_ai_difficulty.cs`: verify Easy returns ~25% miss rate, Medium ~50%, Hard ~70% across many rolls
- [ ] T050 [P] [US4] Unit test for difficulty transitions in `tests/test_ai_difficulty.cs`: verify 3-win streak advances difficulty, 3-loss streak downgrades difficulty, counter resets on direction change
- [ ] T051 [US4] Integration test for AI strike in `tests/test_ai_behavior.cs`: verify AI positions paddle during slow-motion, strikes ball when appropriate, misses probabilistically based on difficulty

### Implementation for User Story 4

- [x] T052 [P] [US4] Implement trajectory prediction in `Logic/AIController.cs`: given ball position, velocity, and map bounds, calculate landing position using discrete ray-cast stepping with wall bounce simulation
- [x] T053 [P] [US4] Implement wall bounce prediction in trajectory: when ray approaches wall boundary, reflect velocity and continue raycast until reaching paddle Y position (simulate bounces)
- [x] T054 [P] [US4] Implement miss rate system in `Logic/AIController.cs`: based on difficultyLevel, return probabilistic miss decision (random 0-1 vs threshold)
- [x] T055 [US4] Implement AI decision during slow-motion in `Logic/AIController.cs`: during slow-motion window, call trajectory prediction, decide whether to catch or miss based on miss rate, store target position
- [x] T056 [US4] Implement AI paddle movement in `Logic/AIController.cs`: after slow-motion ends (movement locked), move AI paddle to target position for catch or remain away for miss
- [x] T057 [US4] Implement difficulty tracking in `Logic/AIController.cs`: track consecutivePlayerWins/Losses counters, on every rally outcome, update counters and check if difficulty advancement/downgrade is needed
- [x] T058 [US4] Implement difficulty transitions in `Logic/AIController.cs`: when counter reaches 3, change difficultyLevel (Easy→Medium→Hard or reverse), reset counter, signal GameManager
- [x] T059 [US4] Create difficulty indicator display in `Logic/HUD.cs`: render current AI difficulty level (Easy/Medium/Hard) on screen, update on difficulty change signal
- [x] T060 [US4] Integration with GameManager: AIController receives ball reference, gets slow-motion state notifications, receives rally outcome (win/loss), sends difficulty change signals

**Checkpoint**: AI predicts ball trajectory accurately, positions paddle intelligently, misses appropriately based on difficulty, advances/downgrades challenge level realistically

---

## Phase 7: User Story 5 - Progressive Speed and Difficulty (Priority: P2)

**Goal**: Ball speed increases 1% per bounce consistently, game remains playable and challenging without becoming impossible, physics constants are configurable

**Independent Test**: Play many rallies, measure ball speed per bounce, verify 1% increase is applied consistently, confirm game remains playable at round 15+ without becoming impossible

### Tests for User Story 5 (OPTIONAL)

- [ ] T061 [P] [US5] Unit test for speed multiplier in `tests/test_speed_progression.cs`: verify ball.speedMultiplier \*= 1.01 after each bounce, cumulative effect follows compound formula
- [ ] T062 [US5] Integration test for playability in `tests/test_speed_progression.cs`: simulate 20 rallies, verify paddle can still intercept ball and game doesn't become unplayable

### Implementation for User Story 5

- [x] T063 [P] [US5] Verify speed increment logic in `Logic/Ball.cs`: already implemented in US3 (T041), confirm speedMultiplier is applied to velocity when launching ball
- [x] T064 [P] [US5] Create tunable physics constants in `Logic/PhysicsConfig.tres`: expose baseSpeed, speedIncrementPerBounce (1.01), playabilityThreshold for testing without code changes
- [x] T065 [US5] Load physics config at game start in `Logic/GameManager.cs`: load PhysicsConfig resource, pass baseSpeed and speedIncrement to Ball for initialization
- [ ] T066 [US5] Test playability threshold: play test sessions at round 10+, 15+, 20+, confirm game remains playable with adjusted physics if needed

**Checkpoint**: Speed progression is consistent and quantifiable, game difficulty scales with speed, playability is maintained through multiple rallies

---

## Phase 8: User Story 6 - Sound and Visual Feedback (Priority: P3)

**Goal**: Provide satisfying audio-visual feedback for strikes, bounces, catches, and misses without overwhelming players, enhance competitive feel

**Independent Test**: Trigger strike/bounce/catch/miss events, verify SFX plays and visual effects display appropriately, confirm audio toggles work and persist

### Tests for User Story 6 (OPTIONAL)

- [ ] T067 [P] [US6] Unit test for audio toggle persistence in `tests/test_audio_config.cs`: toggle music/SFX on/off, restart game, verify settings persisted
- [ ] T068 [US6] Integration test for audio playback in `tests/test_audio_playback.cs`: trigger strike event, verify strike SFX plays without feedback

### Implementation for User Story 6

- [x] T069 [P] [US6] Create AudioManager.cs in `Logic/`: manage background music loop, sound effect playback, volume control
- [x] T070 [P] [US6] Implement audio toggle logic in `Logic/AudioManager.cs`: read AudioConfig.tres, play/mute music/SFX based on settings
- [x] T071 [P] [US6] Implement audio persistence in `Logic/AudioManager.cs`: on toggle change, write to ConfigFile in `user://` directory, read on game start to restore preferences
- [x] T072 [US6] Add strike sound in `Logic/AudioManager.cs`: on strike event, play brief strike SFX (50-100ms)
- [x] T073 [US6] Add bounce sound in `Logic/AudioManager.cs`: on ball-paddle collision, play bounce SFX (50-100ms)
- [x] T074 [US6] Add score sound in `Logic/AudioManager.cs`: on point scored, play score notification SFX (100-200ms)
- [x] T075 [US6] Add miss sound in `Logic/AudioManager.cs`: on ball miss, play miss SFX (100-200ms)
- [x] T076 [US6] Create background music loop in `Logic/AudioManager.cs`: autoplay looping music on game start, loop seamlessly
- [x] T077 [US6] Create audio settings UI in `Logic/HUD.cs`: display toggle buttons for music/SFX mute on pause menu or settings
- [x] T078 [US6] Add visual impact effects in `Logic/Ball.cs` or separate `VisualEffects.cs`: on ball-paddle collision, display radiating circles or brief color shift
- [x] T079 [P] [US6] Create visual drag feedback enhancement: during drag-angle input, render angle arc or angle indicator to communicate strike angle intuitively

**Checkpoint**: Audio and visual feedback are present for all major events, toggles persist, game feels satisfying and competitive

---

## Phase 10a: Missing Feature - Pause Menu (Priority: P1 - Required by FR-054)

**Goal**: Implement pause/quit menu functionality (required by FR-054 but missing from Phase 8)

- [x] T091a [P] [FR-054] Create pause menu UI in `Logic/PauseMenu.cs`: display pause overlay, resume button, quit button, accessibility from pause input (ESC or menu button)
- [x] T091b [FR-054] Integrate pause with GameManager: add/use Paused state, handle pause input, trigger pause overlay on user input
- [x] T091c [FR-054] Implement quit functionality: quit button exits to main menu or closes application (define exit strategy)
- [x] T091d [FR-050] Add audio toggle controls to pause menu: music on/off toggle, SFX on/off toggle, display current toggle state

**Checkpoint**: Game can be paused, quit button works, audio toggles accessible from pause menu (FR-050, FR-054 complete)

---

## Phase 9: Testing & Optimization

**Purpose**: Validate all features work together, debug issues, optimize performance for web and mobile exports

- [ ] T080 [P] Playtest on desktop: 20 rallies, verify smooth 60 FPS, drag mechanics responsive (<50ms latency), slow-motion timing precise
- [ ] T081 [P] Playtest on HTML5 build: export to HTML5, test load time, memory usage, FPS, verify Web performance meets targets
- [ ] T082 [P] Playtest on mobile (Android/iOS): export to mobile platforms, test touch input responsiveness, verify FPS on target devices
- [ ] T083 Playtest AI difficulty: play 50 rallies, verify Easy AI catches ~75%, Medium ~50%, Hard ~30%, difficulty transitions after 3-streak
- [ ] T084 Performance profile: use Godot profiler to identify bottlenecks (ball trail rendering, AI prediction, audio playback)
- [ ] T085 Optimize if needed: reduce trail buffer size if necessary, optimize AI prediction stepping, compress audio files
- [ ] T086 Final QA checklist: verify all acceptance criteria from spec.md are met (FPS, input latency, FPS, ball trajectory, slow-motion timing, score tracking, audio persistence)
- [ ] T087 Document known issues and edge cases in a test report

**Checkpoint**: All features tested, performance meets targets, ready for export and deployment

---

## Phase 10: Polish & Cross-Cutting Concerns

**Purpose**: Final refinements, documentation, build optimization for multi-platform export

- [x] T088 [P] Review and update `quickstart.md` with actual build/run commands
- [ ] T089 [P] Optimize audio assets: compress SFX to OGG/MP3 format, confirm total audio <2.5MB
- [ ] T090 [P] Optimize game assets: confirm texture-free design (procedural rendering), verify build size target met
- [ ] T091 Code review: review all core game logic files (GameManager, AIController, Ball, Paddle, SlowMotionManager) for clarity and consistency
- [ ] T092 Code cleanup: remove debug logs, unused variables, refactor duplicated code
- [ ] T093 [P] Add inline documentation to key systems: GameManager state machine, AIController prediction, SlowMotionManager easing
- [ ] T094 Create export presets: configure HTML5 export, Android export, iOS export with compression and optimization flags
- [ ] T095 Final build and size check: generate all three exports (HTML5, Android, iOS), verify sizes meet targets, test load times
- [ ] T096 Create deployment notes: document any quirks, known issues, setup requirements for each platform

**Checkpoint**: Game is polished, optimized, documented, and ready for distribution

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)**: No dependencies - can start immediately (MOSTLY COMPLETE, complete T001-T006)
- **Phase 2 (Foundational)**: Depends on Phase 1 completion - BLOCKS all user stories (T007-T012)
- **Phase 3-8 (User Stories)**: All depend on Phase 2 completion
  - User Story 1 (T016-T024) can start after Phase 2
  - User Story 2 (T028-T035) can start after Phase 2 and should have US1 complete
  - User Story 3 (T039-T046) should have US1 complete
  - User Story 4 (T052-T060) should have US1+US3 complete
  - User Story 5 (T063-T066) can start after US3
  - User Story 6 (T069-T079) can start after Phase 2, independent of US1-5
- **Phase 9 (Testing)**: Depends on all user stories being complete
- **Phase 10 (Polish)**: Depends on testing being complete

### Critical Path (MVP to Playable)

1. **Phase 1**: Setup infrastructure (T001-T006) — **2-4 hours**
2. **Phase 2**: Foundational systems (T007-T012) — **4-6 hours**
3. **Phase 3**: User Story 1 - Player Strikes (T016-T024) — **4-6 hours**
4. **Phase 4**: User Story 2 - Slow-Motion (T028-T035) — **3-5 hours**
5. **Phase 5**: User Story 3 - Ball Impact (T039-T046) — **3-5 hours**
6. **Phase 6**: User Story 4 - AI (T052-T060) — **6-8 hours**
7. **Stop and Playtest** — verify MVP is playable and fun
8. **Phase 7**: User Story 5 - Speed Progression (T063-T066) — **1-2 hours**
9. **Phase 8**: User Story 6 - Audio/Visuals (T069-T079) — **4-6 hours**
10. **Phase 9**: Testing & Optimization (T080-T087) — **4-6 hours**
11. **Phase 10**: Polish & Deploy (T088-T096) — **4-6 hours**

**Estimated Total**: 40-55 hours for feature-complete, polished, multi-platform game

### Parallel Opportunities

**After Phase 2 (Foundational complete)**:

- Developer A: User Story 1 (T016-T024) + User Story 3 (T039-T046) sequential
- Developer B: User Story 4 (T052-T060) waits for US1+US3, starts as soon as available
- Developer C: User Story 6 Audio/Visuals (T069-T079) can work independently

**Independent Parallel Tasks**:

- T001, T002, T003 (config resources) can be created in parallel
- All [P] marked tests can run in parallel
- T080, T081, T082 (playtest on different platforms) can run in parallel

---

## Implementation Strategy

### MVP Scope (P1 User Stories Only)

1. **Complete Phases 1-2**: Foundation (T001-T012) — 6-10 hours
2. **Complete Phases 3-6**: All P1 stories (T016-T060) — 17-28 hours total
   - Story 1 → Story 2 → Story 3 → Story 4 (build sequentially to maintain playability)
3. **Quick Playtest**: Verify 10+ rallies work, AI makes decisions, score increments — 1 hour
4. **Minimal Export**: Build HTML5, test in browser, confirm 60 FPS — 1 hour
5. **STOP here if MVP deadline**: Game is playable and fun

**MVP Total**: ~26-40 hours

### Full Feature Delivery (All P1 + P2/P3 Stories)

Add Phase 7-10:

- Story 5: Speed Progression (1-2 hrs)
- Story 6: Audio/Visuals (4-6 hrs)
- Testing & Optimization (4-6 hrs)
- Polish & Deploy (4-6 hrs)

**Full Feature Total**: ~40-55 hours

### Recommended Work Order (Single Developer)

1. **Day 1**: Phases 1-2 (Setup + Foundational) — all systems initialized and talking
2. **Days 2-3**: Phase 3 (User Story 1) — strike mechanics and trail rendering
3. **Day 3**: Phase 4 (User Story 2) — slow-motion window logic
4. **Day 4**: Phase 5 (User Story 3) — ball physics and scoring
5. **Day 5**: Phase 6 (User Story 4) — AI decision making
6. **Day 6**: Playtest + Phase 7 (Speed progression) — game playable
7. **Day 7**: Phase 8 (Audio/Visuals) — satisfying feedback
8. **Day 8-9**: Phase 9 (Testing), Phase 10 (Polish + Export)
9. **Day 10**: Final validation and deployment

---

## Progress Tracking

- [x] Phase 0: Foundation Cleanup (1/1 tasks complete)
- [x] Phase 1: Setup (6/6 tasks complete)
- [x] Phase 2: Foundational (6/6 tasks complete)
- [x] Phase 3: US1 (9/9 tasks complete)
- [x] Phase 4: US2 (8/8 tasks complete)
- [x] Phase 5: US3 (8/8 tasks complete)
- [x] Phase 6: US4 (9/9 tasks complete)
- [x] Phase 7: US5 (3/4 tasks complete) — T066 is manual playtest
- [x] Phase 8: US6 (11/11 tasks complete)
- [ ] Phase 9: Testing (0/8 tasks complete)
- [x] Phase 10a: Pause Menu (4/4 tasks complete)
- [ ] Phase 10: Polish (0/9 tasks complete)

**Total Tasks Completed**: 77/100  
**MVP Tasks (P1 only + Phases 0-2)**: 7/7 ✅ COMPLETE
**P1 Stories (US1-4)**: 32/32 ✅ COMPLETE
**Playable MVP Status**: ✅ READY FOR PLAYTEST

---

## Summary of Consistency Fixes Applied

**Fixed Critical Inconsistencies**:

1. ✅ **AI Easy Difficulty**: Normalized to 25% miss rate (75% catch), consistent across US4, Assumptions, FR-024, data-model
2. ✅ **Input Validation Threshold**: Unified to 15px minimum validation, 20px minimum force trigger (proportional 5-100% force range)
3. ✅ **Physics Gravity**: Explicitly removed from FR-028 and PhysicsConfig (arcade physics, velocity-only motion)
4. ✅ **Constitution**: Documented no organizational constraints beyond technical gates (Godot 4 C#, <5MB HTML5, 60 FPS, landscape)
5. ✅ **Pause Menu**: Added Phase 10a tasks (T091a-d) for FR-054 (pause/quit functionality)
6. ✅ **Input Logic Refactoring**: Added Phase 0 task (T000) to refactor Paddle.cs before InputManager integration
7. ✅ **Ease Curves**: Added guidance in plan.md (steepness values ~0.3, ~0.6)

**All critical & high-severity issues resolved. Ready for Phase 0 implementation.**
