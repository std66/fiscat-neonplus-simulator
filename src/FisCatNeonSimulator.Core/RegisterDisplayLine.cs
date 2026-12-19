namespace FisCatNeonSimulator.Core;

public sealed record RegisterDisplayLine(
    string Text,
    bool IsSelected,
    int? SelectionStart = null,
    int SelectionLength = 0);
