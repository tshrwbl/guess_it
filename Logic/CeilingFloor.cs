using Godot;

/// <summary>
/// Ceiling/Floor collision handler for Guess-Pong.
/// Detects when ball hits ceiling or floor and reverses vertical velocity.
/// </summary>
public partial class CeilingFloor : Area2D
{
    public void OnAreaEntered(Area2D area)
    {
        if (area is Ball ball)
        {
            // Bounce ball vertically (reverse Y velocity component)
            ball.BounceVertical();
        }
    }
}
