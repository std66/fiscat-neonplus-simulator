namespace FisCatNeonSimulator.Core;

public static class ReceiptHeader
{
    public const int MaximumLineLength = 32;

    public static IReadOnlyList<string> BusinessLines { get; } = Array.AsReadOnly(new[]
    {
        CenterLine("MOZGÓBOLT TESZT KFT."),
        CenterLine("1142, BUDAPEST FUTRINKA UTCA 2"),
        CenterLine("MOZGÓBOLT TESZT KFT."),
        CenterLine(", MOZGÓBOLT"),
        CenterLine("ADÓSZÁM:44444444-5-13")
    });

    private static string CenterLine(string text)
    {
        var leftPadding = (MaximumLineLength - text.Length) / 2;
        return text.PadLeft(leftPadding + text.Length).PadRight(MaximumLineLength);
    }
}
