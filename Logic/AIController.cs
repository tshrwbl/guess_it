using Godot;

/// <summary>
/// AIController handles trajectory prediction, catch/miss decisions,
/// and dynamic difficulty progression.
/// </summary>
public partial class AIController : Node
{
    public enum DifficultyLevel
    {
        Easy,
        Medium,
        Hard
    }

    private DifficultyLevel _currentDifficulty = DifficultyLevel.Easy;
    private int _consecutivePlayerWins;
    private int _consecutivePlayerLosses;
    private float _missRate = 0.25f;

    private Ball _ball;
    private Paddle _aiPaddle;
    private Paddle _playerPaddle;
    private PhysicsConfig _physicsConfig;
    private AIConfig _aiConfig;

    private Vector2 _targetPosition = Vector2.Zero;
    private bool _shouldMiss;
    private bool _decisionMadeThisWindow;

    [Signal]
    public delegate void DifficultyChangedEventHandler(int newDifficulty);

    public override void _Ready()
    {
        GD.Randomize();

        _physicsConfig ??= GameManager.Instance?.PhysicsConfig;
        _aiConfig ??= GameManager.Instance?.AIConfig;

        Node sceneRoot = GetTree().CurrentScene;
        if (sceneRoot == null && GetTree().Root.GetChildCount() > 0)
        {
            sceneRoot = GetTree().Root.GetChild(0);
        }

        if (_ball == null) _ball = sceneRoot?.FindChild("Ball", true, false) as Ball;
        if (_aiPaddle == null) _aiPaddle = sceneRoot?.FindChild("RightPaddle", true, false) as Paddle;
        if (_playerPaddle == null) _playerPaddle = sceneRoot?.FindChild("LeftPaddle", true, false) as Paddle;

        UpdateMissRate();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.Connect(nameof(GameManager.StateChangedEventHandler), Callable.From<int>(OnGameStateChanged));
        }
    }

    public override void _Process(double delta)
    {
        if (_aiPaddle == null || _ball == null || GameManager.Instance == null)
        {
            return;
        }

        if (GameManager.Instance.CurrentState == GameManager.GameState.SlowMotion &&
            IsBallApproachingAI() &&
            !_aiPaddle.IsMovementLocked)
        {
            MoveTowardTarget();
        }
    }

    private void OnGameStateChanged(int newStateInt)
    {
        var newState = (GameManager.GameState)newStateInt;

        if (newState == GameManager.GameState.SlowMotion && IsBallApproachingAI() && !_decisionMadeThisWindow)
        {
            PredictAndDecide();
            _decisionMadeThisWindow = true;
            return;
        }

        if (newState == GameManager.GameState.BallInFlight || newState == GameManager.GameState.WaitingForStrike)
        {
            _decisionMadeThisWindow = false;
            _shouldMiss = false;
        }
    }

    private bool IsBallApproachingAI()
    {
        return _ball != null && _ball.Velocity.X > 0f;
    }

    /// <summary>
    /// Predict landing position and choose whether to catch or intentionally miss.
    /// </summary>
    private void PredictAndDecide()
    {
        if (_ball == null || _aiPaddle == null)
        {
            return;
        }

        Vector2 predictedLandingPos = PredictBallLanding(_ball, _aiPaddle);
        _targetPosition = new Vector2(_aiPaddle.GlobalPosition.X, predictedLandingPos.Y);
        _shouldMiss = RollMiss();

        if (_shouldMiss)
        {
            float viewportHeight = GetViewport().GetVisibleRect().Size.Y;
            float offset = _targetPosition.Y < viewportHeight * 0.5f ? 170f : -170f;
            _targetPosition.Y = Mathf.Clamp(_targetPosition.Y + offset, 16f, viewportHeight - 16f);
        }
    }

    /// <summary>
    /// Predict where the ball will be when it crosses the target paddle X coordinate.
    /// Includes ceiling/floor bounce simulation.
    /// </summary>
    private Vector2 PredictBallLanding(Ball ball, Paddle targetPaddle)
    {
        Vector2 simPos = ball.GlobalPosition;
        Vector2 simVel = ball.Velocity;
        float targetX = targetPaddle.GlobalPosition.X;
        float top = 0f;
        float bottom = GetViewport().GetVisibleRect().Size.Y;

        const float dt = 1f / 120f;
        const int maxSteps = 2400;

        for (int i = 0; i < maxSteps; i++)
        {
            Vector2 prevPos = simPos;
            simPos += simVel * dt;

            if (simPos.Y < top)
            {
                simPos.Y = top + (top - simPos.Y);
                simVel.Y = -simVel.Y;
            }
            else if (simPos.Y > bottom)
            {
                simPos.Y = bottom - (simPos.Y - bottom);
                simVel.Y = -simVel.Y;
            }

            bool crossedTarget =
                (simVel.X > 0f && prevPos.X <= targetX && simPos.X >= targetX) ||
                (simVel.X < 0f && prevPos.X >= targetX && simPos.X <= targetX);

            if (crossedTarget)
            {
                return new Vector2(targetX, simPos.Y);
            }
        }

        return new Vector2(targetX, simPos.Y);
    }

    private bool RollMiss()
    {
        return GD.Randf() < _missRate;
    }

    private void MoveTowardTarget()
    {
        if (_aiPaddle == null)
        {
            return;
        }

        _aiPaddle.TargetY = _targetPosition.Y;
    }

    /// <summary>
    /// Update difficulty streaks after each scored point.
    /// </summary>
    public void OnRallyEnded(bool playerWon)
    {
        if (_aiConfig == null)
        {
            return;
        }

        if (playerWon)
        {
            _consecutivePlayerWins++;
            _consecutivePlayerLosses = 0;

            if (_consecutivePlayerWins >= _aiConfig.StreakToChangeLevel)
            {
                AdvanceDifficulty();
                _consecutivePlayerWins = 0;
            }
        }
        else
        {
            _consecutivePlayerLosses++;
            _consecutivePlayerWins = 0;

            if (_consecutivePlayerLosses >= _aiConfig.StreakToChangeLevel)
            {
                DowngradeDifficulty();
                _consecutivePlayerLosses = 0;
            }
        }
    }

    private void AdvanceDifficulty()
    {
        DifficultyLevel newDifficulty = _currentDifficulty switch
        {
            DifficultyLevel.Easy => DifficultyLevel.Medium,
            DifficultyLevel.Medium => DifficultyLevel.Hard,
            _ => DifficultyLevel.Hard
        };

        SetDifficulty(newDifficulty);
    }

    private void DowngradeDifficulty()
    {
        DifficultyLevel newDifficulty = _currentDifficulty switch
        {
            DifficultyLevel.Hard => DifficultyLevel.Medium,
            DifficultyLevel.Medium => DifficultyLevel.Easy,
            _ => DifficultyLevel.Easy
        };

        SetDifficulty(newDifficulty);
    }

    private void SetDifficulty(DifficultyLevel newDifficulty)
    {
        if (newDifficulty == _currentDifficulty)
        {
            return;
        }

        _currentDifficulty = newDifficulty;
        UpdateMissRate();

        EmitSignal(nameof(DifficultyChangedEventHandler), (int)_currentDifficulty);
        GameManager.Instance?.OnDifficultyChanged(_currentDifficulty.ToString());
    }

    private void UpdateMissRate()
    {
        _missRate = _currentDifficulty switch
        {
            DifficultyLevel.Easy => _aiConfig?.EasyMissRate ?? 0.25f,
            DifficultyLevel.Medium => _aiConfig?.MediumMissRate ?? 0.50f,
            DifficultyLevel.Hard => _aiConfig?.HardMissRate ?? 0.70f,
            _ => 0.25f
        };
    }

    public void SetBall(Ball ball) => _ball = ball;
    public void SetAIPaddle(Paddle paddle) => _aiPaddle = paddle;
    public void SetPlayerPaddle(Paddle paddle) => _playerPaddle = paddle;
    public void SetPhysicsConfig(PhysicsConfig config) => _physicsConfig = config;
    public void SetAIConfig(AIConfig config)
    {
        _aiConfig = config;
        UpdateMissRate();
    }

    public DifficultyLevel CurrentDifficulty => _currentDifficulty;
    public Vector2 TargetPosition => _targetPosition;
    public float CurrentMissRate => _missRate;
    public int ConsecutivePlayerWins => _consecutivePlayerWins;
    public int ConsecutivePlayerLosses => _consecutivePlayerLosses;
}
