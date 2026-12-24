using System.Globalization;

namespace FisCatNeonSimulator.Core;

public static class SaleReceiptGenerator
{
    public static ReceiptSnapshot GenerateOpen(IReadOnlyList<SaleItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var lines = GenerateOpenLines(items);
        return new ReceiptSnapshot(lines);
    }

    public static ReceiptSnapshot AppendOpenItem(ReceiptSnapshot receipt, SaleItem item)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(item);

        var lines = receipt.Lines.Concat(FormatItemLines(item)).ToArray();
        return new ReceiptSnapshot(lines);
    }

    public static ReceiptSnapshot ReplaceLastOpenItem(
        ReceiptSnapshot receipt,
        SaleItem previousItem,
        SaleItem item)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(previousItem);
        ArgumentNullException.ThrowIfNull(item);

        var previousLineCount = previousItem.IsQuantityExplicit ? 2 : 1;
        if (receipt.Lines.Count < previousLineCount)
        {
            throw new ArgumentException("A bizonylat nem tartalmazza a lecserélendő tételt.", nameof(receipt));
        }

        var lines = receipt.Lines
            .Take(receipt.Lines.Count - previousLineCount)
            .Concat(FormatItemLines(item))
            .ToArray();
        return new ReceiptSnapshot(lines);
    }

    public static ReceiptSnapshot AppendSubtotal(ReceiptSnapshot receipt, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(receipt);

        var lines = receipt.Lines
            .Append(AlignColumns("RÉSZ-ÖSSZESEN:", FormatAmount(amount)))
            .ToArray();
        return new ReceiptSnapshot(lines);
    }

    public static ReceiptSnapshot GenerateCompleted(SaleRecord sale, int openingNumber, string cashier)
    {
        ArgumentNullException.ThrowIfNull(sale);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(openingNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(cashier);
        if (!sale.IsCompleted)
        {
            throw new ArgumentException("A végleges bizonylathoz lezárt értékesítés szükséges.", nameof(sale));
        }

        var lines = sale.Receipt.Lines.ToList();
        lines.Add(new string('-', ReceiptHeader.MaximumLineLength));
        lines.Add(AlignColumns("ÖSSZESEN:", $"{FormatAmount(sale.Subtotal.Value)} Ft"));
        lines.Add(new string('-', ReceiptHeader.MaximumLineLength));

        if (sale.PaymentMethod == SalePaymentMethod.Cash)
        {
            var roundingAdjustment = GetCashRoundingAdjustment(sale.Subtotal.Value);
            lines.Add(AlignColumns(
                "KÉSZPÉNZ:",
                $"{FormatAmount(sale.Subtotal.Value + roundingAdjustment)} Ft"));
            if (roundingAdjustment != 0m)
            {
                var sign = roundingAdjustment > 0m ? "+" : string.Empty;
                lines.Add(AlignColumns(
                    "KEREKÍTÉS:",
                    $"{sign}{FormatAmount(roundingAdjustment)} Ft"));
            }

            lines.Add(AlignColumns("VISSZAJÁRÓ:", "0 Ft"));
        }
        else
        {
            lines.Add(AlignColumns("BANKKÁRTYA:", $"{FormatAmount(sale.Subtotal.Value)} Ft"));
        }

        lines.Add(AlignColumns("PÉNZTÁROS:", cashier));
        lines.Add(string.Empty);
        lines.Add(AlignColumns("NYUGTASZÁM:", $"{sale.Number:0000}/{openingNumber:000000}"));
        var closedAt = sale.ClosedAt!.Value;
        lines.Add(AlignColumns(
            DateOnly.FromDateTime(closedAt.DateTime).ToString("yyyy.MM.dd.", CultureInfo.InvariantCulture),
            closedAt.ToString("HH:mm", CultureInfo.InvariantCulture)));
        lines.Add(string.Empty);
        lines.Add(CenterLine($"NAV ELLENŐRZŐ KÓD: {sale.Id.ToString("N")[..5].ToUpperInvariant()}"));
        lines.Add(CenterLine("AP A00000000"));
        return new ReceiptSnapshot(lines);
    }

    public static decimal GetCashRoundingAdjustment(decimal total)
    {
        var lastDigit = (int)(total % 10m);
        return lastDigit switch
        {
            1 or 2 => -lastDigit,
            3 or 4 => 5 - lastDigit,
            6 or 7 => 5 - lastDigit,
            8 or 9 => 10 - lastDigit,
            _ => 0m
        };
    }

    private static List<string> GenerateOpenLines(IReadOnlyList<SaleItem> items)
    {
        var lines = new List<string>(ReceiptHeader.BusinessLines)
        {
            string.Empty,
            CenterLine("----------   NYUGTA   ----------")
        };
        lines.AddRange(items.SelectMany(FormatItemLines));
        return lines;
    }

    private static IReadOnlyList<string> FormatItemLines(SaleItem item)
    {
        var amount = $"{FormatAmount(item.Amount.Value)} {item.CollectorCode}00";
        var lines = new List<string>();
        if (item.IsQuantityExplicit)
        {
            lines.Add(
                $"  {item.Quantity} DB * {FormatAmount(item.UnitPrice.Value)} Ft"
                    .PadRight(ReceiptHeader.MaximumLineLength));
        }

        lines.Add(item.IsQuantityExplicit
            ? $"GYŰJTŐ {item.CollectorNumber}      {amount}"
            : AlignColumns($"GYŰJTŐ {item.CollectorNumber}", amount));
        return lines;
    }

    private static string FormatAmount(decimal amount)
    {
        return amount.ToString("#,##0", CultureInfo.InvariantCulture).Replace(',', ' ');
    }

    private static string CenterLine(string text)
    {
        if (text.Length > ReceiptHeader.MaximumLineLength)
        {
            throw new ArgumentException("A középre igazított bizonylatsor nem fér el.", nameof(text));
        }

        var leftPadding = (ReceiptHeader.MaximumLineLength - text.Length) / 2;
        return text.PadLeft(leftPadding + text.Length).PadRight(ReceiptHeader.MaximumLineLength);
    }

    private static string AlignColumns(string left, string right)
    {
        if (left.Length + right.Length > ReceiptHeader.MaximumLineLength)
        {
            throw new ArgumentException("A bizonylatsor oszlopai nem férnek el egy sorban.");
        }

        return left.PadRight(ReceiptHeader.MaximumLineLength - right.Length) + right;
    }
}
