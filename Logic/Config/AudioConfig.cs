using Godot;

/// <summary>
/// Audio configuration resource for Guess-Pong.
/// Contains settings for music and sound effects playback.
/// </summary>
public partial class AudioConfig : Resource
{
    /// <summary>
    /// Is background music enabled?
    /// </summary>
    [Export]
    public bool MusicOn { get; set; } = true;

    /// <summary>
    /// Are sound effects enabled?
    /// </summary>
    [Export]
    public bool SfxOn { get; set; } = true;

    /// <summary>
    /// Background music volume (0.0 to 1.0).
    /// </summary>
    [Export(PropertyHint.Range, "0,1,0.01")]
    public float MusicVolume { get; set; } = 0.7f;

    /// <summary>
    /// Sound effects volume (0.0 to 1.0).
    /// </summary>
    [Export(PropertyHint.Range, "0,1,0.01")]
    public float SfxVolume { get; set; } = 0.7f;
}
