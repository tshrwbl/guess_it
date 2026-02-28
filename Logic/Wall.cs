using Godot;

public partial class Wall : Area2D
{
    public void OnWallAreaEntered(Area2D area)
    {
        if (area is Ball)
        {
            // Side walls are passive in Guess-Pong.
            // Ball miss handling is centralized in Ball.CheckMiss() and GameManager.
        }
    }
}
