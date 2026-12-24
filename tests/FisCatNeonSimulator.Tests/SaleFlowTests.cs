using System.Globalization;
using FisCatNeonSimulator.Core;

namespace FisCatNeonSimulator.Tests;

public class SaleFlowTests
{
    [Fact]
    public void FirstDigitStartsHufSaleSameCollectorRepeatsAndCorrectionAppliesToNextItem()
    {
        var (registry, stateMachine) = OpenBusinessDay(
            new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));

        Assert.Equal(
            new[] { "Pénztáros:TESZT", string.Empty, string.Empty, "0" },
            stateMachine.DisplayLines.Select(line => line.Text.Trim()));

        Assert.True(stateMachine.InputSaleAmountDigit(1));
        Assert.Equal(RegisterState.SaleAmountEntry, stateMachine.State);
        Assert.Equal("Pénztáros:TESZT", stateMachine.DisplayLines[0].Text.TrimEnd());
        Assert.True(stateMachine.InputSaleAmountDigit(5));
        Assert.True(stateMachine.InputSaleAmountDigit(0));
        Assert.True(stateMachine.InputSaleAmountDigit(0));
        Assert.True(stateMachine.RegisterSaleItem(3));

        Assert.Equal(RegisterState.Normal, stateMachine.State);
        Assert.Single(registry.ActiveDay!.Sales);
        Assert.Equal(DisplayItem(3, 1_500), stateMachine.DisplayLines[^1].Text);

        Assert.True(stateMachine.RegisterSaleItem(3));
        var repeatedItem = Assert.Single(registry.ActiveDay!.CurrentSale!.Items);
        Assert.Equal(2, repeatedItem.Quantity);
        Assert.Equal(3_000m, repeatedItem.Amount.Value);
        Assert.False(stateMachine.RegisterSaleItem(2));

        Assert.True(stateMachine.InputSaleAmountDigit(1));
        Assert.True(stateMachine.InputSaleAmountDigit(2));
        Assert.True(stateMachine.CorrectSaleAmountInput());
        Assert.True(stateMachine.InputSaleAmountDigit(4));
        Assert.True(stateMachine.RegisterSaleItem(4));

