using FisCatNeonSimulator.Core;

namespace FisCatNeonSimulator.Tests;

public class RegisterStateMachineTests
{
    [Fact]
    public void StartsPoweredOffWithAnEmptyFourLineDisplay()
    {
        var stateMachine = new RegisterStateMachine();

        Assert.Equal(RegisterState.PoweredOff, stateMachine.State);
        Assert.Equal(RegisterStateMachine.DisplayRows, stateMachine.DisplayLines.Count);
        Assert.All(stateMachine.DisplayLines, line =>
        {
            Assert.Equal(RegisterStateMachine.DisplayColumns, line.Text.Length);
            Assert.All(line.Text, character => Assert.Equal(' ', character));
            Assert.False(line.IsSelected);
        });
    }

    [Fact]
    public void HoldingPowerKeyOpensStartupMenuWithNapnyitasSelected()
    {
        var stateMachine = new RegisterStateMachine();

        stateMachine.HoldPowerKey();

        Assert.Equal(RegisterState.StartupMenu, stateMachine.State);
        Assert.Equal(
            new[] { "Napnyitás", "P mód", "S mód", "Infó" }
                .Select(text => text.PadRight(RegisterStateMachine.DisplayColumns)),
            stateMachine.DisplayLines.Select(line => line.Text));
        Assert.True(stateMachine.DisplayLines[0].IsSelected);
        Assert.All(stateMachine.DisplayLines.Skip(1), line => Assert.False(line.IsSelected));
    }

    [Fact]
    public void HoldingPowerKeyAgainReturnsToPoweredOffState()
    {
        var stateMachine = new RegisterStateMachine();
        stateMachine.HoldPowerKey();

        stateMachine.HoldPowerKey();

        Assert.Equal(RegisterState.PoweredOff, stateMachine.State);
        Assert.All(stateMachine.DisplayLines, line => Assert.False(line.IsSelected));
    }

    [Fact]
    public void MenuSelectionMovesUpAndDownWithoutWrapping()
    {
        var stateMachine = new RegisterStateMachine();
        stateMachine.HoldPowerKey();

        stateMachine.MoveSelectionUp();
        Assert.Equal(0, stateMachine.SelectedMenuItemIndex);

        stateMachine.MoveSelectionDown();
        Assert.Equal(1, stateMachine.SelectedMenuItemIndex);
        Assert.True(stateMachine.DisplayLines[1].IsSelected);
        Assert.False(stateMachine.DisplayLines[0].IsSelected);

        stateMachine.MoveSelectionUp();
        Assert.Equal(0, stateMachine.SelectedMenuItemIndex);
        Assert.True(stateMachine.DisplayLines[0].IsSelected);
    }

    [Fact]
    public void MenuSelectionStopsAtLastItem()
    {
        var stateMachine = new RegisterStateMachine();
        stateMachine.HoldPowerKey();

        for (var index = 0; index < RegisterStateMachine.DisplayRows + 1; index++)
        {
            stateMachine.MoveSelectionDown();
        }

        Assert.Equal(4, stateMachine.SelectedMenuItemIndex);
        Assert.True(stateMachine.DisplayLines[^1].IsSelected);
    }

    [Fact]
    public void MovingToLastMenuItemScrollsDisplayDownByOneLine()
    {
        var stateMachine = new RegisterStateMachine();
        stateMachine.HoldPowerKey();

        for (var index = 0; index < 4; index++)
        {
            stateMachine.MoveSelectionDown();
        }

        Assert.Equal(
            new[] { "P mód", "S mód", "Infó", "Újraindítás" }
                .Select(text => text.PadRight(RegisterStateMachine.DisplayColumns)),
            stateMachine.DisplayLines.Select(line => line.Text));
        Assert.True(stateMachine.DisplayLines[^1].IsSelected);
    }

    [Fact]
    public void MovingUpFromLastMenuItemScrollsDisplayBack()
    {
        var stateMachine = new RegisterStateMachine();
        stateMachine.HoldPowerKey();

        for (var index = 0; index < 4; index++)
        {
            stateMachine.MoveSelectionDown();
        }

        for (var index = 0; index < 4; index++)
        {
            stateMachine.MoveSelectionUp();
        }

        Assert.Equal(
            new[] { "Napnyitás", "P mód", "S mód", "Infó" }
                .Select(text => text.PadRight(RegisterStateMachine.DisplayColumns)),
            stateMachine.DisplayLines.Select(line => line.Text));
        Assert.True(stateMachine.DisplayLines[0].IsSelected);
    }

    [Fact]
    public void MenuSelectionDoesNotChangeWhilePoweredOff()
    {
        var stateMachine = new RegisterStateMachine();

        stateMachine.MoveSelectionDown();
        stateMachine.MoveSelectionUp();

        Assert.Equal(RegisterState.PoweredOff, stateMachine.State);
        Assert.Equal(0, stateMachine.SelectedMenuItemIndex);
    }
}
