using System;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Controllers;
using AirHockeyPro.Rendering;
using AirHockeyPro.Settings;
using Microsoft.Xna.Framework.Input;
using NVector2 = System.Numerics.Vector2;

namespace AirHockeyPro.Input;

/// <summary>Creates the controller that matches the player's chosen <see cref="ControlScheme"/>.</summary>
public static class MalletControllerFactory
{
    /// <summary>Returns a controller for a scheme.</summary>
    /// <param name="scheme">Chosen device.</param>
    /// <param name="input">Shared input snapshot.</param>
    public static IMalletController Create(ControlScheme scheme, InputState input) => scheme switch
    {
        ControlScheme.Keyboard => new KeyboardMalletController(input),
        ControlScheme.Gamepad => new GamePadMalletController(input),
        ControlScheme.Touch => new TouchMalletController(input),
        _ => new MouseMalletController(input),
    };
}

/// <summary>
/// The mallet chases the cursor, still limited by the mallet's max speed (no teleporting).
/// Moving the mouse quickly through the puck is a strong shot; a left click arms the boost.
/// </summary>
public sealed class MouseMalletController : IMalletController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public MouseMalletController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public MalletCommand GetCommand(IMatchView match, Side side, float deltaSeconds) =>
        MalletCommand.MoveTo(TableLayout.ToTable(_input.MousePosition)) with { UseBoost = _input.LeftClicked };
}

/// <summary>The mallet follows a finger, a little ahead of it; the boost is a button (see <see cref="TouchMallet"/>).</summary>
public sealed class TouchMalletController : IMalletController
{
    private readonly InputState _input;
    private readonly TouchMallet _mallet = new();

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public TouchMalletController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public MalletCommand GetCommand(IMatchView match, Side side, float deltaSeconds) => _mallet.Read(_input.Touches);
}

/// <summary>
/// WASD or arrow keys push the mallet in eight directions, with smooth acceleration; Space
/// arms the boost.
/// </summary>
public sealed class KeyboardMalletController : IMalletController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public KeyboardMalletController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public MalletCommand GetCommand(IMatchView match, Side side, float deltaSeconds)
    {
        var direction = NVector2.Zero;
        if (_input.IsDown(Keys.W) || _input.IsDown(Keys.Up))
        {
            direction.Y -= 1f;
        }

        if (_input.IsDown(Keys.S) || _input.IsDown(Keys.Down))
        {
            direction.Y += 1f;
        }

        if (_input.IsDown(Keys.A) || _input.IsDown(Keys.Left))
        {
            direction.X -= 1f;
        }

        if (_input.IsDown(Keys.D) || _input.IsDown(Keys.Right))
        {
            direction.X += 1f;
        }

        // Diagonals would otherwise be ~41% faster than straight moves.
        var command = direction == NVector2.Zero ? MalletCommand.Idle : MalletCommand.Move(NVector2.Normalize(direction));
        return command with { UseBoost = _input.Pressed(Keys.Space) };
    }
}

/// <summary>
/// The left stick moves the mallet proportionally to how far it is pushed; the D-pad at full
/// speed; A or X arms the boost.
/// </summary>
public sealed class GamePadMalletController : IMalletController
{
    private const float DeadZone = 0.2f;
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public GamePadMalletController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public MalletCommand GetCommand(IMatchView match, Side side, float deltaSeconds) =>
        Movement() with { UseBoost = _input.Pressed(Buttons.A) || _input.Pressed(Buttons.X) };

    /// <summary>Mallet movement from the D-pad or the left stick.</summary>
    private MalletCommand Movement()
    {
        var dpad = NVector2.Zero;
        if (_input.IsDown(Buttons.DPadUp))
        {
            dpad.Y -= 1f;
        }

        if (_input.IsDown(Buttons.DPadDown))
        {
            dpad.Y += 1f;
        }

        if (_input.IsDown(Buttons.DPadLeft))
        {
            dpad.X -= 1f;
        }

        if (_input.IsDown(Buttons.DPadRight))
        {
            dpad.X += 1f;
        }

        if (dpad != NVector2.Zero)
        {
            return MalletCommand.Move(NVector2.Normalize(dpad));
        }

        // Stick Y is positive when pushed up; screen Y grows downward.
        var thumb = _input.Pad.ThumbSticks.Left;
        var stick = new NVector2(thumb.X, -thumb.Y);
        var length = stick.Length();
        if (length < DeadZone)
        {
            return MalletCommand.Idle;
        }

        // Rescale so movement starts smoothly right after the dead zone.
        var magnitude = MathF.Min(1f, (length - DeadZone) / (1f - DeadZone));
        return MalletCommand.Move(stick / length * magnitude);
    }
}
