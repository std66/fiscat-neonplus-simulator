using FisCatNeonSimulator.Core;

namespace FisCatNeonSimulator.Tests;

public class DayOpeningDomainTests
{
    [Fact]
    public void HufAmountRejectsFractionsAndValuesOverTheLimit()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CashAmount.Huf(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => CashAmount.Create(Currency.Huf, 1.25m));
        Assert.Throws<AmountLimitExceededException>(() => CashAmount.Huf(10_000_001));

        Assert.Equal(10_000_000m, CashAmount.Huf(10_000_000).Value);
    }

    [Fact]
    public void EurAmountIsRoundedOnlyToTwoDecimalPlaces()
    {
        Assert.Equal(100.00m, CashAmount.Eur(100m).Value);
        Assert.Equal(100.25m, CashAmount.Eur(100.25m).Value);
        Assert.Throws<ArgumentOutOfRangeException>(() => CashAmount.Eur(100.251m));
        Assert.Throws<AmountLimitExceededException>(() => CashAmount.Eur(10_000_000.01m));
    }

    [Fact]
    public void RepeatedCurrencyEntriesArePreservedAndSummed()
    {
        var draft = new DayOpeningDraft();
        draft.ApproveEntry(CashAmount.Huf(1_000));
        draft.ApproveEntry(CashAmount.Huf(2_500));
        draft.ApproveEntry(CashAmount.Eur(10.50m));
        draft.ApproveEntry(CashAmount.Eur(5.25m));

        Assert.Equal(2, draft.Entries.Count(entry => entry.Amount.Currency == Currency.Huf));
        Assert.Equal(3_500m, draft.GetTotal(Currency.Huf));
        Assert.Equal(15.75m, draft.GetTotal(Currency.Eur));
    }

    [Fact]
    public void CancellationDiscardsDraftEntriesAndDoesNotCreateHistory()
    {
        var registry = new BusinessDayRegistry();
        Assert.True(registry.TryBeginOpening(out var draft));
        Assert.NotNull(draft);
        draft.ApproveEntry(CashAmount.Huf(500));
        Assert.True(registry.CancelOpening(draft));

        var receipt = new ReceiptSnapshot(new[] { "NAPNYITÁS" });
        var success = registry.TryFinalize(
            draft,
            new DateOnly(2026, 12, 19),
            new DateTimeOffset(2026, 12, 19, 18, 44, 45, TimeSpan.FromHours(1)),
            "TESZT",
            receipt,
            out var day);

        Assert.False(success);
        Assert.Null(day);
        Assert.Null(registry.ActiveDay);
        Assert.Empty(registry.History);
        Assert.Empty(draft.Entries);
        Assert.True(registry.TryBeginOpening(out var nextDraft));
        Assert.NotNull(nextDraft);
    }

    [Fact]
    public void FinalizedDayIsOpenAndClosedDayRemainsInHistory()
    {
        var registry = new BusinessDayRegistry();
        Assert.True(registry.TryBeginOpening(out var draft));
        Assert.NotNull(draft);
        draft.ApproveEntry(CashAmount.Huf(1_000));
        draft.ApproveEntry(CashAmount.Eur(100m));

        var openedAt = new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero);
        var receipt = new ReceiptSnapshot(new[] { "NAPNYITÁS", "KÉSZPÉNZ: 1 000 FT" });

        Assert.True(registry.TryFinalize(
            draft,
            new DateOnly(2026, 12, 19),
            openedAt,
            "TESZT",
            receipt,
            out var day));

        Assert.NotNull(day);
        Assert.Equal(BusinessDayStatus.Open, day!.Status);
        Assert.Equal(OpeningMode.Forint, day.InitialMode);
        Assert.Equal(ChangeRegistrationFact.Registered, day.RegistrationFact);
        Assert.Equal("TESZT", day.Cashier);
        Assert.Equal(1_000m, day.GetTotal(Currency.Huf));
        Assert.Equal(100m, day.GetTotal(Currency.Eur));
        Assert.Null(day.ClosedAt);
        Assert.Equal(day.Id, registry.ActiveDayId);
        Assert.Equal(day, registry.ActiveDay);
        Assert.Equal(day, registry.GetById(day.Id));
        Assert.Equal(day, Assert.Single(registry.GetHistoryByDate(day.BusinessDate)));
        Assert.False(registry.TryBeginOpening(out _));

        var closedAt = openedAt.AddHours(8);
        Assert.True(registry.TryCloseActiveDay(closedAt));
        Assert.Null(registry.ActiveDay);

        var closed = Assert.Single(registry.History);
        Assert.Equal(BusinessDayStatus.Closed, closed.Status);
        Assert.Equal(closedAt, closed.ClosedAt);
        Assert.Equal(receipt.Render(), closed.Receipt.Render());
        Assert.Equal(closed, registry.GetById(day.Id));
    }

    [Fact]
    public void ConcurrentFinalizationAllowsOnlyOneOpenDay()
    {
        var registry = new BusinessDayRegistry();
        var receipt = new ReceiptSnapshot(new[] { "NAPNYITÁS" });
        var openedAt = DateTimeOffset.UtcNow;
        Assert.True(registry.TryBeginOpening(out var draft));
        Assert.NotNull(draft);
        Assert.False(registry.TryBeginOpening(out _));
        var successCount = 0;

        Parallel.For(0, 2, index =>
        {
            if (registry.TryFinalize(draft, DateOnly.FromDateTime(openedAt.UtcDateTime), openedAt, "TESZT", receipt, out var finalizedDay))
            {
                Interlocked.Increment(ref successCount);
            }
        });

        Assert.Equal(1, successCount);
        Assert.Single(registry.History);
        Assert.NotNull(registry.ActiveDay);
        Assert.False(registry.TryFinalize(draft, DateOnly.FromDateTime(openedAt.UtcDateTime), openedAt, "TESZT", receipt, out _));
    }

    [Fact]
    public void RegistryStartsWithAnEmptyProcessLocalHistory()
    {
        var firstProcess = new BusinessDayRegistry();
        Assert.True(firstProcess.TryBeginOpening(out var draft));
        Assert.NotNull(draft);
        Assert.True(firstProcess.TryFinalize(
            draft,
            new DateOnly(2026, 12, 19),
            new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero),
            "TESZT",
            new ReceiptSnapshot(new[] { "NAPNYITÁS" }),
            out _));

        var newProcess = new BusinessDayRegistry();

        Assert.Null(newProcess.ActiveDayId);
        Assert.Null(newProcess.ActiveDay);
        Assert.Empty(newProcess.History);
    }

    [Fact]
    public void FinalizationRejectsDraftsNotStartedByTheRegistry()
    {
        var registry = new BusinessDayRegistry();
        var unregisteredDraft = new DayOpeningDraft();

        Assert.False(registry.TryFinalize(
            unregisteredDraft,
            new DateOnly(2026, 12, 19),
            new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero),
            "TESZT",
            new ReceiptSnapshot(Array.Empty<string>()),
            out var day));

        Assert.Null(day);
        Assert.Empty(registry.History);
    }

    [Fact]
    public void SkippedChangeRegistrationCreatesZeroTotals()
    {
        var registry = new BusinessDayRegistry();
        Assert.True(registry.TryBeginOpening(out var draft));
        Assert.NotNull(draft);
        var receipt = new ReceiptSnapshot(Array.Empty<string>());

        Assert.True(registry.TryFinalize(
            draft,
            new DateOnly(2026, 12, 19),
            DateTimeOffset.UtcNow,
            "TESZT",
            receipt,
            out var day));

        Assert.NotNull(day);
        Assert.Equal(ChangeRegistrationFact.Skipped, day!.RegistrationFact);
        Assert.Equal(0m, day.GetTotal(Currency.Huf));
        Assert.Equal(0m, day.GetTotal(Currency.Eur));
        Assert.Empty(day.Entries);
    }

    [Fact]
    public void FinalizedSnapshotDoesNotShareMutableCollectionsWithCaller()
    {
        var registry = new BusinessDayRegistry();
        Assert.True(registry.TryBeginOpening(out var draft));
        Assert.NotNull(draft);
        var originalEntry = draft.ApproveEntry(CashAmount.Huf(1_000));
        var sourceLines = new List<string> { "NAPNYITÁS" };
        var receipt = new ReceiptSnapshot(sourceLines);
        var openedAt = new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero);

        Assert.True(registry.TryFinalize(
            draft,
            new DateOnly(2026, 12, 19),
            openedAt,
            "TESZT",
            receipt,
            out var day));

        sourceLines[0] = "MÓDOSÍTVA";
        Assert.Throws<NotSupportedException>(() => ((IList<string>)day!.Receipt.Lines)[0] = "MÓDOSÍTVA");
        Assert.Throws<NotSupportedException>(() => ((IList<ChangeEntry>)day!.Entries)[0] = originalEntry);
        Assert.Equal("NAPNYITÁS", day!.Receipt.Lines[0]);
        Assert.Equal(1_000m, day.GetTotal(Currency.Huf));
        Assert.Throws<InvalidOperationException>(() => draft.ApproveEntry(CashAmount.Huf(1)));
        Assert.Throws<InvalidOperationException>(() => draft.Cancel());
    }
}
