using Godot;

/// <summary>
/// GameManager: central orchestrator for Guess-Pong game flow.
/// Manages state transitions, scoring, and coordination across core systems.
/// </summary>
public partial class GameManager : Node
{
    public enum GameState
    {
        Initializing,
        WaitingForStrike,
        BallInFlight,
        SlowMotion,
        Approaching,
        StrikeResolve,
        UpdatingScore,
        Paused
    }

    private static GameManager _instance;

    private GameState _currentState = GameState.Initializing;
    private GameState _previousState = GameState.Initializing;
    private int _scorePlayer;
    private int _scoreOpponent;
    private int _rallyCount;

    public Ball Ball { get; set; }
    public Paddle PlayerPaddle { get; set; }
    public Paddle OpponentPaddle { get; set; }
    public AIController AIController { get; set; }
    public SlowMotionManager SlowMotionManager { get; set; }

    public PhysicsConfig PhysicsConfig { get; set; }
    public AIConfig AIConfig { get; set; }
    public AudioConfig AudioConfig { get; set; }

    [Signal]
    public delegate void StateChangedEventHandler(int newState);

    [Signal]
    public delegate void ScoreUpdatedEventHandler(int playerScore, int opponentScore);

    [Signal]
    public delegate void DifficultyChangedEventHandler(string difficulty);

    [Signal]
    public delegate void SlowMotionStartedEventHandler();

    [Signal]
    public delegate void SlowMotionEndedEventHandler();

    [Signal]
    public delegate void RallyStartedEventHandler();

    [Signal]
    public delegate void RallyEndedEventHandler(bool playerWon);

    [Signal]
    public delegate void BallMissRegisteredEventHandler(bool missedByPlayer);

    [Signal]
    public delegate void PointScoredEventHandler(bool playerScored);

    [Signal]
    public delegate void PaddleBouncedEventHandler(bool playerPaddle);

    public override void _Ready()
    {
        if (_instance != null && _instance != this)
        {
            QueueFree();
            return;
        }
        _instance = this;

        LoadConfigs();
        ResolveSceneReferences();
        InjectDependencies();
        ConfigurePaddles();
        ConnectSignals();

        if (Ball != null)
        {
            Ball.Velocity = Vector2.Zero;
            Ball.ClearTrail();
        }

        SetState(GameState.WaitingForStrike);
        EmitSignal(nameof(ScoreUpdatedEventHandler), _scorePlayer, _scoreOpponent);
        EmitSignal(nameof(DifficultyChangedEventHandler), AIController?.CurrentDifficulty.ToString() ?? "Easy");
    }

    public override void _Process(double delta)
    {
        if (_currentState != GameState.BallInFlight || Ball == null || SlowMotionManager == null)
        {
            return;
        }

        Paddle target = Ball.Velocity.X >= 0f ? OpponentPaddle : PlayerPaddle;
        if (target != null && SlowMotionManager.ShouldTriggerSlowMotion(Ball, target))
        {
            SlowMotionManager.StartSlowMotion(Ball, target);
        }
    }

    private void LoadConfigs()
    {
        PhysicsConfig = GD.Load<PhysicsConfig>("res://resources/PhysicsConfig.tres");
        AIConfig = GD.Load<AIConfig>("res://resources/AIConfig.tres");
        AudioConfig = GD.Load<AudioConfig>("res://resources/AudioConfig.tres");

        if (PhysicsConfig == null || AIConfig == null || AudioConfig == null)
        {
            GD.PrintErr("GameManager: Failed to load one or more config resources.");
        }
    }

