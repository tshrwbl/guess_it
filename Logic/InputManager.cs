using Godot;

/// <summary>
/// InputManager: Centralized input handling for Guess-Pong.
/// Handles drag-angle strike detection, movement input, and game control inputs.
/// Should be attached to the pong scene as the main input handler.
/// </summary>
public partial class InputManager : Node
{
	// Drag detection
	private Vector2 _dragStart = Vector2.Zero;
	private Vector2 _dragCurrent = Vector2.Zero;
	private bool _isDragging = false;
	private bool _dragFromPaddle = false;

	// Input validation thresholds
	private const float MinDragDistance = 15f;      // Minimum pixels to validate drag
	private const float MinForceTrigger = 20f;      // 20px = 0.1 (10%) force minimum
	private const float MaxForceDistance = 150f;    // 150px = 1.0 (100%) force maximum

	// References
	private Paddle _playerPaddle;
	private Ball _ball;

	// Config
	private PhysicsConfig _physicsConfig;

	// Visual feedback
	private Line2D _dragPreviewLine;

	[Signal]
	public delegate void StrikeInitiatedEventHandler(Vector2 velocity);

	[Signal]
	public delegate void MovementInputEventHandler(float directionY);

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;

		// Get references from scene
		Node sceneRoot = GetTree().CurrentScene;
		if (sceneRoot == null && GetTree().Root.GetChildCount() > 0)
		{
			sceneRoot = GetTree().Root.GetChild(0);
		}

		_playerPaddle = sceneRoot?.FindChild("LeftPaddle", true, false) as Paddle;
		_ball = sceneRoot?.FindChild("Ball", true, false) as Ball;

		if (_playerPaddle == null || _ball == null)
		{
			GD.PrintErr("InputManager: Could not find Paddle or Ball in scene");
		}

		// Load physics config
		_physicsConfig = GD.Load<PhysicsConfig>("res://resources/PhysicsConfig.tres");
		if (_physicsConfig == null)
		{
			GD.PrintErr("InputManager: Could not load PhysicsConfig");
		}

		// Create visual feedback line for drag preview
		_dragPreviewLine = new Line2D();
		_dragPreviewLine.Modulate = new Color(1, 1, 1, 0.5f);
		_dragPreviewLine.Width = 2f;
		AddChild(_dragPreviewLine);

