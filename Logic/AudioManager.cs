using Godot;

/// <summary>
/// AudioManager: handles music/SFX playback, toggle state, and persistence.
/// </summary>
public partial class AudioManager : Node
{
    private const string SettingsPath = "user://audio_settings.cfg";
    private const string SettingsSection = "audio";
    private const string MusicOnKey = "music_on";
    private const string SfxOnKey = "sfx_on";
    private const string MusicVolumeKey = "music_volume";
    private const string SfxVolumeKey = "sfx_volume";

    [Export]
    public AudioStream MusicStream { get; set; }

    [Export]
    public AudioStream StrikeSfx { get; set; }

    [Export]
    public AudioStream BounceSfx { get; set; }

    [Export]
    public AudioStream ScoreSfx { get; set; }

    [Export]
    public AudioStream MissSfx { get; set; }

    private AudioConfig _audioConfig;
    private AudioStreamPlayer _musicPlayer;
    private AudioStreamPlayer _sfxPlayer;
    private InputManager _inputManager;
    private GameManager _gameManager;

    public bool IsMusicEnabled { get; private set; } = true;
    public bool IsSfxEnabled { get; private set; } = true;

    public override void _Ready()
    {
        _audioConfig = GD.Load<AudioConfig>("res://resources/AudioConfig.tres");
        if (_audioConfig == null)
        {
            GD.PrintErr("AudioManager: Could not load AudioConfig.tres. Using defaults.");
            _audioConfig = new AudioConfig();
        }

        IsMusicEnabled = _audioConfig.MusicOn;
        IsSfxEnabled = _audioConfig.SfxOn;

        _musicPlayer = new AudioStreamPlayer();
        _musicPlayer.Name = "MusicPlayer";
        _musicPlayer.Stream = MusicStream;
        _musicPlayer.VolumeDb = ToDb(_audioConfig.MusicVolume);
        AddChild(_musicPlayer);

        _sfxPlayer = new AudioStreamPlayer();
        _sfxPlayer.Name = "SfxPlayer";
        _sfxPlayer.VolumeDb = ToDb(_audioConfig.SfxVolume);
        AddChild(_sfxPlayer);

        LoadPreferences();
        ResolveReferences();
        ConnectSignals();
        ApplyMusicState();
    }

    private void ResolveReferences()
    {
        Node sceneRoot = GetTree().CurrentScene;
        if (sceneRoot == null && GetTree().Root.GetChildCount() > 0)
        {
            sceneRoot = GetTree().Root.GetChild(0);
        }

        _inputManager = sceneRoot?.FindChild("InputManager", true, false) as InputManager;
        _gameManager = sceneRoot?.FindChild("GameManager", true, false) as GameManager ?? GameManager.Instance;
    }

    private void ConnectSignals()
    {
        if (_inputManager != null)
        {
            _inputManager.Connect(nameof(InputManager.StrikeInitiatedEventHandler), Callable.From<Vector2>(OnStrikeInitiated));
        }

        if (_gameManager != null)
        {
            _gameManager.Connect(nameof(GameManager.PaddleBouncedEventHandler), Callable.From<bool>(OnPaddleBounced));
            _gameManager.Connect(nameof(GameManager.BallMissRegisteredEventHandler), Callable.From<bool>(OnBallMissed));
            _gameManager.Connect(nameof(GameManager.PointScoredEventHandler), Callable.From<bool>(OnPointScored));
        }
    }

    private void OnStrikeInitiated(Vector2 velocity)
    {
        PlaySfx(StrikeSfx);
    }

    private void OnPaddleBounced(bool playerPaddle)
    {
        PlaySfx(BounceSfx);
    }

    private void OnBallMissed(bool missedByPlayer)
    {
        PlaySfx(MissSfx);
    }

    private void OnPointScored(bool playerScored)
    {
        PlaySfx(ScoreSfx);
    }

    private void PlaySfx(AudioStream stream)
    {
        if (!IsSfxEnabled || _sfxPlayer == null || stream == null)
        {
            return;
        }

        _sfxPlayer.Stream = stream;
        _sfxPlayer.Play();
    }

    public void SetMusicEnabled(bool enabled)
    {
        IsMusicEnabled = enabled;
        if (_audioConfig != null)
        {
            _audioConfig.MusicOn = enabled;
        }

        ApplyMusicState();
        SavePreferences();
    }

    public void SetSfxEnabled(bool enabled)
    {
        IsSfxEnabled = enabled;
        if (_audioConfig != null)
        {
            _audioConfig.SfxOn = enabled;
        }

        SavePreferences();
    }

    public void SetMusicVolume(float linearVolume)
    {
        float clamped = Mathf.Clamp(linearVolume, 0f, 1f);
        if (_audioConfig != null)
        {
            _audioConfig.MusicVolume = clamped;
        }
        if (_musicPlayer != null)
        {
            _musicPlayer.VolumeDb = ToDb(clamped);
        }

        SavePreferences();
    }

    public void SetSfxVolume(float linearVolume)
    {
        float clamped = Mathf.Clamp(linearVolume, 0f, 1f);
        if (_audioConfig != null)
        {
            _audioConfig.SfxVolume = clamped;
        }
        if (_sfxPlayer != null)
        {
            _sfxPlayer.VolumeDb = ToDb(clamped);
        }

        SavePreferences();
    }

    private void ApplyMusicState()
    {
        if (_musicPlayer == null)
        {
            return;
        }

        if (!IsMusicEnabled)
        {
            _musicPlayer.Stop();
            return;
        }

        if (MusicStream != null && _musicPlayer.Stream != MusicStream)
        {
            _musicPlayer.Stream = MusicStream;
        }

        if (_musicPlayer.Stream != null && !_musicPlayer.Playing)
        {
            _musicPlayer.Play();
        }
    }

    private void LoadPreferences()
    {
        var config = new ConfigFile();
        Error err = config.Load(SettingsPath);
        if (err != Error.Ok)
        {
            return;
        }

        IsMusicEnabled = (bool)config.GetValue(SettingsSection, MusicOnKey, IsMusicEnabled);
        IsSfxEnabled = (bool)config.GetValue(SettingsSection, SfxOnKey, IsSfxEnabled);

        float musicVolume = (float)config.GetValue(SettingsSection, MusicVolumeKey, _audioConfig.MusicVolume);
        float sfxVolume = (float)config.GetValue(SettingsSection, SfxVolumeKey, _audioConfig.SfxVolume);

        _audioConfig.MusicOn = IsMusicEnabled;
        _audioConfig.SfxOn = IsSfxEnabled;
        _audioConfig.MusicVolume = musicVolume;
        _audioConfig.SfxVolume = sfxVolume;

        _musicPlayer.VolumeDb = ToDb(musicVolume);
        _sfxPlayer.VolumeDb = ToDb(sfxVolume);
    }

    private void SavePreferences()
    {
        if (_audioConfig == null)
        {
            return;
        }

        var config = new ConfigFile();
        config.SetValue(SettingsSection, MusicOnKey, IsMusicEnabled);
        config.SetValue(SettingsSection, SfxOnKey, IsSfxEnabled);
        config.SetValue(SettingsSection, MusicVolumeKey, _audioConfig.MusicVolume);
        config.SetValue(SettingsSection, SfxVolumeKey, _audioConfig.SfxVolume);
        config.Save(SettingsPath);
    }

    private static float ToDb(float linear)
    {
        return linear <= 0f ? -80f : Mathf.LinearToDb(linear);
    }
}