    private void ResolveSceneReferences()
    {
        Node sceneRoot = GetTree().CurrentScene;
        if (sceneRoot == null && GetTree().Root.GetChildCount() > 0)
        {
            sceneRoot = GetTree().Root.GetChild(0);
        }

        if (sceneRoot == null)
        {
            GD.PrintErr("GameManager: Scene root is null.");
            return;
        }

        Ball ??= sceneRoot.FindChild("Ball", true, false) as Ball;
        PlayerPaddle ??= sceneRoot.FindChild("LeftPaddle", true, false) as Paddle;
        OpponentPaddle ??= sceneRoot.FindChild("RightPaddle", true, false) as Paddle;
        SlowMotionManager ??= sceneRoot.FindChild("SlowMotionManager", true, false) as SlowMotionManager;
        AIController ??= sceneRoot.FindChild("AIController", true, false) as AIController;

        if (Ball == null) GD.PrintErr("GameManager: Could not find Ball.");
        if (PlayerPaddle == null) GD.PrintErr("GameManager: Could not find LeftPaddle.");
        if (OpponentPaddle == null) GD.PrintErr("GameManager: Could not find RightPaddle.");
        if (SlowMotionManager == null) GD.PrintErr("GameManager: Could not find SlowMotionManager.");
        if (AIController == null) GD.PrintErr("GameManager: Could not find AIController.");
    }

    private void InjectDependencies()
    {
        if (AIController == null)
        {
            return;
        }

        if (Ball != null) AIController.SetBall(Ball);
        if (OpponentPaddle != null) AIController.SetAIPaddle(OpponentPaddle);
        if (PlayerPaddle != null) AIController.SetPlayerPaddle(PlayerPaddle);
        if (PhysicsConfig != null) AIController.SetPhysicsConfig(PhysicsConfig);
        if (AIConfig != null) AIController.SetAIConfig(AIConfig);
    }

    private void ConfigurePaddles()
    {
        if (PlayerPaddle != null)
        {
            PlayerPaddle.IsPlayerControlled = true;
            PlayerPaddle.MoveSpeed = 300f;
        }

        if (OpponentPaddle != null)
        {
            OpponentPaddle.IsPlayerControlled = false;
            OpponentPaddle.MoveSpeed = 300f;
        }
    }

    private void ConnectSignals()
    {
        if (Ball != null)
        {
            Ball.Connect(nameof(Ball.BallMissedEventHandler), Callable.From<bool>(OnBallMissed));
            Ball.Connect(nameof(Ball.PaddleContactEventHandler), Callable.From<Paddle>(OnBallPaddleContact));
        }
    }

    private void OnBallPaddleContact(Paddle paddle)
    {
        if (Ball == null || paddle == null)
        {
            return;
        }

        if (_currentState != GameState.BallInFlight && _currentState != GameState.Approaching)
        {
            return;
        }

        Paddle expectedPaddle = Ball.Velocity.X >= 0f ? OpponentPaddle : PlayerPaddle;
        if (expectedPaddle == null || paddle != expectedPaddle)
        {
            return;
        }

        SlowMotionManager?.CancelSlowMotion();
        Ball.BounceHorizontal();
        EmitSignal(nameof(PaddleBouncedEventHandler), paddle == PlayerPaddle);

        if (PlayerPaddle != null) PlayerPaddle.IsMovementLocked = false;
        if (OpponentPaddle != null) OpponentPaddle.IsMovementLocked = false;

        SetState(GameState.BallInFlight);
    }

    private void OnBallMissed(bool missedByPlayer)
    {
        bool playerScored = !missedByPlayer;
        EmitSignal(nameof(BallMissRegisteredEventHandler), missedByPlayer);

        if (playerScored)
        {
            IncrementPlayerScore();
            AIController?.OnRallyEnded(true);
        }
        else
        {
            IncrementOpponentScore();
            AIController?.OnRallyEnded(false);
        }

        EmitSignal(nameof(PointScoredEventHandler), playerScored);
        EmitSignal(nameof(RallyEndedEventHandler), playerScored);
        ServeFromScoringPaddle(playerScored);
    }

