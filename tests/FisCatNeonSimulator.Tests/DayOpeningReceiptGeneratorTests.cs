using FisCatNeonSimulator.Core;

namespace FisCatNeonSimulator.Tests;

public class DayOpeningReceiptGeneratorTests
{
    [Fact]
    public void GeneratesWrappedReceiptWithRuntimeDateAndPositiveCurrencyTotals()
    {
        var draft = new DayOpeningDraft();
        draft.ApproveEntry(CashAmount.Huf(1_000));
        draft.ApproveEntry(CashAmount.Eur(100m));
        draft.ApproveEntry(CashAmount.Huf(0));
        var openedAt = new DateTimeOffset(2026, 12, 20, 0, 30, 0, TimeSpan.FromHours(1));

        var receipt = DayOpeningReceiptGenerator.Generate(draft, openedAt);

        Assert.All(receipt.Lines, line =>
            Assert.True(line.Length <= DayOpeningReceiptGenerator.MaximumLineLength));
        Assert.Equal(
            [
                Centered("MOZGÓBOLT TESZT KFT."),
                Centered("1142, BUDAPEST FUTRINKA UTCA 2"),
                Centered("MOZGÓBOLT TESZT KFT."),
                Centered(", MOZGÓBOLT"),
                Centered("ADÓSZÁM:44444444-5-13")
            ],
            receipt.Lines.Take(ReceiptHeader.BusinessLines.Count));
        Assert.Equal(Centered("-----NEM ADÓÜGYI BIZONYLAT-----"), receipt.Lines[6]);
        Assert.Equal(new string('*', DayOpeningReceiptGenerator.MaximumLineLength), receipt.Lines[8]);
        Assert.Equal(Centered("NAPNYITÁS"), receipt.Lines[9]);
        Assert.Equal(new string('*', DayOpeningReceiptGenerator.MaximumLineLength), receipt.Lines[10]);
        Assert.Equal(AlignColumns("ÜZEMMÓD:", "FORINT"), receipt.Lines[11]);
        Assert.Equal(string.Empty, receipt.Lines[14]);
        Assert.Equal(AlignColumns("2026.12.20.", "00:30"), receipt.Lines[15]);
        const string verificationCodeLabel = "NAV ELLENŐRZŐ KÓD:";
        Assert.Equal(string.Empty, receipt.Lines[16]);
        var verificationCodeLine = receipt.Lines[17].Trim();
        Assert.StartsWith(verificationCodeLabel, verificationCodeLine);
        Assert.Equal(Centered(verificationCodeLine), receipt.Lines[17]);
        Assert.DoesNotContain(receipt.Lines, line => line.Contains("SZIMULÁCIÓS KÓD", StringComparison.Ordinal));
        Assert.Equal(AlignColumns("KÉSZPÉNZ:", "1 000FT"), receipt.Lines[12]);
        Assert.Equal(AlignColumns("KÉSZPÉNZ:", "100,00EUR"), receipt.Lines[13]);
        Assert.Equal(2, receipt.Lines.Count(line => line.Contains("KÉSZPÉNZ:", StringComparison.Ordinal)));
    }

    [Fact]
    public void SkippedOrZeroChangeDoesNotRenderCashLine()
    {
        var skippedDraft = new DayOpeningDraft();
        var zeroDraft = new DayOpeningDraft();
        zeroDraft.ApproveEntry(CashAmount.Huf(0));
        zeroDraft.ApproveEntry(CashAmount.Eur(0m));
        var openedAt = new DateTimeOffset(2026, 12, 20, 0, 30, 0, TimeSpan.FromHours(1));

        var skippedReceipt = DayOpeningReceiptGenerator.Generate(skippedDraft, openedAt);
        var zeroReceipt = DayOpeningReceiptGenerator.Generate(zeroDraft, openedAt);

        Assert.DoesNotContain(skippedReceipt.Lines, line =>
            line.Contains("KÉSZPÉNZ:", StringComparison.Ordinal));
        Assert.DoesNotContain(zeroReceipt.Lines, line =>
            line.Contains("KÉSZPÉNZ:", StringComparison.Ordinal));
    }

    private static string Centered(string text)
    {
        return text.PadLeft((DayOpeningReceiptGenerator.MaximumLineLength + text.Length) / 2)
            .PadRight(DayOpeningReceiptGenerator.MaximumLineLength);
    }

    private static string AlignColumns(string left, string right)
    {
        return left.PadRight(DayOpeningReceiptGenerator.MaximumLineLength - right.Length) + right;
    }
}
