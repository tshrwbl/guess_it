# Feature Specification: Guess-Pong - Physics-Based Ball Prediction Game

**Feature Branch**: `001-guess-pong`  
**Created**: February 21, 2026  
**Status**: Draft  
**Input**: User description: "A ping pong game where you have to guess the position of the ball by looking at its tail. Light weight fun game based on physics. Where you have to move board on touch based where ball could go"

## User Scenarios & Testing _(mandatory)_

### User Story 1 - Player Strikes Ball (Priority: P1)

A player receives the ball at their paddle location and taps/swipes to strike it with a chosen angle and force. The ball launches toward the opponent with a trajectory determined by the strike angle, creating a visible path that the opponent must read.

**Why this priority**: This is the core player action. Without a working strike mechanic and trajectory system, the game cannot function. Essential for MVP.

**Independent Test**: Can be fully tested by striking the ball from a known position, verifying trajectory follows the strike angle, and confirming the ball has a visible trail showing its path.

**Acceptance Scenarios**:

1. **Given** the ball is in play at the player's paddle, **When** the player taps the board to strike, **Then** the ball launches toward the opponent paddle
2. **Given** the player strikes at different angles, **When** the strike is delivered, **Then** the ball follows the corresponding trajectory path
3. **Given** the ball is in motion, **When** observing the ball trajectory, **Then** a visible trail clearly indicates where the ball will travel
4. **Given** the ball was struck, **When** it propels toward the opponent, **Then** a visual trail provides enough information for the next player to predict interception point

---

### User Story 2 - Slow-Motion Decision Window (Priority: P1)

When the opponent's paddle is ~300ms away from the ball's arrival, the game enters slow-motion. The ball visibly decelerates (ease-in), giving the opponent a clear window (500ms) to observe the trajectory and position their paddle. After the window closes, the ball accelerates back to normal speed (ease-out).

**Why this priority**: This decision window is the core prediction mechanic that defines the game. Without it, players have no meaningful decision-making time. Essential for MVP.

**Independent Test**: Can be tested by triggering the slow-motion window and verifying the ball decelerates with ease-in, the window lasts exactly 500ms, and the ball accelerates out with ease-out as it nears the paddle.

**Acceptance Scenarios**:

1. **Given** the ball is traveling toward the opponent paddle, **When** it reaches 300ms away, **Then** the game enters slow-motion with visible ease-in deceleration
2. **Given** slow-motion is active, **When** the opponent observes the trajectory, **Then** they can clearly see where the ball will arrive (visible trail shows path)
3. **Given** the slow-motion window is active, **When** 500ms have elapsed, **Then** the ball accelerates back to normal speed with visible ease-out acceleration
4. **Given** the slow-motion phase ends, **When** normal speed is reached, **Then** the opponent cannot move their paddle (movement locked until strike or miss)

---

### User Story 3 - Ball Impact and Turn Alternation (Priority: P1)

When the player's paddle hits the ball during normal speed (not slow-motion), the ball bounces off, reverses direction, and travels toward the opponent. The turn alternates, and the opponent now prepares to strike. If the ball misses the paddle, the striking player scores 1 point.

**Why this priority**: Win/lose conditions and score tracking are essential for core gameplay loop. This completes the turn-based mechanic. Essential for MVP.

**Independent Test**: Can be tested by striking the ball, verifying it bounces and turns toward the opponent, and confirming the turn switches. Also test missing the ball and verifying score increments.

**Acceptance Scenarios**:

1. **Given** the ball is approaching at normal speed, **When** the player's paddle makes contact, **Then** the ball bounces and reverses direction toward the opponent
2. **Given** a successful strike, **When** the ball reverses, **Then** it travels toward the opponent paddle and the turn switches
3. **Given** the ball is approaching, **When** the ball passes the paddle without contact, **Then** the opponent player scores 1 point
4. **Given** a point is scored, **When** the next round begins, **Then** the ball re-spawns at the scoring player's paddle with slightly increased speed (1% faster per bounce)

---

### User Story 4 - Opponent AI Decision Making (Priority: P1)

The AI opponent observes the ball trajectory during the slow-motion window and calculates where to position the paddle within the time constraint. The AI makes realistic decisions: occasionally missing, sometimes making perfect returns, and adjusting difficulty based on rally count.

**Why this priority**: The MVP requires single-player gameplay (player vs AI). Without functional AI decision-making, the game is not playable. Essential for MVP.

