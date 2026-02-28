using Godot;

/// <summary>
/// AI configuration resource for Guess-Pong.
/// Contains tunable parameters for AI difficulty levels and behavior.
/// </summary>
public partial class AIConfig : Resource
{
    /// <summary>
    /// AI miss rate for Easy difficulty (default: 0.25 = 25% miss, 75% catch).
    /// </summary>
    [Export]
    public float EasyMissRate { get; set; } = 0.25f;

    /// <summary>
    /// AI miss rate for Medium difficulty (default: 0.50 = 50% miss, 50% catch).
    /// </summary>
    [Export]
    public float MediumMissRate { get; set; } = 0.50f;

    /// <summary>
    /// AI miss rate for Hard difficulty (default: 0.70 = 70% miss, 30% catch).
    /// </summary>
    [Export]
    public float HardMissRate { get; set; } = 0.70f;

    /// <summary>
    /// Number of consecutive wins or losses required to change difficulty level.
    /// </summary>
    [Export]
    public int StreakToChangeLevel { get; set; } = 3;
}
