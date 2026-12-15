using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using AirHockeyPro.Settings;

namespace AirHockeyPro.Audio;

/// <summary>Every sound effect of the game.</summary>
public enum SoundCue
{
    /// <summary>A mallet hits the puck.</summary>
    MalletHit,

    /// <summary>The puck hits a wall.</summary>
    WallHit,

    /// <summary>A point starts.</summary>
    Serve,

    /// <summary>The puck drops into a goal.</summary>
    Goal,

    /// <summary>Possession foul: the puck changes sides.</summary>
    Foul,

    /// <summary>A boost meter is full.</summary>
    BoostReady,

    /// <summary>A boosted shot.</summary>
    BoostShot,

    /// <summary>A set is won.</summary>
    SetWon,

    /// <summary>The match is won.</summary>
    MatchWon,

    /// <summary>Menu selection moved or value changed.</summary>
    MenuMove,

    /// <summary>Menu item activated.</summary>
    MenuConfirm,

    /// <summary>Going back, or a disabled item.</summary>
    MenuBack,
}

/// <summary>
/// Plays the synthesized sound effects. Master volume goes to MonoGame's global
/// <c>SoundEffect.MasterVolume</c> (shared with the music); the effects volume is applied per sound.
/// </summary>
public sealed class AudioService : IDisposable
{
    private readonly Dictionary<SoundCue, SoundEffect> _effects = new();
    private float _sfxVolume = 1f;

    /// <summary>Synthesizes every effect. On machines without audio, the service stays silent.</summary>
    public AudioService()
    {
        try
        {
            Add(SoundCue.MalletHit, ToneGenerator.Generate(880f, 620f, 0.045f, Waveform.Triangle, 0.5f));
            Add(SoundCue.WallHit, ToneGenerator.Generate(330f, 280f, 0.04f, Waveform.Triangle, 0.4f));
            Add(SoundCue.Serve, ToneGenerator.Generate(330f, 390f, 0.05f, Waveform.Triangle, 0.35f));
            Add(SoundCue.Goal, ToneGenerator.Generate(220f, 90f, 0.3f));
            Add(SoundCue.Foul, ToneGenerator.Generate(180f, 170f, 0.35f, Waveform.Square, 0.18f));
            Add(SoundCue.BoostReady, ToneGenerator.Generate(660f, 1320f, 0.15f, Waveform.Triangle, 0.3f));
            Add(SoundCue.BoostShot, ToneGenerator.Generate(220f, 880f, 0.18f));
            Add(SoundCue.SetWon, ToneGenerator.Generate(523f, 1046f, 0.35f));
            Add(SoundCue.MatchWon, ToneGenerator.Generate(392f, 1175f, 0.6f));
            Add(SoundCue.MenuMove, ToneGenerator.Generate(520f, 520f, 0.03f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuConfirm, ToneGenerator.Generate(660f, 990f, 0.09f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuBack, ToneGenerator.Generate(440f, 300f, 0.08f, Waveform.Triangle, 0.35f));
        }
        catch (Exception)
        {
            // No audio device (e.g. OpenAL missing): run silently instead of crashing.
            Dispose();
        }
    }

    /// <summary>Applies the volumes chosen in the options.</summary>
    /// <param name="settings">Current settings.</param>
    public void ApplySettings(GameSettings settings)
    {
        if (_effects.Count == 0)
        {
            return;
        }

        SoundEffect.MasterVolume = settings.MasterVolume / (float)GameSettings.MaxVolume;
        _sfxVolume = settings.SfxVolume / (float)GameSettings.MaxVolume;
    }

    /// <summary>Plays an effect.</summary>
    /// <param name="cue">Which effect.</param>
    /// <param name="pitch">-1 (one octave down) to 1 (one octave up).</param>
    /// <param name="pan">-1 (left speaker) to 1 (right speaker).</param>
    public void Play(SoundCue cue, float pitch = 0f, float pan = 0f)
    {
        if (_sfxVolume <= 0f || !_effects.TryGetValue(cue, out var effect))
        {
            return;
        }

        effect.Play(_sfxVolume, Math.Clamp(pitch, -1f, 1f), Math.Clamp(pan, -1f, 1f));
    }

    /// <summary>Releases the sound buffers.</summary>
    public void Dispose()
    {
        foreach (var effect in _effects.Values)
        {
            effect.Dispose();
        }

        _effects.Clear();
    }

    /// <summary>Wraps PCM bytes into a MonoGame sound.</summary>
    private void Add(SoundCue cue, byte[] pcm) =>
        _effects[cue] = new SoundEffect(pcm, ToneGenerator.SampleRate, AudioChannels.Mono);
}