**Independent Test**: Can be tested by playing multiple rallies, verifying the AI positions its paddle based on ball trajectory, occasionally misses (not perfect), and adjusts challenge level as rallies progress.

**Acceptance Scenarios**:

1. **Given** the ball is in slow-motion approaching the AI paddle, **When** the prediction window is active, **Then** the AI calculates the ball's arrival position
2. **Given** the slow-motion window closes, **When** the ball reaches the AI paddle at normal speed, **Then** the AI has already positioned its paddle (or decided to miss based on difficulty)
3. **Given** early rounds (low rally count), **When** the AI makes decisions, **Then** it should succeed at catching approximately 75-80% of balls (representing 20-25% miss rate at Easy difficulty)
4. **Given** later rounds (high rally count with faster ball), **When** the AI makes decisions, **Then** it should gradually miss more often, simulating increasing difficulty

---

### User Story 5 - Progressive Speed and Difficulty (Priority: P2)

As the rally progresses, the ball speed increases 1% per bounce. The game remains playable and challenging without becoming impossible. Physics constants are configurable to tune the difficulty curve.

**Why this priority**: Progressive difficulty extends engagement and prevents the gameplay from becoming stale. Important for replayability but doesn't block MVP launch.

**Independent Test**: Can be tested by playing multiple rallies and measuring ball speed increase with each bounce, verifying the 1% increase is applied consistently.

**Acceptance Scenarios**:

