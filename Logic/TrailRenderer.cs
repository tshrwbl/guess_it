using Godot;

/// <summary>
/// TrailRenderer: Renders ball trajectory trail using Line2D.
/// Reads ball trail buffer and draws line segments with fade effect.
/// </summary>
public partial class TrailRenderer : Line2D
{
    private Ball _ball;

    public override void _Ready()
    {
        // Get reference to ball
        _ball = GetParent() as Ball;
        if (_ball == null)
        {
            GD.PrintErr("TrailRenderer: Could not find Ball in scene");
        }

        // Configure line appearance
        Width = 3f;
        DefaultColor = new Color(1f, 1f, 1f, 0.8f);

        var gradient = new Gradient();
        gradient.AddPoint(0f, new Color(1f, 1f, 1f, 0.1f));
        gradient.AddPoint(0.7f, new Color(1f, 1f, 1f, 0.45f));
        gradient.AddPoint(1f, new Color(1f, 1f, 1f, 0.9f));
        Gradient = gradient;
    }

    public override void _Process(double delta)
    {
        if (_ball?.TrailBuffer == null || _ball.TrailBuffer.Count == 0)
        {
            ClearPoints();
            return;
        }

        // Clear and redraw trail
        ClearPoints();

        // Convert queue to array of points
        var trailPoints = _ball.TrailBuffer.ToArray();

        // Add points to line with fade effect
        for (int i = 0; i < trailPoints.Length; i++)
        {
            AddPoint(trailPoints[i]);
        }
    }
}
