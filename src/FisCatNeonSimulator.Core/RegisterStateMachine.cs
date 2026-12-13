namespace FisCatNeonSimulator.Core;

public sealed class RegisterStateMachine
{
    public const int DisplayColumns = 16;
    public const int DisplayRows = 4;

    private static readonly IReadOnlyList<RegisterDisplayLine> PoweredOffDisplay =
        Array.AsReadOnly(Enumerable
            .Repeat(new RegisterDisplayLine(new string(' ', DisplayColumns), false), DisplayRows)
            .ToArray());

    private static readonly IReadOnlyList<string> StartupMenuItems =
        Array.AsReadOnly(new[]
        {
            FormatLine("Napnyitás"),
            FormatLine("P mód"),
            FormatLine("Infó"),
            FormatLine("Újraindítás")
        });

    public RegisterState State { get; private set; } = RegisterState.PoweredOff;

    public int SelectedMenuItemIndex { get; private set; }

    public IReadOnlyList<RegisterDisplayLine> DisplayLines =>
        State == RegisterState.PoweredOff
            ? PoweredOffDisplay
            : StartupMenuItems
                .Select((text, index) => new RegisterDisplayLine(
                    text,
                    index == SelectedMenuItemIndex))
                .ToArray();

    public void HoldPowerKey()
    {
        State = State == RegisterState.PoweredOff
            ? RegisterState.StartupMenu
            : RegisterState.PoweredOff;
        SelectedMenuItemIndex = 0;
    }

    public void MoveSelectionUp()
    {
        if (State == RegisterState.StartupMenu && SelectedMenuItemIndex > 0)
        {
            SelectedMenuItemIndex--;
        }
    }

    public void MoveSelectionDown()
    {
        if (State == RegisterState.StartupMenu &&
            SelectedMenuItemIndex < StartupMenuItems.Count - 1)
        {
            SelectedMenuItemIndex++;
        }
    }

    private static string FormatLine(string text)
    {
        return text.PadRight(DisplayColumns);
    }
}