		// listen for state changes to control input locks
		if (GameManager.Instance != null)
		{
			GameManager.Instance.Connect(nameof(GameManager.StateChangedEventHandler),
				Callable.From<int>(OnGameStateChanged));
		}
	}

	public override void _Input(InputEvent @event)
	{
		var state = GameManager.Instance?.CurrentState;

		// always allow pause toggle
		if (@event is InputEventKey keyEvent && keyEvent.Pressed && keyEvent.Keycode == Key.Escape)
		{
			var gm = GameManager.Instance;
			if (gm != null)
			{
				if (gm.CurrentState == GameManager.GameState.Paused)
					gm.ResumeGame();
				else
					gm.PauseGame();
			}
		}

		// strike input only when waiting
		if (state == GameManager.GameState.WaitingForStrike)
		{
			HandleStrikeInput(@event);
		}

		// during slow-motion window/opponent approaching, allow player to reposition
		if ((state == GameManager.GameState.SlowMotion || state == GameManager.GameState.Approaching) &&
			_playerPaddle != null && !_playerPaddle.IsMovementLocked)
		{
			HandleMovementInput(@event);
		}
	}

	/// <summary>
	/// Handle drag-angle strike input.
	/// </summary>
	private void HandleStrikeInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseButton)
		{
			if (mouseButton.ButtonIndex == MouseButton.Left)
			{
				if (mouseButton.Pressed)
				{
					// Check if drag starts from paddle area
					var mousePos = mouseButton.Position;
					if (_playerPaddle != null && IsNearPaddle(mousePos, _playerPaddle))
					{
						_dragStart = mousePos;
						_dragCurrent = mousePos;
						_isDragging = true;
						_dragFromPaddle = true;
						return;
					}
				}
				else if (_isDragging && _dragFromPaddle)
				{
					// Drag ended - execute strike
					ExecuteStrike();
					_isDragging = false;
					_dragFromPaddle = false;
					_dragPreviewLine.ClearPoints();
				}
			}
		}
		else if (@event is InputEventMouseMotion mouseMotion && _isDragging && _dragFromPaddle)
		{
			_dragCurrent = mouseMotion.Position;
			UpdateDragPreview();
		}

		// Handle touch input (similar to mouse for single touch)
		else if (@event is InputEventScreenTouch touchEvent)
		{
			if (touchEvent.Pressed)
			{
				if (_playerPaddle != null && IsNearPaddle(touchEvent.Position, _playerPaddle))
				{
					_dragStart = touchEvent.Position;
					_dragCurrent = touchEvent.Position;
					_isDragging = true;
					_dragFromPaddle = true;
				}
			}
			else if (_isDragging && _dragFromPaddle)
			{
				ExecuteStrike();
				_isDragging = false;
				_dragFromPaddle = false;
				_dragPreviewLine.ClearPoints();
			}
		}
		else if (@event is InputEventScreenDrag dragEvent && _isDragging && _dragFromPaddle)
		{
			_dragCurrent = dragEvent.Position;
			UpdateDragPreview();
		}
	}

	/// <summary>
	/// Check if position is near the paddle (within interaction range).
	/// </summary>
	private bool IsNearPaddle(Vector2 position, Paddle paddle)
	{
		if (paddle == null)
			return false;

		// Check if position is within paddle's interaction bounds (expanded slightly)
		var paddleGlobalPos = paddle.GlobalPosition;
		float expandedRadius = 50f; // Larger touch area
		return position.DistanceTo(paddleGlobalPos) < expandedRadius;
	}

	/// <summary>
	/// Update visual preview of drag angle and force.
	/// </summary>
	private void UpdateDragPreview()
	{
		_dragPreviewLine.ClearPoints();

		Vector2 dragVector = _dragCurrent - _dragStart;
		float dragDistance = dragVector.Length();

		// Only show preview if drag distance exceeds minimum validation threshold
		if (dragDistance < MinDragDistance)
		{
			return;
		}

		// compute normalized direction and force
		Vector2 dir = dragVector.Normalized();
		float force = CalculateForce(dragDistance);
		float previewLength = MinForceTrigger + force * (MaxForceDistance - MinForceTrigger);

		// thickness scales with force
		_dragPreviewLine.Width = 2f + force * 8f;
		_dragPreviewLine.DefaultColor = new Color(0.3f + (0.7f * force), 0.95f, 1f - (0.4f * force), 0.85f);
		_dragPreviewLine.AddPoint(_dragStart);
		_dragPreviewLine.AddPoint(_dragStart + dir * previewLength);

		// optional arrowhead
		Vector2 perp = new Vector2(-dir.Y, dir.X) * 8f;
		Vector2 tip = _dragStart + dir * (previewLength + 10f);
		_dragPreviewLine.AddPoint(tip + perp);
		_dragPreviewLine.AddPoint(tip - perp);
	}

	/// <summary>
	/// Execute strike with calculated angle and force.
	/// </summary>
	private void ExecuteStrike()
	{
		if (_ball == null || _physicsConfig == null)
			return;

		if (GameManager.Instance?.CurrentState != GameManager.GameState.WaitingForStrike)
		{
			return;
		}

		Vector2 dragVector = _dragCurrent - _dragStart;
		float dragDistance = dragVector.Length();

		// Validate minimum drag distance
		if (dragDistance < MinDragDistance)
		{
			GD.Print("InputManager: Drag too short, strike not triggered");
			return;
		}

		// Calculate angle (relative to vertical, -90 to +90 degrees)
		float angleRadians = Mathf.Atan2(dragVector.X, -dragVector.Y); // Negative Y = up
		float angleDegrees = Mathf.RadToDeg(angleRadians);

		// Calculate force (0.05 at 15px, 0.1 at 20px, 1.0 at 150px+, linear interpolation)
		float force = CalculateForce(dragDistance);

		// Calculate velocity; incorporate ball's current speed multiplier to honor progression
		float speed = _physicsConfig.BaseSpeed * force * (_ball?.SpeedMultiplier ?? 1f);
		Vector2 velocity = new Vector2(
			Mathf.Sin(angleRadians) * speed,
			-Mathf.Cos(angleRadians) * speed
		);

		GD.Print($"InputManager: Strike executed - Angle: {angleDegrees:F1}°, Force: {force:F2}, Speed: {speed:F1}");

		// Apply velocity to ball
		_ball.Velocity = velocity;
		_ball.ClearTrail();
		
		// Signal strike and transition to ball in flight
		EmitSignal(nameof(StrikeInitiatedEventHandler), velocity);
		GameManager.Instance?.SetState(GameManager.GameState.BallInFlight);
	}

	/// <summary>
	/// Calculate force multiplier from drag distance.
	/// 15px = 0.05, 20px = 0.1, 150px+ = 1.0, linear interpolation
	/// </summary>
	private float CalculateForce(float dragDistance)
	{
		if (dragDistance < MinDragDistance)
			return 0f;

		if (dragDistance < MinForceTrigger)
		{
			// Proportional force between 15-20px: 0.05 to 0.1
			return Mathf.Lerp(0.05f, 0.1f, (dragDistance - MinDragDistance) / (MinForceTrigger - MinDragDistance));
		}

		if (dragDistance >= MaxForceDistance)
			return 1f;

		// Linear interpolation between 20-150px: 0.1 to 1.0
		return Mathf.Lerp(0.1f, 1f, (dragDistance - MinForceTrigger) / (MaxForceDistance - MinForceTrigger));
	}

	/// <summary>
	/// Lock input (called during slow-motion and strike resolution).
	/// </summary>
	public void LockInput()
	{
		_isDragging = false;
		_dragFromPaddle = false;
		_dragPreviewLine.ClearPoints();
	}

	/// <summary>
	/// Handle generic movement input for the player paddle when allowed.
	/// </summary>
	private void HandleMovementInput(InputEvent @event)
	{
		if (_playerPaddle == null)
			return;

		if (@event is InputEventMouseMotion mm)
		{
			_playerPaddle.TargetY = mm.Position.Y;
		}
		else if (@event is InputEventScreenDrag sd)
		{
			_playerPaddle.TargetY = sd.Position.Y;
		}
	}

	/// <summary>
	/// Unlock input (called when returning to WaitingForStrike state).
	/// </summary>
	public void UnlockInput()
	{
		// nothing to do; input gating happens in _Input based on game state
	}

	private void OnGameStateChanged(int newStateInt)
	{
		var newState = (GameManager.GameState)newStateInt;
		if (newState == GameManager.GameState.WaitingForStrike)
		{
			// clear any residual drag state
			LockInput();
		}
	}
}