        var sale = Assert.Single(registry.ActiveDay!.Sales);
        Assert.Equal(new[] { 3, 4 }, sale.Items.Select(item => item.CollectorNumber));
        Assert.Equal(new[] { 3_000m, 14m }, sale.Items.Select(item => item.Amount.Value));
        Assert.Equal(new[] { 2, 1 }, sale.Items.Select(item => item.Quantity));
        Assert.Equal(3_014m, sale.Subtotal.Value);
        Assert.Contains(sale.Receipt.Lines, line =>
            line.TrimEnd() == "  2 DB * 1 500 Ft");
    }

    [Fact]
    public void CashPaymentRoundsToNearestFiveAndStoresCompletedReceipt()
    {
        var (registry, stateMachine) = OpenBusinessDay(
            new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));
        AddItem(stateMachine, 3, "2103");

        Assert.True(stateMachine.CompleteSale(SalePaymentMethod.Cash));

        var day = registry.ActiveDay!;
        var sale = Assert.Single(day.Sales);
        Assert.True(sale.IsCompleted);
        Assert.Equal(SalePaymentMethod.Cash, sale.PaymentMethod);
        Assert.Equal(2_103m, sale.Subtotal.Value);
        Assert.Contains(day.Receipt.Lines, line =>
            line.Contains("ÖSSZESEN:", StringComparison.Ordinal) &&
            line.TrimEnd().EndsWith("2 103 Ft", StringComparison.Ordinal));
        Assert.Contains(day.Receipt.Lines, line =>
            line.Contains("KÉSZPÉNZ:", StringComparison.Ordinal) &&
            line.TrimEnd().EndsWith("2 105 Ft", StringComparison.Ordinal));
        Assert.Contains(day.Receipt.Lines, line =>
            line.Contains("KEREKÍTÉS:", StringComparison.Ordinal) &&
            line.TrimEnd().EndsWith("+2 Ft", StringComparison.Ordinal));
        Assert.Contains(day.Receipt.Lines, line =>
            line.Contains("VISSZAJÁRÓ:", StringComparison.Ordinal) &&
            line.TrimEnd().EndsWith("0 Ft", StringComparison.Ordinal));
        Assert.Contains(day.Receipt.Lines, line =>
            line.Contains("NYUGTASZÁM:", StringComparison.Ordinal) &&
            line.TrimEnd().EndsWith("0001/000001", StringComparison.Ordinal));
        Assert.DoesNotContain(day.Receipt.Lines, line =>
            line.Contains("NEM ADÓÜGYI BIZONYLAT", StringComparison.Ordinal));
        Assert.Equal(day.Receipt.Render(), sale.Receipt.Render());
        Assert.Null(day.CurrentSale);
        Assert.Equal(RegisterState.Normal, stateMachine.State);
        Assert.Equal("0", stateMachine.DisplayLines[^1].Text.Trim());
    }

    [Fact]
    public void BankCardPaymentDoesNotRoundOrPrintChange()
    {
        var (registry, stateMachine) = OpenBusinessDay(
            new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));
        AddItem(stateMachine, 10, "1008");

        Assert.True(stateMachine.CompleteSale(SalePaymentMethod.BankCard));

        var receipt = registry.ActiveDay!.Receipt.Lines;
        Assert.Contains(receipt, line =>
            line.Contains("BANKKÁRTYA:", StringComparison.Ordinal) &&
            line.TrimEnd().EndsWith("1 008 Ft", StringComparison.Ordinal));
        Assert.DoesNotContain(receipt, line => line.Contains("KEREKÍTÉS:", StringComparison.Ordinal));
        Assert.DoesNotContain(receipt, line => line.Contains("VISSZAJÁRÓ:", StringComparison.Ordinal));
        Assert.Contains(receipt, line =>
            line.Contains("GYŰJTŐ 10", StringComparison.Ordinal) &&
            line.TrimEnd().EndsWith("1 008 J00", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(1, -1)]
    [InlineData(2, -2)]
    [InlineData(3, 2)]
    [InlineData(4, 1)]
    [InlineData(5, 0)]
    [InlineData(6, -1)]
    [InlineData(7, -2)]
    [InlineData(8, 2)]
    [InlineData(9, 1)]
    [InlineData(10, 0)]
    public void CashRoundingUsesTheSpecifiedNearestFiveRules(int total, decimal expectedAdjustment)
    {
        Assert.Equal(expectedAdjustment, SaleReceiptGenerator.GetCashRoundingAdjustment(total));
    }

    [Fact]
    public void DisplayKeepsOnlyTheMostRecentFourItemsInEntryOrder()
    {
        var (_, stateMachine) = OpenBusinessDay(
            new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));
        for (var itemNumber = 1; itemNumber <= 5; itemNumber++)
        {
            AddItem(stateMachine, itemNumber, itemNumber.ToString());
        }

        Assert.Equal(
            Enumerable.Range(2, 4).Select(itemNumber => DisplayItem(itemNumber, itemNumber)),
            stateMachine.DisplayLines.Select(line => line.Text));
    }

    [Fact]
    public void QuantityMultiplierRegistersUnitPriceAndLineTotalAndFormatsReceipt()
    {
        var (registry, stateMachine) = OpenBusinessDay(
            new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));

        Assert.True(stateMachine.InputSaleAmountDigit(4));
        Assert.True(stateMachine.SetSaleQuantityMultiplier());
        Assert.Equal("X 4,000", stateMachine.DisplayLines[2].Text.TrimEnd());
        Assert.Equal("0".PadLeft(RegisterStateMachine.DisplayColumns),
            stateMachine.DisplayLines[3].Text);
        Assert.True(stateMachine.InputSaleAmountDigit(1));
        Assert.True(stateMachine.InputSaleAmountDoubleZero());
        Assert.True(stateMachine.RegisterSaleItem(3));

        var sale = Assert.Single(registry.ActiveDay!.Sales);
        var item = Assert.Single(sale.Items);
        Assert.Equal(4, item.Quantity);
        Assert.Equal(100m, item.UnitPrice.Value);
        Assert.Equal(400m, item.Amount.Value);
        Assert.Equal(400m, sale.Subtotal.Value);
        Assert.Contains(sale.Receipt.Lines, line =>
            line.TrimEnd() == "  4 DB * 100 Ft");
        Assert.Contains(sale.Receipt.Lines, line =>
            line.TrimEnd() == "GYŰJTŐ 3      400 C00");
        Assert.Equal("GYŰJTŐ 3   400Ft", stateMachine.DisplayLines[^1].Text);
    }

    [Fact]
    public void MaximumQuantityIsAcceptedAndQuantityAboveLimitDoesNotCreateSale()
    {
        var (registry, stateMachine) = OpenBusinessDay(
            new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));

        Assert.True(stateMachine.InputSaleAmountDigit(1));
        Assert.True(stateMachine.InputSaleAmountDoubleZero());
        Assert.True(stateMachine.SetSaleQuantityMultiplier());
        Assert.True(stateMachine.InputSaleAmountDigit(1));
        Assert.True(stateMachine.RegisterSaleItem(1));
        Assert.Equal(100, Assert.Single(registry.ActiveDay!.CurrentSale!.Items).Quantity);
        Assert.Equal(100m, registry.ActiveDay.CurrentSale.Subtotal.Value);
        Assert.Throws<SaleQuantityLimitExceededException>(
            () => stateMachine.RegisterSaleItem(1));
        Assert.Equal(100, Assert.Single(registry.ActiveDay.CurrentSale.Items).Quantity);

        Assert.True(stateMachine.InputSaleAmountDigit(1));
        Assert.True(stateMachine.InputSaleAmountDigit(0));
        Assert.True(stateMachine.InputSaleAmountDigit(1));
        Assert.Throws<SaleQuantityLimitExceededException>(
            () => stateMachine.SetSaleQuantityMultiplier());

        Assert.Equal(RegisterState.Normal, stateMachine.State);
        Assert.Single(registry.ActiveDay.CurrentSale!.Items);
        Assert.Equal(100m, registry.ActiveDay.CurrentSale.Subtotal.Value);
    }

    [Fact]
    public void ZeroQuantityCannotBeConfirmedOrAddedToReceipt()
    {
        var (registry, stateMachine) = OpenBusinessDay(
            new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));

        Assert.True(stateMachine.InputSaleAmountDigit(0));
        Assert.False(stateMachine.SetSaleQuantityMultiplier());
        Assert.False(stateMachine.RegisterSaleItem(3));
        Assert.Equal(RegisterState.Normal, stateMachine.State);
        Assert.Null(registry.ActiveDay!.CurrentSale);

        Assert.True(stateMachine.InputSaleAmountDigit(5));
        Assert.True(stateMachine.RegisterSaleItem(3));
        Assert.Equal(5m, Assert.Single(registry.ActiveDay.CurrentSale!.Items).Amount.Value);
    }

    [Fact]
    public void SubtotalShowsZeroBeforeFirstItemAndNoopDoesNotDuplicateReceiptLine()
    {
        var (registry, stateMachine) = OpenBusinessDay(
            new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));

        Assert.True(stateMachine.ShowSubtotal());
        Assert.Equal("Részösszeg:", stateMachine.DisplayLines[^2].Text.TrimEnd());
        Assert.Equal("0Ft".PadLeft(RegisterStateMachine.DisplayColumns),
            stateMachine.DisplayLines[^1].Text);
        Assert.False(stateMachine.ShowSubtotal());

        Assert.True(stateMachine.ActiveBusinessDay!.CurrentSale is null);
    }

    [Fact]
    public void SubtotalShowsCurrentAmountAndItemAfterSubtotalAddsAnotherValidSubtotal()
    {
        var (registry, stateMachine) = OpenBusinessDay(
            new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));
        AddItem(stateMachine, 3, "1500");

        Assert.True(stateMachine.ShowSubtotal());
        Assert.Equal("Részösszeg:", stateMachine.DisplayLines[^2].Text.TrimEnd());
        Assert.Equal("1 500Ft".PadLeft(RegisterStateMachine.DisplayColumns),
            stateMachine.DisplayLines[^1].Text);
        Assert.False(stateMachine.ShowSubtotal());
        Assert.Contains(registry.ActiveDay!.Receipt.Lines,
            line => line.Contains("RÉSZ-ÖSSZESEN:", StringComparison.Ordinal) &&
                    line.TrimEnd().EndsWith("1 500", StringComparison.Ordinal));

        AddItem(stateMachine, 3, "500");
        Assert.Equal(2_000m, stateMachine.ActiveSale!.Subtotal.Value);
        Assert.True(stateMachine.ShowSubtotal());
        Assert.False(stateMachine.ShowSubtotal());

        var subtotalLines = stateMachine.ActiveSale!.Receipt.Lines
            .Where(line => line.Contains("RÉSZ-ÖSSZESEN:", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(2, subtotalLines.Length);
        Assert.Contains(subtotalLines,
            line => line.TrimEnd().EndsWith("1 500", StringComparison.Ordinal));
        Assert.Contains(subtotalLines,
            line => line.TrimEnd().EndsWith("2 000", StringComparison.Ordinal));
    }

    [Fact]
    public void SaleTotalCannotExceedTheSupportedAmountAndPriceCanBeCorrected()
    {
        var (_, stateMachine) = OpenBusinessDay(
            new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));
        AddItem(stateMachine, 1, "8000000");
        foreach (var character in "3000000")
        {
            Assert.True(stateMachine.InputSaleAmountDigit(character - '0'));
        }

        Assert.Throws<AmountLimitExceededException>(() => stateMachine.RegisterSaleItem(2));
        Assert.Equal(RegisterState.SaleAmountEntry, stateMachine.State);
        Assert.True(stateMachine.CorrectSaleAmountInput());
        Assert.True(stateMachine.RegisterSaleItem(2));

        Assert.Equal(8_300_000m, stateMachine.ActiveBusinessDay!.CurrentSale!.Subtotal.Value);
    }

    [Fact]
    public void ReceiptNumberResetsForEachDayWhileDayOpeningNumberIncrements()
    {
        var registry = new BusinessDayRegistry();
        var (firstRegistry, firstMachine) = OpenBusinessDay(
            registry,
            new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero));
        AddItem(firstMachine, 1, "1");
        Assert.True(firstMachine.CompleteSale(SalePaymentMethod.Cash));
        AddItem(firstMachine, 2, "2");
        Assert.True(firstMachine.CompleteSale(SalePaymentMethod.BankCard));
        Assert.Contains(firstRegistry.ActiveDay!.Receipt.Lines, line =>
            line.Contains("NYUGTASZÁM:", StringComparison.Ordinal) &&
            line.TrimEnd().EndsWith("0002/000001", StringComparison.Ordinal));

        Assert.True(registry.TryCloseActiveDay(
            new DateTimeOffset(2026, 12, 21, 14, 0, 0, TimeSpan.FromHours(1))));

        var (_, secondMachine) = OpenBusinessDay(
            registry,
            new DateTimeOffset(2026, 12, 21, 14, 0, 0, TimeSpan.Zero));
        AddItem(secondMachine, 1, "3");
        Assert.True(secondMachine.CompleteSale(SalePaymentMethod.Cash));

        var secondDay = registry.ActiveDay!;
        Assert.Equal(2, secondDay.OpeningNumber);
        Assert.Single(secondDay.Sales);
        Assert.Contains(secondDay.Receipt.Lines, line =>
            line.Contains("NYUGTASZÁM:", StringComparison.Ordinal) &&
            line.TrimEnd().EndsWith("0001/000002", StringComparison.Ordinal));
    }

    private static (BusinessDayRegistry Registry, RegisterStateMachine StateMachine) OpenBusinessDay(
        DateTimeOffset utcNow)
    {
        return OpenBusinessDay(new BusinessDayRegistry(), utcNow);
    }

    private static (BusinessDayRegistry Registry, RegisterStateMachine StateMachine) OpenBusinessDay(
        BusinessDayRegistry registry,
        DateTimeOffset utcNow)
    {
        var stateMachine = new RegisterStateMachine(registry, new FrozenTimeProvider(utcNow));
        stateMachine.HoldPowerKey();
        Assert.True(stateMachine.ActivateSelectedMenuItem());
        stateMachine.MoveSelectionDown();
        Assert.True(stateMachine.ActivateCurrentSelection());
        Assert.Equal(RegisterState.Normal, stateMachine.State);
        return (registry, stateMachine);
    }

    private static void AddItem(RegisterStateMachine stateMachine, int collectorNumber, string price)
    {
        foreach (var character in price)
        {
            Assert.True(stateMachine.InputSaleAmountDigit(character - '0'));
        }

        Assert.True(stateMachine.RegisterSaleItem(collectorNumber));
    }

    private static string DisplayItem(int collectorNumber, int amount)
    {
        var label = $"GYŰJTŐ {collectorNumber}";
        var formattedAmount = amount
            .ToString("#,##0", CultureInfo.InvariantCulture)
            .Replace(',', ' ');
        var amountText = $"{formattedAmount}Ft";
        return $"{label}{amountText.PadLeft(RegisterStateMachine.DisplayColumns - label.Length)}";
    }

    private sealed class FrozenTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
