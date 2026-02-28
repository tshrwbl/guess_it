using Godot;

/// <summary>
/// HUD: Displays game UI including scores, difficulty level, and game state.
/// </summary>
public partial class HUD : Node
{
    private Label _scoreLabel;
    private Label _difficultyLabel;
    private Label _stateLabel;

    [Export]
    public Color PlayerScoreColor { get; set; } = Colors.White;

    [Export]
    public Color OpponentScoreColor { get; set; } = Colors.Gray;

    public override void _Ready()
    {
        // Create or find UI labels
        _scoreLabel = GetNode<Label>("ScoreLabel");
        _difficultyLabel = GetNode<Label>("DifficultyLabel");
        _stateLabel = GetNode<Label>("StateLabel");

        if (_scoreLabel != null)
        {
            _scoreLabel.Text = "0 : 0";
        }

        if (_difficultyLabel != null)
        {
            _difficultyLabel.Text = "AI: Easy";
        }

        // Connect to GameManager signals
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Connect(nameof(GameManager.ScoreUpdatedEventHandler), Callable.From<int, int>(OnScoreUpdated));
            GameManager.Instance.Connect(nameof(GameManager.DifficultyChangedEventHandler), Callable.From<string>(OnDifficultyChanged));
            GameManager.Instance.Connect(nameof(GameManager.StateChangedEventHandler), Callable.From<int>(OnStateChanged));
        }
    }

    private void OnScoreUpdated(int playerScore, int opponentScore)
    {
        if (_scoreLabel != null)
        {
            _scoreLabel.Text = $"{playerScore} : {opponentScore}";
        }
    }

    private void OnDifficultyChanged(string difficulty)
    {
        if (_difficultyLabel != null)
        {
            _difficultyLabel.Text = $"AI: {difficulty}";
        }
    }

    private void OnStateChanged(int newStateInt)
    {
        var newState = (GameManager.GameState)newStateInt;
        if (_stateLabel != null)
        {
            _stateLabel.Text = newState.ToString();
        }
    }

    public override void _ExitTree()
    {
        // Disconnect signals
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Disconnect(nameof(GameManager.ScoreUpdatedEventHandler), Callable.From<int, int>(OnScoreUpdated));
            GameManager.Instance.Disconnect(nameof(GameManager.DifficultyChangedEventHandler), Callable.From<string>(OnDifficultyChanged));
            GameManager.Instance.Disconnect(nameof(GameManager.StateChangedEventHandler), Callable.From<int>(OnStateChanged));
        }
    }
}