1. **Given** a ball completes a bounce (strike), **When** the next ball is spawned, **Then** its velocity is 1% faster than the previous bounce
2. **Given** the rally continues, **When** many bounces have occurred, **Then** the cumulative speed increase remains playable (game doesn't become impossible)
3. **Given** development/testing phase, **When** adjusting physics constants, **Then** difficulty progression can be tuned without code changes

---

### User Story 6 - Sound and Visual Feedback (Priority: P3)

The game provides satisfying audio-visual feedback for strikes, bounces, catches, and misses. This enhances the fun, competitive feel of the game without being overwhelming.

**Why this priority**: Sensory feedback significantly improves the "fun" competitive factor. However, it's not required for core gameplay - the game is playable without it.

**Independent Test**: Can be tested independently by triggering strike/bounce/catch/miss events and verifying feedback is provided appropriately.

**Acceptance Scenarios**:

1. **Given** the player strikes the ball, **When** contact is made, **Then** a strike sound plays and a visual effect displays
2. **Given** the ball bounces off a paddle, **When** impact occurs, **Then** a bounce sound and visual effect occur
3. **Given** a player misses, **When** the ball passes the paddle, **Then** a miss sound and opponent score animation displays

### Edge Cases

- What happens when the ball spawns exactly on a paddle's position? (Immediate strike opportunity should occur at next game tick)
- How does the game handle drag input if player starts drag outside the paddle area? (Drag should still calculate angle/force if it originates from or overlaps paddle horizontally, or be rejected if completely outside)
- What happens if a player releases drag without sufficient movement distance? (Should register as minimum force strike at the minimal angle moved, or require minimum threshold before registering as valid strike)
- What happens if the ball's trajectory would cause it to exit the screen sideways? (Ball bounces off left/right boundaries, reversing horizontal velocity, maintaining vertical trajectory)
- How does the game handle tie situations where both players should score simultaneously? (Strike player's score increments first, then game resumes with the opponent receiving the serve)
- What is the win condition? (No set win condition in MVP; game continues indefinitely until player quits)
- What happens if drag input is performed immediately after opponent strikes? (Input should be queued/ignored if not in the "waiting for strike" phase; only accept input during designated strike window)

## Requirements _(mandatory)_

### Functional Requirements

- **FR-001**: Game MUST initialize in landscape orientation with two paddles (one at top, one at bottom) and a ball starting at one player's position
- **FR-002**: Game MUST accept drag input starting from paddle area to determine strike angle and force
- **FR-003**: During drag input, strike angle MUST be calculated from drag direction: vertical drag = 0° (straight up), left-diagonal = -45°, right-diagonal = +45° (angle range: -90° to +90° from vertical)
- **FR-004**: During drag input, strike force MUST be calculated from drag distance: minimum pixel distance (~15px) registers as valid drag, minimum force trigger (~20px) = 10% max force, maximum drag distance (~150px or more) = maximum force (100%)
- **FR-005**: During drag input, game MUST provide visual feedback showing drag trajectory (line or arrow from paddle indicating intended angle and force magnitude)
- **FR-006**: When drag input is released, game MUST calculate final angle and force from drag motion and immediately strike the ball
- **FR-007**: Strike MUST apply calculated angle and force to ball velocity vector: new_velocity = base_velocity \* force_multiplier, directed at calculated angle
- **FR-008**: Ball MUST move continuously with the applied velocity vector (vx, vy) after being struck
- **FR-005**: Ball MUST bounce off top/bottom screen edges with elasticity that reverses vertical velocity appropriately
- **FR-006**: Ball MUST bounce off left/right screen edges with elasticity that reverses horizontal velocity appropriately
- **FR-007**: Ball MUST have a visible trail effect (particle trail, line, or glow) showing at least 0.5-1 second of movement history for prediction
- **FR-008**: When ball reaches opponent paddle position (~300ms away), game MUST enter slow-motion with ease-in deceleration
- **FR-009**: Slow-motion MUST last exactly 500ms, during which the ball visibly decelerates (ease-in curve)
- **FR-010**: During slow-motion, the opponent MUST be able to move their paddle to predict interception point
- **FR-011**: After slow-motion window closes, ball MUST accelerate back to normal speed with ease-out acceleration curve
- **FR-012**: After slow-motion ends, opponent MUST NOT be able to move their paddle (movement locked until strike or miss)
- **FR-013**: Game MUST detect collision between ball and paddle during normal (non-slow-motion) speed
- **FR-014**: When ball contacts paddle at normal speed, ball MUST bounce realistically (reverse vertical velocity, continue horizontal trajectory)
- **FR-015**: When ball contacts paddle, game MUST increment ball speed by 1% (speed \*= 1.01) for next rally
- **FR-016**: When ball passes a paddle without contact (misses), the opponent player MUST receive 1 point
- **FR-017**: Game MUST display current scores for both players (top/bottom paddles)
- **FR-018**: Game MUST control AI opponent to make strike decisions during slow-motion window based on ball trajectory prediction
- **FR-019**: AI opponent MUST position paddle during slow-motion window to intercept the ball OR intentionally miss (based on dynamic difficulty level)
- **FR-020**: Game MUST track consecutive player wins and losses to adjust AI difficulty dynamically
- **FR-021**: AI difficulty MUST have three levels: Easy, Medium, Hard, starting at Easy mode
- **FR-022**: When player wins 3 consecutive rallies, AI MUST advance to next difficulty level (Easy→Medium, Medium→Hard)
- **FR-023**: When player loses 3 consecutive rallies, AI MUST downgrade to previous difficulty level (Hard→Medium, Medium→Easy, stay at Easy if already easiest)
- **FR-024**: Each AI difficulty level MUST have defined miss rate: Easy (20-30%), Medium (45-55%), Hard (65-75%)
- **FR-025**: Easy AI MUST miss more frequently and make erratic decisions; Hard AI MUST make near-perfect decisions with rare mistakes
- **FR-026**: Ball speed increases 1% per bounce globally (independent of AI difficulty; difficulty only affects miss rate, not speed progression)
- **FR-027**: Game MUST display current AI difficulty level on screen (text label: Easy/Medium/Hard)
- **FR-028**: Game MUST maintain physics constants (ball speed offsets, bounce elasticity, slow-mo timing, consecutive win thresholds, paddle speed) as configurable values (not hardcoded). Note: gravity is NOT used (arcade physics; ball motion is purely velocity-based)
- **FR-029**: Game UI MUST use clean, minimalist geometric design with simple shapes: circles for ball, rectangles for paddles, lines for boundaries and UI elements
- **FR-030**: Game visual design MUST use flat colors (no textures or 3D rendering). Color scheme must be simple and high-contrast for readability
- **FR-031**: Game MUST display ball trajectory trail using motion lines or fading particle path (procedurally generated, not sprite-based) showing 0.5-1 second of movement history
- **FR-032**: Game MUST show visual drag input feedback during strike preparation: arrow/line from paddle showing angle direction and force magnitude during drag
- **FR-033**: Game MUST provide visual feedback for slow-motion state: visually distinct ball rendering (glow, color shift, or transparency change) when slow-motion is active
- **FR-034**: Game MUST display impact visual effects (circles radiating from contact point, brief flash, or particle burst) on ball-paddle collision
- **FR-035**: Game MUST display difficulty level indicator (text label: Easy/Medium/Hard) on screen at all times
- **FR-036**: Game MUST display current scores for both players (top/bottom) prominently on screen
- **FR-037**: Game MUST scale UI elements (text, buttons, paddles, ball) proportionally to screen size and aspect ratio (responsive design)
- **FR-038**: Game visual performance MUST target 60 FPS on web browsers and native device max FPS on mobile platforms
- **FR-039**: Game MUST use only procedurally generated visuals (no pre-rendered sprite sheets) to minimize file size and maximize scalability
- **FR-041**: Game MUST provide optional audio with independent music and SFX toggle controls accessible from pause/menu screen
- **FR-042**: Game MUST include upbeat, lightweight background music loop that plays during active gameplay (repeats seamlessly)
- **FR-043**: Background music MUST be royalty-free or licensed for game use, optimized for small file size (<2MB for web)
- **FR-044**: Game MUST play brief strike sound effect (~50-100ms) when player successfully strikes ball
- **FR-045**: Game MUST play brief bounce sound effect (~50-100ms) when ball contacts paddle during normal speed
- **FR-046**: Game MUST play score notification sound effect (~100-200ms) when a point is scored
- **FR-047**: Game MUST play miss sound effect (~100-200ms) when ball fails to contact paddle and misses
- **FR-048**: Sound effects MUST be optimized for small file size (compressed audio formats, minimal duration)
- **FR-049**: Game MUST remember audio preferences (music on/off, SFX on/off) in browser local storage and restore on next session
- **FR-050**: Audio toggle controls MUST be clearly labeled and accessible at any time during gameplay (pause menu)
- **FR-051**: Game MUST support touch input on mobile and click/drag input on web/desktop
- **FR-052**: Game MUST maintain smooth performance at target device's maximum FPS (60 FPS target for web, native max for mobile)
- **FR-053**: Game MUST run continuously without defined end state (indefinite rally until player quits)
- **FR-054**: Game MUST provide pause/menu functionality to quit session at any time

### Slow-Motion Timing Details

- **Trigger**: When ball distance to opponent paddle ≤ 300ms of travel time at current speed
- **Duration**: 500ms window during which ball visibly decelerates
- **Deceleration Curve**: Ease-in (smooth deceleration, mathematically: ease-in function over 500ms brings ball velocity from V to near-stop)
- **Acceleration Out**: When 500ms expires, ball velocity increases back to normal speed with ease-out (smooth acceleration, mathematically: ease-out function over ~200ms)
- **Movement Lock**: After slow-motion ends, receiving paddle is locked in position until ball reaches it or misses

### Strike Mechanics Details (Drag-Angle Input)

- **Drag Origin**: Player initiates drag from paddle area (within ~50px of paddle horizontal position is acceptable)
- **Angle Calculation**: Drag direction in 2D space maps to strike angle. Vertical upward drag = 0° (straight up). Left diagonal drag = -45° (left-up), right diagonal = +45° (right-up). Angle range constrained to ±90° from vertical.
- **Force Calculation**: Drag distance (pixel length) maps to force multiplier (0.0 to 1.0). Minimum distance ~20px = 0.1 force multiplier (10% force), maximum distance ~150px or greater = 1.0 force multiplier (100% force). Linear interpolation between min/max.
- **Visual Feedback During Drag**: Display arrow or line from paddle center during drag showing: angle direction (end point direction) and force magnitude (line thickness or length scaling with drag distance).
- **Strike Execution**: On drag release, apply calculated angle and force to ball: velocity = base_speed \* force_multiplier, directed at calculated angle. Ball immediately begins moving in new direction.
- **Input Validation**: If drag distance is less than minimum threshold (~15px), treat as invalid and do not strike. Require player to drag again. Drags between 15-20px are valid with proportional force (minimum 0.05 = 5% force at 15px).

### Paddle Movement During Slow-Motion

- **Paddle Movement Input**: During slow-motion window, player can tap/drag paddle area to reposition paddle left-right (continuous movement)
- **Movement Range**: Paddle moves horizontally within screen boundaries, same as during normal strike prep
- **Movement Responsiveness**: Paddle responds immediately to touch input without delay
- **Strike Lock**: Once slow-motion ends (ball returns to normal speed), paddle is locked in position and cannot move until next ball strike opportunity

### Key Entities

- **Ball**: Circle primitive (rendered as a circle), position (x, y), velocity (vx, vy), radius (scaled to screen size). Flat color (e.g., white). Renders with motion trail showing historical positions. During slow-motion, ball renders with visual distinction (glow, color shift). Speed increases 1% per rally.
- **Paddle**: Rectangle primitive (rendered as rectangle), position (x for left/right movement), width, height (fixed aspect ratio relative to screen). Flat color (e.g., primary/secondary color per player). Top paddle: player-controlled or AI-controlled. Bottom paddle: always player or always AI depending on starting position.
- **Score**: Two numeric counters (player score, AI score) displayed as large text at top/bottom of screen. Updated in real-time after each point scored.
- **Game State**: Current game phase (Initializing, Waiting for Strike, Ball in Flight, Slow-Motion, Normal Speed Approaching, Strike/Miss, Updating Score, Menu/Paused). Controls active systems and input handling.
- **AI Controller**: Decision-making system with dynamic difficulty levels (Easy, Medium, Hard). Tracks consecutive wins/losses to adjust difficulty. Predicts ball trajectory during slow-motion. Miss rates: Easy 25%, Medium 50%, Hard 70%.
- **Visual Elements**: Motion trail (procedurally generated line/particles), drag input feedback (arrow/line), impact effects (radiating circles, flash), difficulty label, score display. All use flat colors and geometric shapes.
- **Audio System**: Background music loop (upbeat, lightweight, looped seamlessly), sound effects (strike, bounce, score, miss). Toggle-able independent controls for music and SFX. Preferences persisted in browser storage.

### Platform & Display

- **Orientation**: Landscape only (width > height)
- **Resolution**: Scales to device resolution with responsive scaling (game board spans full screen)
- **Aspect Ratio**: Adapts to any device aspect ratio (scales UI and play area proportionally)
- **Platforms**: Web (HTML5/Canvas), iOS (native or web-based), Android (native or web-based)
- **Input**: Touch (mobile), click/drag (web/desktop)

## Success Criteria _(mandatory)_

### Measurable Outcomes

- **SC-001**: Game runs smoothly at 60 FPS (web) or maximum device FPS with no lag during ball movement, slow-motion transitions, or paddle strikes
- **SC-002**: Ball trajectory trail is visible and accurately represents the ball's movement path, allowing players to predict interception point with 80% accuracy during slow-motion window
- **SC-003**: Touch/drag input controls respond within 50ms of player input when performing drag-angle strike or paddle repositioning
- **SC-004**: Drag-angle input provides intuitive feedback: drag direction clearly maps to strike angle (±90° from vertical), drag distance clearly indicates force magnitude
- **SC-005**: Slow-motion window timing is precise: triggers at ~300ms before ball reaches paddle, lasts exactly 500ms, with smooth ease-in/ease-out curves
- **SC-005**: Ball trajectory prediction is consistently accurate (not random): strike angle/force directly determines ball path, and bounces are predictable
- **SC-006**: Average rally length (exchanges between strikes) is at least 8-12 exchanges before AI misses, indicating balanced difficulty
- **SC-007**: Paddle movement during slow-motion is smooth and responsive (margin of error ±5% of paddle width to catch ball)
- **SC-008**: Game sessions average at least 5-10 minutes of sustained engagement, indicating quality rally dynamics
- **SC-009**: Ball speed increase (1% per bounce) is perceptibly challenging by round 15+ without becoming unplayable
- **SC-010**: Landscape orientation enforces consistently, with UI scaling to all tested device aspect ratios (4:3, 16:9, 21:9) without distortion
- **SC-011**: Game asset package remains lightweight for web delivery (<5MB for Web version including all code, styles, audio)
- **SC-012**: Visual design clearly communicates game state (slow-motion state is visually distinct, drag input feedback is intuitive, impact events are visible)
- **SC-013**: AI difficulty feels natural and progressively challenging: loses occasionally early rally, increases miss rate gradually in later rallies
- **SC-014**: Minimalist geometric rendering with no flickering, no visual glitches, and consistent frame rate across device sizes
- **SC-015**: Background music is upbeat, fits the competitive game tone, loops seamlessly without jarring transitions
- **SC-016**: Sound effects (strike, bounce, score, miss) provide clear feedback without being jarring or repetitive
- **SC-017**: Audio toggle controls are intuitive and easy to find in pause menu; audio preferences persist across sessions
- **SC-018**: Total audio package (all music + SFX combined) is under 2.5MB with web-optimized compression
- **SC-019**: Audio effects do not cause performance degradation or FPS drops during gameplay

## Clarifications

### Session 2026-02-21

- Q: What is the target platform? → A: Multi-platform (Web, Android, iOS) starting with Web-based (HTML5)
- Q: What are the user interaction mechanics? → A: Turn-based ping pong with 2 players (player vs AI for MVP). Ball trajectory determined by strike angle. Slow-motion windows (300ms before strike, 500ms after) for opponent to predict positioning. Can't move after ball speeds up. Visible trail guides prediction.
- Q: How should difficulty scale? → A: Ball speed increases 1% per bounce. Physics constants configurable for testing.
- Q: What screen orientation and resolution? → A: Landscape only, scalable to any device aspect ratio.
- Q: How should AI difficulty progress? → A: Dynamic skill levels system. Game starts at Easy. AI auto-advances to Medium/Hard when player wins consecutive rallies. AI downgrades when player loses consecutive rallies. This keeps the game competitive and engaging without being frustrating.
- Q: How should the player input the strike angle and force? → A: Drag-Angle Input. Player drags from paddle area upward to determine angle (drag direction = angle), release to strike (drag distance = force). Intuitive visual feedback and gives skilled players precise control.
- Q: What visual style should the game have? → A: Minimalist/Abstract. Simple geometric shapes (circles, rectangles), flat colors, no textures. Lightweight, modern aesthetic, high performance, scales beautifully to any screen size.
- Q: What is the audio design strategy? → A: Toggle-able Minimal Audio. Essential sound effects only (strike, bounce, score, miss) + upbeat lightweight background music loop. Players can independently mute/unmute music and SFX. Keeps file size small while delivering "fun competitive feel" through optional audio.

## Assumptions

- Game is designed for touch devices and web browsers (both mobile and desktop)
- **MVP targets single active player** (1v1 turn-based against AI; multiplayer deferred)
- Score is not persisted across sessions (no high score tracking) - it resets on game restart
- Physics simulation uses simple linear velocity and acceleration updates (not rigid body physics)
- Touch input tracks the most recent finger position on screen (single touch, not multi-touch)
- Game runs in landscape orientation exclusively
- Ball trajectory tail shows approximately 0.5-1 second of historical positions for prediction clarity
- Physics parameters (velocities, slow-mo timing, acceleration rates, bounce elasticity) are exposed as configurable constants for playtesting and iteration
- Slow-motion uses ease-in when entering (ball decelerates smoothly), ease-out when exiting (ball accelerates smoothly)
- **AI Difficulty System**: Game starts at Easy. Player wins streak of 3 consecutive rallies advances to Medium (then Hard). Player loses streak of 3 consecutive rallies downgrades difficulty. Resets counter on direction change.
- **AI Difficulty Definitions**: Easy AI has 25% miss rate (75% catch rate), Medium 50% miss rate (50% catch rate), Hard 70% miss rate (30% catch rate). Miss rate derives from probabilistic decision during strike window. Consistent across all references (US4, FR-024).
- Ball speed increases 1% per bounce independently of difficulty (global speed progression is constant regardless of AI difficulty level)
- **Visual Design**: Minimalist abstract style with geometric shapes, flat colors, no textures or sprite assets. All visuals are procedurally generated or drawn as primitives (shapes).
- **Color Palette**: Simple high-contrast colors appropriate for rapid gameplay. Typically: background (dark blue/black), paddles (accent color), ball (white or bright color), text (white or light color).
- **Motion Effects**: Ball trail uses motion lines or fading particles procedurally generated per frame. Impact effects use simple radiating circles or brief colors shifts. No sprite-based animations.
- **Asset Strategy**: Zero sprite sheets; all rendering is runtime/procedural. Minimizes package size and maximizes scalability across devices.
- **Audio Strategy**: Minimal audio footprint (essential SFX + upbeat lightweight music loop only). All audio files compressed and optimized for web. Background music is loopable without jarring transitions. Sound effects are brief and non-intrusive. Audio preferences stored in browser localStorage for persistence across sessions.
- **Audio Licensing**: Background music must be royalty-free or properly licensed. Recommend using generated/synthesized upbeat music (8-16 bar loop) or licensed royalty-free tracks under 2MB.
- **Audio Quality**: Sound effects use lossy compression (MP3/OGG) for file size. Target total audio package <2.5MB for all music + SFX combined.
