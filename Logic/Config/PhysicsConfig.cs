using Godot;

/// <summary>
/// Physics configuration resource for Guess-Pong.
/// Contains tunable parameters for ball movement, bouncing, and slow-motion mechanics.
/// </summary>
public partial class PhysicsConfig : Resource
{
    /// <summary>
    /// Initial ball speed (pixels/second).
    /// </summary>
    [Export]
    public float BaseSpeed { get; set; } = 300f;

    /// <summary>
    /// Ball velocity multiplier on wall bounce (1.0 = perfect reflection).
    /// </summary>
    [Export]
    public float BounceElasticity { get; set; } = 1.0f;

    /// <summary>
    /// Distance in milliseconds before ball reaches paddle when slow-motion triggers.
    /// </summary>
    [Export]
    public int SlowMotionTriggerMs { get; set; } = 300;

    /// <summary>
    /// Duration of slow-motion decision window in milliseconds.
    /// </summary>
    [Export]
    public int SlowMotionDurationMs { get; set; } = 500;

    /// <summary>
    /// Speed multiplier applied per bounce (1.01 = 1% increase per bounce).
    /// </summary>
    [Export]
    public float BallSpeedIncreasePerBounce { get; set; } = 1.01f;

    /// <summary>
    /// Ease-in curve for slow-motion deceleration (steepness ~0.3).
    /// If null, a default curve will be generated at runtime.
    /// </summary>
    [Export]
    public Curve SlowMotionEaseInCurve { get; set; }

    /// <summary>
    /// Ease-out curve for slow-motion acceleration (steepness ~0.6).
    /// If null, a default curve will be generated at runtime.
    /// </summary>
    [Export]
    public Curve SlowMotionEaseOutCurve { get; set; }

    /// <summary>
    /// Duration of the ease‑out acceleration phase in milliseconds (after the
    /// 500ms slow‑motion window). Default is 200ms per design notes.
    /// This is tunable so play‑testing can adjust how quickly the ball returns
    /// to full speed.
    /// </summary>
    [Export]
    public int SlowMotionEaseOutDurationMs { get; set; } = 200;

    /// <summary>
    /// Tunable multiplier used during balancing to decide when speed progression
    /// becomes too punishing in long rallies.
    /// </summary>
    [Export(PropertyHint.Range, "1.0,4.0,0.01")]
    public float PlayabilityThreshold { get; set; } = 1.8f;
}
