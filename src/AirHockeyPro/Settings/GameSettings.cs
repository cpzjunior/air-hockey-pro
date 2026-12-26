using System;
using System.Collections.Generic;
using System.Linq;

namespace AirHockeyPro.Settings;

/// <summary>Input device that drives the player's mallet.</summary>
public enum ControlScheme
{
    /// <summary>WASD or arrow keys.</summary>
    Keyboard,

    /// <summary>The mallet follows the mouse (default: the most natural for air hockey).</summary>
    Mouse,

    /// <summary>Left stick or D-pad.</summary>
    Gamepad,

    /// <summary>The mallet follows a finger; the boost is a button on the screen.</summary>
    Touch,
}

/// <summary>Color scheme of the whole game. The actual colors live in <c>Rendering/Themes.cs</c>.</summary>
public enum ThemeId
{
    /// <summary>Dark blue (default).</summary>
    Midnight,

    /// <summary>Green phosphor, like an old monitor.</summary>
    RetroGreen,

    /// <summary>Purple and orange.</summary>
    Sunset,

    /// <summary>Light theme.</summary>
    Paper,
}

/// <summary>Color of the player's mallet.</summary>
public enum MalletColor
{
    /// <summary>Cyan (default).</summary>
    Cyan,

    /// <summary>Lime green.</summary>
    Lime,

    /// <summary>Gold.</summary>
    Gold,

    /// <summary>Violet.</summary>
    Violet,

    /// <summary>Orange.</summary>
    Orange,

    /// <summary>Pink.</summary>
    Pink,
}

/// <summary>
/// Player preferences persisted between sessions. Plain settable properties, because the
/// object is saved and loaded as JSON.
/// </summary>
public sealed class GameSettings
{
    /// <summary>Highest value of every volume.</summary>
    public const int MaxVolume = 100;

    /// <summary>Null until the player picks a language on first launch.</summary>
    public string? Language { get; set; }

    /// <summary>Overall volume (0-100), applied on top of music and effects.</summary>
    public int MasterVolume { get; set; } = 80;

    /// <summary>Menu music volume (0-100).</summary>
    public int MusicVolume { get; set; } = 60;

    /// <summary>Sound effects volume (0-100).</summary>
    public int SfxVolume { get; set; } = 80;

    /// <summary>Device that drives the player's mallet.</summary>
    public ControlScheme Control { get; set; } = ControlScheme.Mouse;

    /// <summary>Borderless fullscreen instead of a window.</summary>
    public bool Fullscreen { get; set; }

    /// <summary>Color scheme.</summary>
    public ThemeId Theme { get; set; } = ThemeId.Midnight;

    /// <summary>Color of the player's mallet.</summary>
    public MalletColor MalletColor { get; set; } = MalletColor.Cyan;

    /// <summary>Screen shake and puck trail. Some players find motion effects uncomfortable.</summary>
    public bool VisualEffects { get; set; } = true;

    /// <summary>Last choices made on the quick match screen.</summary>
    public QuickMatchSettings QuickMatch { get; set; } = new();

    /// <summary>Fixes values that may have been hand-edited or saved by an older version.</summary>
    /// <param name="supportedLanguages">Language codes the game knows.</param>
    public void Sanitize(IEnumerable<string> supportedLanguages)
    {
        MasterVolume = Math.Clamp(MasterVolume, 0, MaxVolume);
        MusicVolume = Math.Clamp(MusicVolume, 0, MaxVolume);
        SfxVolume = Math.Clamp(SfxVolume, 0, MaxVolume);
        Control = Enum.IsDefined(Control) ? Control : ControlScheme.Mouse;
        Theme = Enum.IsDefined(Theme) ? Theme : ThemeId.Midnight;
        MalletColor = Enum.IsDefined(MalletColor) ? MalletColor : MalletColor.Cyan;

        if (Language is not null && !supportedLanguages.Contains(Language))
        {
            Language = null;
        }

        QuickMatch ??= new QuickMatchSettings();
        QuickMatch.Sanitize();
    }
}