    private void ServeFromScoringPaddle(bool playerScored)
    {
        if (Ball == null || PlayerPaddle == null || OpponentPaddle == null)
        {
            return;
        }

        Vector2 servePosition;
        Vector2 serveDirection;

        if (playerScored)
        {
            servePosition = PlayerPaddle.GlobalPosition + new Vector2(20f, 0f);
            serveDirection = Vector2.Right;
        }
        else
        {
            servePosition = OpponentPaddle.GlobalPosition + new Vector2(-20f, 0f);
            serveDirection = Vector2.Left;
        }

        Ball.ServeFrom(servePosition, serveDirection);
        ResetForNewRally();
    }

    public GameState CurrentState => _currentState;
    public int ScorePlayer => _scorePlayer;
    public int ScoreOpponent => _scoreOpponent;
    public int RallyCount => _rallyCount;

    public void SetState(GameState newState)
    {
        if (_currentState == newState)
        {
            return;
        }

        _currentState = newState;
        EmitSignal(nameof(StateChangedEventHandler), (int)newState);
    }

    public void IncrementPlayerScore()
    {
        _scorePlayer++;
        EmitSignal(nameof(ScoreUpdatedEventHandler), _scorePlayer, _scoreOpponent);
    }

    public void IncrementOpponentScore()
    {
        _scoreOpponent++;
        EmitSignal(nameof(ScoreUpdatedEventHandler), _scorePlayer, _scoreOpponent);
    }

    public void StartSlowMotion()
    {
        SetState(GameState.SlowMotion);

        if (Ball != null)
        {
            if (Ball.Velocity.X > 0f && OpponentPaddle != null)
            {
                OpponentPaddle.IsMovementLocked = false;
            }
            else if (Ball.Velocity.X < 0f && PlayerPaddle != null)
            {
                PlayerPaddle.IsMovementLocked = false;
            }
        }

        EmitSignal(nameof(SlowMotionStartedEventHandler));
    }

    public void EndSlowMotion()
    {
        SetState(GameState.Approaching);

        if (Ball != null)
        {
            if (Ball.Velocity.X > 0f && OpponentPaddle != null)
            {
                OpponentPaddle.IsMovementLocked = true;
            }
            else if (Ball.Velocity.X < 0f && PlayerPaddle != null)
            {
                PlayerPaddle.IsMovementLocked = true;
            }
        }

        EmitSignal(nameof(SlowMotionEndedEventHandler));
    }

    public void OnDifficultyChanged(string difficulty)
    {
        EmitSignal(nameof(DifficultyChangedEventHandler), difficulty);
    }

    public void PauseGame()
    {
        if (_currentState == GameState.Paused)
        {
            return;
        }

        _previousState = _currentState;

        if (PlayerPaddle != null) PlayerPaddle.IsMovementLocked = true;
        if (OpponentPaddle != null) OpponentPaddle.IsMovementLocked = true;

        GetTree().Paused = true;
        SetState(GameState.Paused);
    }

    public void ResumeGame()
    {
        if (_currentState != GameState.Paused)
        {
            return;
        }

        GetTree().Paused = false;
        GameState restoreState = _previousState == GameState.Paused ? GameState.WaitingForStrike : _previousState;
        SetState(restoreState);

        if (restoreState == GameState.Approaching)
        {
            if (Ball != null)
            {
                if (PlayerPaddle != null) PlayerPaddle.IsMovementLocked = Ball.Velocity.X < 0f;
                if (OpponentPaddle != null) OpponentPaddle.IsMovementLocked = Ball.Velocity.X > 0f;
            }
        }
        else
        {
            if (PlayerPaddle != null) PlayerPaddle.IsMovementLocked = false;
            if (OpponentPaddle != null) OpponentPaddle.IsMovementLocked = false;
        }
    }

    public void ResetForNewRally()
    {
        _rallyCount++;
        if (PlayerPaddle != null) PlayerPaddle.IsMovementLocked = false;
        if (OpponentPaddle != null) OpponentPaddle.IsMovementLocked = false;

        SetState(GameState.BallInFlight);
        EmitSignal(nameof(RallyStartedEventHandler));
    }

    public static GameManager Instance => _instance;
}
