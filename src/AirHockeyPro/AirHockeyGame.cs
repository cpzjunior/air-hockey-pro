using System;
using System.Globalization;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using AirHockeyPro.Audio;
using AirHockeyPro.Core.Career;
using AirHockeyPro.Input;
using AirHockeyPro.Localization;
using AirHockeyPro.Rendering;
using AirHockeyPro.Scenes;
using AirHockeyPro.Settings;

namespace AirHockeyPro;

/// <summary>
/// MonoGame entry point and composition root: creates every service once, wires them
/// together and hands control to the <see cref="SceneManager"/>.
/// </summary>
/// <remarks>
/// MonoGame calls, in order: the constructor, <see cref="LoadContent"/>, then
/// <see cref="Update"/> and <see cref="Draw"/> about 60 times per second until the game exits.
/// </remarks>
public sealed class AirHockeyGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly InputState _input = new();
    private GameServices _services = null!;
    private SceneManager _scenes = null!;
    private Renderer _renderer = null!;
    private AudioService _audio = null!;
    private MusicService _music = null!;
    private Point _windowedSize = new(GameInfo.VirtualWidth, GameInfo.VirtualHeight);
    private bool _applyingGraphicsChanges;

    /// <summary>Configures the window and the game loop. No graphics resources exist yet.</summary>
    public AirHockeyGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = GameInfo.VirtualWidth,
            PreferredBackBufferHeight = GameInfo.VirtualHeight,
            SynchronizeWithVerticalRetrace = true,
        };

        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        // Fixed 60 Hz logic step: keeps the puck physics deterministic.
        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1d / 60d);

        Window.Title = "Air Hockey Pro";
        Window.AllowUserResizing = true;
        Window.ClientSizeChanged += OnClientSizeChanged;
        Window.TextInput += (_, e) => _input.EnqueueTypedCharacter(e.Character);
    }

    /// <summary>Switches between a window and borderless fullscreen.</summary>
    /// <param name="fullscreen">True for fullscreen.</param>
    public void SetFullscreen(bool fullscreen)
    {
        if (_graphics.IsFullScreen == fullscreen)
        {
            return;
        }

        _applyingGraphicsChanges = true;

        if (fullscreen)
        {
            _windowedSize = new Point(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
            var displayMode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            _graphics.PreferredBackBufferWidth = displayMode.Width;
            _graphics.PreferredBackBufferHeight = displayMode.Height;
        }
        else
        {
            _graphics.PreferredBackBufferWidth = _windowedSize.X;
            _graphics.PreferredBackBufferHeight = _windowedSize.Y;
        }

        // Borderless fullscreen: no video mode switch, quick alt-tab.
        _graphics.HardwareModeSwitch = false;
        _graphics.IsFullScreen = fullscreen;
        _graphics.ApplyChanges();

        _applyingGraphicsChanges = false;
    }

    /// <summary>Loads settings, translations, sounds and fonts, then shows the first scene.</summary>
    protected override void LoadContent()
    {
        var settingsStore = new JsonFileStore<GameSettings>(
            JsonFileStore<GameSettings>.PathInAppData("settings.json"),
            settings => settings.Sanitize(LanguageCatalog.Codes));
        var settings = settingsStore.Load();

        var careerStore = new JsonFileStore<CareerProgress>(JsonFileStore<CareerProgress>.PathInAppData("career.json"));
        var career = careerStore.Load();

        var initialLanguage = settings.Language ?? LanguageCatalog.FromCulture(CultureInfo.CurrentUICulture).Code;
        var localizer = Localizer.Load(
            code => TitleContainer.OpenStream(Path.Combine(Content.RootDirectory, "Lang", $"{code}.json")),
            initialLanguage);

        _audio = new AudioService();
        _audio.ApplySettings(settings);
        _music = new MusicService();
        _music.ApplySettings(settings);

        _renderer = new Renderer(GraphicsDevice, Content, GameInfo.VirtualWidth, GameInfo.VirtualHeight, ThemeCatalog.Get(settings.Theme));
        _scenes = new SceneManager();
        _services = new GameServices(this, settings, settingsStore, career, careerStore, localizer, _audio, _music, _renderer, _input, _scenes);

        if (settings.Fullscreen)
        {
            SetFullscreen(true);
        }

        // First launch (no saved language) starts on the language screen.
        _scenes.Switch(settings.Language is null
            ? new LanguageSelectScene(_services)
            : new MainMenuScene(_services));
    }

    /// <summary>Releases what LoadContent created.</summary>
    protected override void UnloadContent()
    {
        _renderer.Dispose();
        _music.Dispose();
        _audio.Dispose();
        base.UnloadContent();
    }

    /// <summary>One logic step: read input, update the scene and the music.</summary>
    /// <param name="gameTime">Time since the previous update.</param>
    protected override void Update(GameTime gameTime)
    {
        var deltaSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _input.Update(IsActive, _renderer.ScreenToVirtual);

        if (_input.FullscreenToggle)
        {
            _services.SetFullscreen(!_services.Settings.Fullscreen);
        }

        _scenes.Update(deltaSeconds);
        _music.Update(deltaSeconds, _scenes.Current?.PlaysMenuMusic ?? true);
        base.Update(gameTime);
    }

    /// <summary>Draws the current scene.</summary>
    /// <param name="gameTime">Time since the previous draw.</param>
    protected override void Draw(GameTime gameTime)
    {
        _renderer.BeginFrame();
        _scenes.Draw(_renderer);
        _renderer.EndFrame();
        base.Draw(gameTime);
    }

    /// <summary>Keeps the back buffer the same size as the window when the player resizes it.</summary>
    private void OnClientSizeChanged(object? sender, EventArgs e)
    {
        if (_applyingGraphicsChanges || _graphics.IsFullScreen)
        {
            return;
        }

        var bounds = Window.ClientBounds;
        if (bounds.Width <= 0 || bounds.Height <= 0
            || (bounds.Width == _graphics.PreferredBackBufferWidth && bounds.Height == _graphics.PreferredBackBufferHeight))
        {
            return;
        }

        _applyingGraphicsChanges = true;
        _graphics.PreferredBackBufferWidth = bounds.Width;
        _graphics.PreferredBackBufferHeight = bounds.Height;
        _graphics.ApplyChanges();
        _applyingGraphicsChanges = false;
    }
}
