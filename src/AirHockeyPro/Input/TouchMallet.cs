using System.Collections.Generic;
using Microsoft.Xna.Framework;
using AirHockeyPro.Core;
using AirHockeyPro.Rendering;

namespace AirHockeyPro.Input;

/// <summary>A finger on the screen.</summary>
/// <param name="Id">Stays the same while the finger is down.</param>
/// <param name="Started">True only on the frame the finger goes down.</param>
/// <param name="Position">Position on the virtual screen (1280x720).</param>
public readonly record struct TouchPoint(int Id, bool Started, Vector2 Position);

/// <summary>
/// Turns fingers into mallet commands. The first finger outside the buttons drags the mallet;
/// the boost needs its own button, because with a "tap to boost" every new drag would spend it.
/// Apart from the devices, so it can be unit tested.
/// </summary>
public sealed class TouchMallet
{
    private int? _draggingId;

    /// <summary>Reads the fingers of one frame.</summary>
    /// <param name="touches">Fingers currently on the screen.</param>
    public MalletCommand Read(IReadOnlyList<TouchPoint> touches)
    {
        var boost = false;
        foreach (var touch in touches)
        {
            if (!touch.Started)
            {
                continue;
            }

            if (TouchLayout.IsOnBoost(touch.Position))
            {
                boost = true;
            }
            else if (!TouchLayout.IsOnPause(touch.Position) && !IsDown(_draggingId, touches))
            {
                _draggingId = touch.Id;
            }
        }

        var command = MalletCommand.Idle;
        foreach (var touch in touches)
        {
            if (touch.Id == _draggingId)
            {
                command = MalletCommand.MoveTo(TableLayout.ToTable(touch.Position + TouchLayout.MalletOffset));
            }
        }

        return command with { UseBoost = boost };
    }

    /// <summary>True if a finger is still on the screen.</summary>
    private static bool IsDown(int? id, IReadOnlyList<TouchPoint> touches)
    {
        foreach (var touch in touches)
        {
            if (touch.Id == id && !touch.Started)
            {
                return true;
            }
        }

        return false;
    }
}
