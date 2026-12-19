using System.Globalization;

namespace FisCatNeonSimulator.Core;

public static class DayOpeningReceiptGenerator
{
    public const int MaximumLineLength = 32;

    public static ReceiptSnapshot Generate(
        DayOpeningDraft draft,
        DateTimeOffset openedAt)
    {
        ArgumentNullException.ThrowIfNull(draft);

        var lines = new List<string>
        {
            CenterLine("MOZGÓBOLT TESZT KFT."),
            CenterLine("1142, BUDAPEST FUTRINKA UTCA 2"),
            CenterLine("MOZGÓBOLT TESZT KFT."),
            CenterLine(", MOZGÓBOLT"),
            CenterLine("ADÓSZÁM:44444444-5-13"),
            string.Empty,
            CenterLine("-----NEM ADÓÜGYI BIZONYLAT-----"),
            string.Empty,
            new string('*', MaximumLineLength),
            CenterLine("NAPNYITÁS"),
            new string('*', MaximumLineLength),
            AlignColumns("ÜZEMMÓD:", "FORINT")
        };

        foreach (var currency in new[] { Currency.Huf, Currency.Eur })
        {
            var total = draft.GetTotal(currency);
            if (total <= 0m)
            {
                continue;
            }

            var amount = FormatAmount(currency, total);
            lines.Add(AlignColumns("KÉSZPÉNZ:", amount));
        }

        lines.Add(string.Empty);
        var dateText = DateOnly.FromDateTime(openedAt.DateTime)
            .ToString("yyyy.MM.dd.", CultureInfo.InvariantCulture);
        var timeText = openedAt.ToString("HH:mm", CultureInfo.InvariantCulture);
        lines.Add(AlignColumns(dateText, timeText));
        lines.Add(string.Empty);
        var simulatedCode = draft.Id.ToString("N")[..8].ToUpperInvariant();
        lines.Add(CenterLine($"NAV ELLENŐRZŐ KÓD:{simulatedCode}"));
        lines.Add(CenterLine("-----NEM ADÓÜGYI BIZONYLAT-----"));

        return new ReceiptSnapshot(lines);
    }

    private static string CenterLine(string text)
    {
        if (text.Length > MaximumLineLength)
        {
            throw new ArgumentException("A középre igazított bizonylatsor nem fér el.", nameof(text));
        }

        var leftPadding = (MaximumLineLength - text.Length) / 2;
        return text.PadLeft(leftPadding + text.Length).PadRight(MaximumLineLength);
    }

    private static string AlignColumns(string left, string right)
    {
        if (left.Length + right.Length > MaximumLineLength)
        {
            throw new ArgumentException("A bizonylatsor oszlopai nem férnek el egy sorban.");
        }

        return left.PadRight(MaximumLineLength - right.Length) + right;
    }

    private static string FormatAmount(Currency currency, decimal amount)
    {
        return currency switch
        {
            Currency.Huf => $"{FormatGrouped(amount, 0)}FT",
            Currency.Eur => $"{FormatGrouped(amount, 2)}EUR",
            _ => throw new ArgumentOutOfRangeException(nameof(currency))
        };
    }

    private static string FormatGrouped(decimal amount, int decimalPlaces)
    {
        var pattern = decimalPlaces == 0 ? "#,##0" : "#,##0.00";
        return amount.ToString(pattern, CultureInfo.InvariantCulture)
            .Replace(',', ' ')
            .Replace('.', ',');
    }

}
