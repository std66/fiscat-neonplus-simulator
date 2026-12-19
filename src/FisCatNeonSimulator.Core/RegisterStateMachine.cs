namespace FisCatNeonSimulator.Core;

public sealed class RegisterStateMachine
{
    public const int DisplayColumns = 16;
    public const int DisplayRows = 4;

    private static readonly IReadOnlyList<RegisterDisplayLine> PoweredOffDisplay =
        Array.AsReadOnly(Enumerable
            .Repeat(new RegisterDisplayLine(new string(' ', DisplayColumns), false), DisplayRows)
            .ToArray());

    private readonly MenuDialog _startupMenu = new(
        new[] { "Napnyitás", "P mód", "S mód", "Infó", "Újraindítás" },
        DisplayRows);

    public RegisterState State { get; private set; } = RegisterState.PoweredOff;

    public int SelectedMenuItemIndex => _startupMenu.SelectedItemIndex;

    public IReadOnlyList<RegisterDisplayLine> DisplayLines =>
        State == RegisterState.PoweredOff
            ? PoweredOffDisplay
            : _startupMenu.VisibleItems
                .Select(item => new RegisterDisplayLine(
                    FormatLine(item.Text),
                    item.IsSelected))
                .ToArray();

    public void HoldPowerKey()
    {
        State = State == RegisterState.PoweredOff
            ? RegisterState.StartupMenu
            : RegisterState.PoweredOff;
        _startupMenu.ResetSelection();
    }

    public void MoveSelectionUp()
    {
        if (State == RegisterState.StartupMenu)
        {
            _startupMenu.MoveSelectionUp();
        }
    }

    public void MoveSelectionDown()
    {
        if (State == RegisterState.StartupMenu)
        {
            _startupMenu.MoveSelectionDown();
        }
    }

    private static string FormatLine(string text)
    {
        return text.PadRight(DisplayColumns);
    }
}
