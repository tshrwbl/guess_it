using Godot;
using System;

/// <summary>
/// Paddle controller for Guess-Pong.
/// Handles movement and collision detection. Movement control is delegated to InputManager (player) or AIController (AI).
/// Ball striking logic is delegated to GameManager and strike mechanics.
/// </summary>
public partial class Paddle : Area2D
{
    /// <summary>
    /// Is movement currently locked? Set by GameManager during slow-motion and strike resolution phases.
    /// </summary>
    public bool IsMovementLocked { get; set; } = false;

    /// <summary>
    /// Paddle movement speed (pixels/second). Can be overridden by InputManager or AIController.
    /// </summary>
    public float MoveSpeed { get; set; } = 200f;

    /// <summary>
    /// Desired target Y position for movement (set by InputManager or AIController).
    /// </summary>
    [Export]
    public float TargetY { get; set; } = 0f;

    /// <summary>
    /// Is this the player-controlled paddle (left) or AI-controlled (right)?
    /// </summary>
    [Export]
    public bool IsPlayerControlled { get; set; } = true;

    /// <summary>
    /// Signal emitted when ball contacts this paddle at normal speed (outside slow-motion).
    /// </summary>
    [Signal]
    public delegate void BallContactEventHandler(Ball ball);

    public override void _Ready()
    {
        TargetY = Position.Y;

        // Connect area entered signal for collision detection
        AreaEntered += OnAreaEntered;
    }

    public override void _Process(double delta)
    {
        // Movement is locked during slow-motion window and strike resolution
        if (IsMovementLocked)
            return;

        // Move toward target Y position (if set by InputManager or AIController)
        if (!Mathf.IsEqualApprox(TargetY, Position.Y))
        {
            Vector2 position = Position;
            float direction = Mathf.Sign(TargetY - position.Y);
            position.Y += direction * MoveSpeed * (float)delta;
            var viewport = GetViewportRect();
            position.Y = Mathf.Clamp(position.Y, 16, viewport.Size.Y - 16);
            Position = position;

            // stop moving when we reach target (within a small epsilon)
            if (Mathf.Abs(position.Y - TargetY) < 1f)
            {
                TargetY = position.Y;
            }
        }
    }

    /// <summary>
    /// Called when ball contacts paddle. Emits signal for GameManager to handle strike mechanics.
    /// </summary>
    private void OnAreaEntered(Area2D area)
    {
        if (area is Ball ball)
        {
            EmitSignal(nameof(BallContactEventHandler), ball);
        }
    }
}
