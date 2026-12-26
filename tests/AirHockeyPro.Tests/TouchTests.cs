using System.Linq;
using AirHockeyPro.Core;
using AirHockeyPro.Input;
using AirHockeyPro.Rendering;
using Microsoft.Xna.Framework;
using Xunit;

namespace AirHockeyPro.Tests;

public class TouchMalletTests
{
    private static readonly Vector2 OnTable = new(300f, 400f);

    private readonly TouchMallet _mallet = new();

    private MalletCommand Read(params (int Id, bool Started, Vector2 Position)[] touches) =>
        _mallet.Read(touches.Select(t => new TouchPoint(t.Id, t.Started, t.Position)).ToArray());

    [Fact]
    public void The_mallet_goes_ahead_of_the_finger_without_using_the_boost()
    {
        var command = Read((1, true, OnTable));

        Assert.Equal(MalletCommandMode.Target, command.Mode);
        Assert.Equal(TableLayout.ToTable(OnTable + TouchLayout.MalletOffset), command.Value);
        Assert.False(command.UseBoost);
    }

    [Fact]
    public void A_second_finger_boosts_while_the_first_keeps_dragging()
    {
        Read((1, true, OnTable));

        var command = Read((1, false, OnTable), (2, true, TouchLayout.Boost));

        Assert.True(command.UseBoost);
        Assert.Equal(TableLayout.ToTable(OnTable + TouchLayout.MalletOffset), command.Value);
        Assert.False(Read((1, false, OnTable), (2, false, TouchLayout.Boost)).UseBoost);
    }

    [Fact]
    public void Fingers_that_start_on_a_button_never_drag()
    {
        Read((1, true, TouchLayout.Pause), (2, true, TouchLayout.Boost));

        Assert.Equal(MalletCommandMode.Idle, Read((1, false, OnTable), (2, false, OnTable)).Mode);
    }

    [Fact]
    public void Another_finger_takes_over_after_the_first_leaves()
    {
        var other = new Vector2(500f, 200f);
        Read((1, true, OnTable));
        Assert.Equal(TableLayout.ToTable(OnTable + TouchLayout.MalletOffset), Read((1, false, OnTable), (2, true, other)).Value);
        Assert.Equal(MalletCommandMode.Idle, Read().Mode);

        Assert.Equal(TableLayout.ToTable(other + TouchLayout.MalletOffset), Read((3, true, other)).Value);
    }

    [Fact]
    public void A_finger_on_the_left_edge_still_reaches_the_goal()
    {
        Assert.Equal(0f, Read((1, true, new Vector2(0f, 400f))).Value.X);
    }
}

public class TouchMenuButtonTests
{
    /// <summary>The widest menus (the career) go from here to 1280 minus here.</summary>
    private const float RowsStart = 210f;

    [Theory]
    [InlineData(0f, -60f, MenuButton.Up)]
    [InlineData(20f, 60f, MenuButton.Down)]
    [InlineData(-90f, 10f, MenuButton.Left)]
    [InlineData(40f, -30f, MenuButton.Right)]
    public void The_side_of_the_pad_gives_the_direction(float x, float y, MenuButton expected) =>
        Assert.Equal(expected, TouchLayout.MenuButtonAt(TouchLayout.MenuPad + new Vector2(x, y)));

    [Fact]
    public void The_middle_of_the_pad_and_the_rows_are_not_buttons()
    {
        Assert.Null(TouchLayout.MenuButtonAt(TouchLayout.MenuPad));
        for (var y = 0f; y < 720f; y += 4f)
        {
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(RowsStart, y)));
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(1280f - RowsStart, y)));
        }
    }

    [Fact]
    public void A_button_counts_once_per_press()
    {
        Assert.Equal(MenuButton.Confirm, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuConfirm) }));
        Assert.Equal(MenuButton.Back, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuBack) }));
        Assert.Null(TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, false, TouchLayout.MenuConfirm) }));
    }

    [Fact]
    public void Lowered_buttons_are_pressed_where_they_are_drawn()
    {
        var lowered = new[] { new TouchPoint(1, true, TouchLayout.MenuPad + new Vector2(0f, 60f + TouchLayout.LowMenuShift)) };

        Assert.Equal(MenuButton.Down, TouchLayout.PressedMenuButton(lowered, TouchLayout.LowMenuShift));
        Assert.True(TouchLayout.MenuPad.Y + TouchLayout.LowMenuShift + TouchLayout.MenuPadRadius <= 720f);
        Assert.True(TouchLayout.MenuConfirm.Y + TouchLayout.LowMenuShift + TouchLayout.MenuConfirmRadius <= 720f);
    }
}
