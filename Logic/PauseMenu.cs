using Godot;

/// <summary>
/// Pause overlay with resume/quit actions and audio toggles.
/// </summary>
public partial class PauseMenu : CanvasLayer
{
	private GameManager _gameManager;
	private AudioManager _audioManager;
	private CheckButton _musicToggle;
	private CheckButton _sfxToggle;

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.WhenPaused;
		BuildUi();
		ResolveReferences();
		ConnectSignals();

		Visible = false;
	}

	private void BuildUi()
	{
		var bgPanel = new Panel();
		bgPanel.Modulate = new Color(0f, 0f, 0f, 0.72f);
		bgPanel.AnchorLeft = 0f;
		bgPanel.AnchorTop = 0f;
		bgPanel.AnchorRight = 1f;
		bgPanel.AnchorBottom = 1f;
		AddChild(bgPanel);

		var center = new CenterContainer();
		center.AnchorLeft = 0.5f;
		center.AnchorTop = 0.5f;
		center.AnchorRight = 0.5f;
		center.AnchorBottom = 0.5f;
		center.OffsetLeft = -190f;
		center.OffsetTop = -140f;
		center.OffsetRight = 190f;
		center.OffsetBottom = 140f;
		AddChild(center);

		var card = new PanelContainer();
		center.AddChild(card);

		var vbox = new VBoxContainer();
		vbox.CustomMinimumSize = new Vector2(340f, 240f);
		vbox.AddThemeConstantOverride("separation", 10);
		card.AddChild(vbox);

		var title = new Label();
		title.Text = "Paused";
		title.HorizontalAlignment = HorizontalAlignment.Center;
		title.AddThemeConstantOverride("font_size", 24);
		vbox.AddChild(title);

		_musicToggle = new CheckButton();
		_musicToggle.Text = "Music";
		_musicToggle.Toggled += OnMusicToggled;
		vbox.AddChild(_musicToggle);

		_sfxToggle = new CheckButton();
		_sfxToggle.Text = "SFX";
		_sfxToggle.Toggled += OnSfxToggled;
		vbox.AddChild(_sfxToggle);

		var resumeBtn = new Button();
		resumeBtn.Text = "Resume";
		resumeBtn.Pressed += OnResumePressed;
		vbox.AddChild(resumeBtn);

		var quitBtn = new Button();
		quitBtn.Text = "Quit";
		quitBtn.Pressed += OnQuitPressed;
		vbox.AddChild(quitBtn);
	}

	private void ResolveReferences()
	{
		Node sceneRoot = GetTree().CurrentScene;
		if (sceneRoot == null && GetTree().Root.GetChildCount() > 0)
		{
			sceneRoot = GetTree().Root.GetChild(0);
		}

		_gameManager = sceneRoot?.FindChild("GameManager", true, false) as GameManager ?? GameManager.Instance;
		_audioManager = sceneRoot?.FindChild("AudioManager", true, false) as AudioManager;

		if (_audioManager != null)
		{
			_musicToggle.ButtonPressed = _audioManager.IsMusicEnabled;
			_sfxToggle.ButtonPressed = _audioManager.IsSfxEnabled;
		}
	}

	private void ConnectSignals()
	{
		if (_gameManager != null)
		{
			_gameManager.Connect(nameof(GameManager.StateChangedEventHandler), Callable.From<int>(OnStateChanged));
		}
	}

	private void OnStateChanged(int newStateInt)
	{
		var newState = (GameManager.GameState)newStateInt;
		Visible = newState == GameManager.GameState.Paused;

		if (Visible && _audioManager != null)
		{
			_musicToggle.ButtonPressed = _audioManager.IsMusicEnabled;
			_sfxToggle.ButtonPressed = _audioManager.IsSfxEnabled;
		}
	}

	private void OnResumePressed()
	{
		_gameManager?.ResumeGame();
	}

	private void OnQuitPressed()
	{
		GetTree().Quit();
	}

	private void OnMusicToggled(bool enabled)
	{
		_audioManager?.SetMusicEnabled(enabled);
	}

	private void OnSfxToggled(bool enabled)
	{
		_audioManager?.SetSfxEnabled(enabled);
	}
}
