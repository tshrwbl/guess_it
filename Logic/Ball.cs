using Godot;
using System.Collections.Generic;

/// <summary>
/// Ball controller for Guess-Pong.
/// Handles ball movement using velocity (not direction + speed).
/// Maintains a trail buffer for rendering ball trajectory history.
/// </summary>
public partial class Ball : Area2D
{
    /// <summary>
    /// Ball velocity (pixels/second) - includes both direction and magnitude.
    /// </summary>
    public Vector2 Velocity { get; set; } = Vector2.Left * 300f;

    /// <summary>
    /// Speed multiplier applied after each bounce (starts at 1.0, increases 1% per bounce).
    /// </summary>
    public float SpeedMultiplier { get; set; } = 1.0f;

    /// <summary>
    /// Circular buffer of historical positions for rendering trail.
    /// Stores last 60 frames of position snapshots.
    /// </summary>
    public Queue<Vector2> TrailBuffer { get; private set; } = new Queue<Vector2>(60);

    /// <summary>
    /// Emitted when this ball contacts a paddle.
    /// </summary>
    [Signal]
    public delegate void PaddleContactEventHandler(Paddle paddle);

    // Configuration
    private PhysicsConfig _physicsConfig;
    private Sprite2D _sprite;

    // Initial state for reset
    private Vector2 _initialPos;
    private Vector2 _initialDirection = Vector2.Right;
    private bool _missSignaled;

    // Trail buffer settings
    private const int TrailBufferSize = 60;
    private const float MissMargin = 50f;

    [Signal]
    public delegate void BallMissedEventHandler(bool missedByPlayer);

    public override void _Ready()
    {
        _initialPos = Position;
        _sprite = GetNodeOrNull<Sprite2D>("Sprite2D");

        // Load physics config
        _physicsConfig = GD.Load<PhysicsConfig>("res://resources/PhysicsConfig.tres");
        if (_physicsConfig == null)
        {
            GD.PrintErr("Ball: Could not load PhysicsConfig");
            Velocity = _initialDirection * 300f;
        }
        else
        {
            Velocity = _initialDirection * _physicsConfig.BaseSpeed;
        }

        // Initialize trail buffer
        TrailBuffer.Clear();
        _missSignaled = false;
        AreaEntered += OnAreaEntered;
    }

    public override void _Process(double delta)
    {
        // Update ball position based on velocity
        Position += Velocity * (float)delta;

        // Record position in trail buffer
        AddTrailPoint(Position);

        // Check for out-of-bounds (missed by player/opponent)
        CheckMiss();
    }

    /// <summary>
    /// Add a position snapshot to the trail buffer.
    /// Maintains circular buffer of fixed size.
    /// </summary>
    private void AddTrailPoint(Vector2 position)
    {
        TrailBuffer.Enqueue(position);
        if (TrailBuffer.Count > TrailBufferSize)
        {
            TrailBuffer.Dequeue();
        }
    }

    /// <summary>
    /// Apply bounce (reverse Y velocity component for ceiling/floor).
    /// Bounce elasticity may slightly reduce or increase velocity magnitude.
    /// </summary>
    public void BounceVertical()
    {
        float elasticity = _physicsConfig?.BounceElasticity ?? 1f;
        Velocity = new Vector2(Velocity.X, -Velocity.Y * elasticity);
        ApplySpeedIncrease();
        PlayImpactFlash();
    }

    /// <summary>
    /// Apply bounce (reverse X velocity component for side walls or paddles).
    /// Bounce elasticity may slightly reduce or increase velocity magnitude.
    /// </summary>
    public void BounceHorizontal()
    {
        float elasticity = _physicsConfig?.BounceElasticity ?? 1f;
        Velocity = new Vector2(-Velocity.X * elasticity, Velocity.Y);
        ApplySpeedIncrease();
        PlayImpactFlash();
    }

    /// <summary>
    /// Apply speed multiplier increase after bounce.
    /// Multiplies velocity magnitude by speedMultiplier (1.01 per bounce).
    /// </summary>
    private void ApplySpeedIncrease()
    {
        float factor = _physicsConfig?.BallSpeedIncreasePerBounce ?? 1.01f;
        SpeedMultiplier *= factor;
        Velocity *= factor;
    }

    /// <summary>
    /// Brief scale pulse on impact to make collisions feel responsive.
    /// </summary>
    private void PlayImpactFlash()
    {
        if (_sprite == null)
        {
            return;
        }

        _sprite.Scale = Vector2.One * 1.2f;
        var tween = CreateTween();
        tween.TweenProperty(_sprite, "scale", Vector2.One, 0.08f)
            .SetEase(Tween.EaseType.Out)
            .SetTrans(Tween.TransitionType.Sine);
    }

    /// <summary>
    /// Check if ball has gone out of bounds (missed).
    /// </summary>
    private void CheckMiss()
    {
        if (_missSignaled)
        {
            return;
        }

        var viewport = GetViewportRect();

        // Check if ball left the playing field horizontally
        if (Position.X < -MissMargin || Position.X > viewport.Size.X + MissMargin)
        {
            // ball off left side means player missed; off right side means opponent missed
            bool missedByPlayer = Position.X < 0;
            _missSignaled = true;
            EmitSignal(nameof(BallMissedEventHandler), missedByPlayer);
            // do not reset here; GameManager will reposition on rally start
        }
    }

    /// <summary>
    /// Reset ball to initial state.
    /// </summary>
    public void Reset()
    {
        ServeFrom(_initialPos, _initialDirection);
    }

    /// <summary>
    /// Reset ball to a specific position and velocity (used after scoring to
    /// serve from the appropriate paddle).
    /// </summary>
    public void Reset(Vector2 position, Vector2 velocity)
    {
        Position = position;
        Velocity = velocity;
        if (Velocity.LengthSquared() <= Mathf.Epsilon)
        {
            Velocity = _initialDirection * GetLaunchSpeed();
        }
        else
        {
            Velocity = Velocity.Normalized() * GetLaunchSpeed();
            _initialDirection = Velocity.Normalized();
        }

        _missSignaled = false;
        TrailBuffer.Clear();
    }

    /// <summary>
    /// Serve ball from a specific position and direction while preserving speed progression.
    /// </summary>
    public void ServeFrom(Vector2 position, Vector2 direction)
    {
        Vector2 serveDir = direction.LengthSquared() <= Mathf.Epsilon ? Vector2.Right : direction.Normalized();
        _initialDirection = serveDir;
        Position = position;
        Velocity = serveDir * GetLaunchSpeed();
        _missSignaled = false;
        TrailBuffer.Clear();
    }

    /// <summary>
    /// Current launch speed uses base speed multiplied by cumulative speed progression.
    /// </summary>
    public float GetLaunchSpeed()
    {
        float baseSpeed = _physicsConfig?.BaseSpeed ?? 300f;
        return baseSpeed * SpeedMultiplier;
    }

    /// <summary>
    /// Clear the trail buffer (called when starting new rally).
    /// </summary>
    public void ClearTrail()
    {
        TrailBuffer.Clear();
    }

    private void OnAreaEntered(Area2D area)
    {
        if (area is Paddle paddle)
        {
            EmitSignal(nameof(PaddleContactEventHandler), paddle);
        }
    }
}
