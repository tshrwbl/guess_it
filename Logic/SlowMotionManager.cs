using Godot;

/// <summary>
/// SlowMotionManager: Handles slow-motion window activation, timing, and easing.
/// Triggered when ball is ~300ms away from opponent paddle.
/// Provides 500ms decision window with ease-in deceleration and ease-out acceleration.
/// </summary>
public partial class SlowMotionManager : Node
{
    private Ball _ball;
    private Paddle _targetPaddle; // The paddle the ball is approaching
    private PhysicsConfig _physicsConfig;

    private bool _isActive = false;
    private bool _hasNotifiedEnd = false; // whether we've told GameManager that slow-mo window closed
    private float _elapsedTime = 0f;
    private Vector2 _originalVelocity = Vector2.Zero;
    private Vector2 _targetVelocity = Vector2.Zero;

    // Ease curves (created at runtime if not provided in config)
    private Curve _easeInCurve;
    private Curve _easeOutCurve;

    // Constants to avoid magic numbers when config is missing
    private const float DefaultSlowMotionMultiplier = 0.1f; // Decelerate to ~10% of normal speed
    private const int DefaultEaseOutDurationMs = 200;

    public override void _Ready()
    {
        _physicsConfig = GameManager.Instance?.PhysicsConfig;
        if (_physicsConfig == null)
        {
            GD.PrintErr("SlowMotionManager: Could not get PhysicsConfig from GameManager");
        }

        // Use provided easing curves or create defaults
        _easeInCurve = _physicsConfig?.SlowMotionEaseInCurve ?? CreateDefaultEaseInCurve();
        _easeOutCurve = _physicsConfig?.SlowMotionEaseOutCurve ?? CreateDefaultEaseOutCurve();
    }

    public override void _Process(double delta)
    {
        if (!_isActive || _ball == null)
            return;

        _elapsedTime += (float)delta;
        float durationMs = _physicsConfig?.SlowMotionDurationMs ?? 500f;
        int easeOutMs = _physicsConfig != null && _physicsConfig.SlowMotionEaseOutDurationMs > 0 ?
            _physicsConfig.SlowMotionEaseOutDurationMs : DefaultEaseOutDurationMs;

        float elapsedMs = _elapsedTime * 1000f;

        if (!_hasNotifiedEnd && elapsedMs >= durationMs)
        {
            GameManager.Instance?.EndSlowMotion();
            _hasNotifiedEnd = true;
        }

        if (elapsedMs <= durationMs)
        {
            // still in slow-motion decision window (decelerating)
            float progressNormalized = Mathf.Clamp(elapsedMs / durationMs, 0f, 1f);
            float easeProgress = _easeInCurve.Sample(progressNormalized);
            _ball.Velocity = _originalVelocity.Lerp(_targetVelocity, easeProgress);
        }
        else
        {
            // acceleration phase (ease-out back to original speed)
            float accelElapsed = elapsedMs - durationMs;
            float accelNorm = Mathf.Clamp(accelElapsed / easeOutMs, 0f, 1f);
            float easeProg = _easeOutCurve.Sample(accelNorm);
            _ball.Velocity = _targetVelocity.Lerp(_originalVelocity, easeProg);

            if (accelNorm >= 1f)
            {
                // acceleration finished, turn off slow-motion manager
                FinishSlowMotion();
            }
        }
    }

    /// <summary>
    /// Start slow-motion window.
    /// </summary>
    public void StartSlowMotion(Ball ball, Paddle targetPaddle)
    {
        if (_isActive)
            return;

        _ball = ball;
        _targetPaddle = targetPaddle;
        _isActive = true;
        _elapsedTime = 0f;
        _hasNotifiedEnd = false;

        _originalVelocity = _ball.Velocity;
        float multiplier = DefaultSlowMotionMultiplier;
        _targetVelocity = _originalVelocity * multiplier;

        // visual cue
        _ball.Modulate = new Color(1, 0.8f, 0.8f, 1);

        GD.Print($"SlowMotionManager: Slow-motion started! Original velocity: {_originalVelocity.Length():F1}, Target: {_targetVelocity.Length():F1}");
        GameManager.Instance?.StartSlowMotion();
    }

    /// <summary>
    /// Called when acceleration phase is completely done.
    /// </summary>
    private void FinishSlowMotion()
    {
        _isActive = false;
        _elapsedTime = 0f;

        if (_ball != null)
        {
            _ball.Modulate = new Color(1, 1, 1, 1);
            GD.Print($"SlowMotionManager: Slow-motion finished! Ball restored to {_ball.Velocity.Length():F1}");
        }
    }

    /// <summary>
    /// Abort slow-motion early (for example when paddle contact happens before easing completes).
    /// </summary>
    public void CancelSlowMotion()
    {
        if (!_isActive)
        {
            return;
        }

        _isActive = false;
        _elapsedTime = 0f;
        _hasNotifiedEnd = true;

        if (_ball != null)
        {
            _ball.Modulate = new Color(1, 1, 1, 1);
        }
    }

    /// <summary>
    /// Create default ease-in curve (steepness ~0.3).
    /// Slow deceleration at first, faster deceleration toward the end.
    /// </summary>
    private Curve CreateDefaultEaseInCurve()
    {
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 0)); // Start
        curve.AddPoint(new Vector2(0.5f, 0.2f)); // Halfway point
        curve.AddPoint(new Vector2(1, 1)); // End
        return curve;
    }

    /// <summary>
    /// Create default ease-out curve (steepness ~0.6).
    /// Fast re-acceleration at first, slower re-acceleration toward the end.
    /// </summary>
    private Curve CreateDefaultEaseOutCurve()
    {
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 0)); // Start
        curve.AddPoint(new Vector2(0.5f, 0.8f)); // Halfway point
        curve.AddPoint(new Vector2(1, 1)); // End
        return curve;
    }

    /// <summary>
    /// Check if ball is approaching paddle at the trigger distance.
    /// Returns true if ball should trigger slow-motion.
    /// </summary>
    public bool ShouldTriggerSlowMotion(Ball ball, Paddle targetPaddle)
    {
        if (_isActive || ball == null || targetPaddle == null)
            return false;

        float velocityX = ball.Velocity.X;
        if (Mathf.Abs(velocityX) <= Mathf.Epsilon)
            return false;

        float dx = targetPaddle.GlobalPosition.X - ball.GlobalPosition.X;
        if (Mathf.Sign(dx) != Mathf.Sign(velocityX))
            return false;

        float triggerMs = _physicsConfig?.SlowMotionTriggerMs ?? 300;
        float timeToTargetMs = Mathf.Abs(dx / velocityX) * 1000f;
        if (timeToTargetMs > triggerMs)
            return false;

        // Avoid re-triggering when ball is already inside contact range.
        return Mathf.Abs(dx) > 10f;
    }

    /// <summary>
    /// Get current slow-motion state.
    /// </summary>
    public bool IsActive => _isActive;
}
