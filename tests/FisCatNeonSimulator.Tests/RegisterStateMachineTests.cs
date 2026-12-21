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
    public void RestartReturnsToStartupMenuAfterTransitionAndPreservesBusinessDayHistory()
    {
        var registry = new BusinessDayRegistry();
        Assert.True(registry.TryBeginOpening(out var draft));
        Assert.NotNull(draft);
        Assert.True(registry.TryFinalize(
            draft,
            new DateOnly(2026, 12, 20),
            new DateTimeOffset(2026, 12, 20, 12, 0, 0, TimeSpan.Zero),
            RegisterStateMachine.CashierName,
            new ReceiptSnapshot(new[] { "NAPNYITÁS" }),
            out _));
        var stateMachine = new RegisterStateMachine(registry);
        stateMachine.HoldPowerKey();
        for (var index = 0; index < 4; index++)
        {
            stateMachine.MoveSelectionDown();
        }

        Assert.True(stateMachine.IsRestartSelected);
        Assert.True(stateMachine.BeginRestart());
        Assert.Equal(RegisterState.Restarting, stateMachine.State);
        Assert.All(stateMachine.DisplayLines, line =>
            Assert.All(line.Text, character => Assert.Equal(' ', character)));
        Assert.Single(registry.History);
        Assert.NotNull(registry.ActiveDay);

        Assert.True(stateMachine.CompleteRestart());

        Assert.Equal(RegisterState.StartupMenu, stateMachine.State);
        Assert.Equal(0, stateMachine.SelectedMenuItemIndex);
        Assert.False(stateMachine.IsRestartSelected);
        Assert.Single(registry.History);
        Assert.NotNull(registry.ActiveDay);
        Assert.False(stateMachine.CompleteRestart());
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

    [Fact]
    public void ActivatingSelectedNapnyitasOpensDefaultConfirmationDialog()
    {
        var registry = new BusinessDayRegistry();
        var stateMachine = new RegisterStateMachine(registry);
        stateMachine.HoldPowerKey();

        var started = stateMachine.ActivateSelectedMenuItem();

        Assert.True(started);
        Assert.Equal(RegisterState.DayOpeningConfirmation, stateMachine.State);
        Assert.NotNull(stateMachine.DayOpeningDraft);
        Assert.Equal(DayOpeningStep.RegisterChangePrompt, stateMachine.DayOpeningDraft!.Step);
        Assert.Equal(ConfirmationAnswer.Yes, stateMachine.ConfirmationDialog!.SelectedAnswer);
        Assert.Equal("REGISZTRÁL VÁLTÓT?", stateMachine.ConfirmationDialog.Prompt);
        Assert.Null(registry.ActiveDay);
        Assert.Empty(registry.History);
        Assert.All(stateMachine.DisplayLines, line =>
            Assert.Equal(RegisterStateMachine.DisplayColumns, line.Text.Length));
    }

    [Fact]
    public void ActivatingAnotherStartupMenuItemDoesNotStartNapnyitas()
    {
        var registry = new BusinessDayRegistry();
        var stateMachine = new RegisterStateMachine(registry);
        stateMachine.HoldPowerKey();
        stateMachine.MoveSelectionDown();

        Assert.False(stateMachine.ActivateSelectedMenuItem());

        Assert.Equal(RegisterState.StartupMenu, stateMachine.State);
        Assert.Null(stateMachine.DayOpeningDraft);
        Assert.Null(stateMachine.ConfirmationDialog);
        Assert.Empty(registry.History);
    }

    [Fact]
    public void ExistingOpenDayBlocksNapnyitasAndShowsFeedback()
    {
        var registry = new BusinessDayRegistry();
        Assert.True(registry.TryBeginOpening(out var draft));
        Assert.NotNull(draft);
        Assert.True(registry.TryFinalize(
            draft,
            new DateOnly(2026, 12, 19),
            new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero),
            "TESZT",
            new ReceiptSnapshot(new[] { "NAPNYITÁS" }),
            out _));

        var stateMachine = new RegisterStateMachine(registry);
        stateMachine.HoldPowerKey();

        Assert.False(stateMachine.ActivateSelectedMenuItem());

        Assert.Equal(RegisterState.StartupMenu, stateMachine.State);
        Assert.Null(stateMachine.DayOpeningDraft);
        Assert.Equal("MÁR VAN NYITOTT", stateMachine.DisplayLines[0].Text.Trim());
        Assert.Equal("NAP", stateMachine.DisplayLines[1].Text.Trim());
        Assert.Single(registry.History);

        stateMachine.MoveSelectionDown();

        Assert.Equal("Napnyitás", stateMachine.DisplayLines[0].Text.Trim());
        Assert.Equal("P mód", stateMachine.DisplayLines[1].Text.Trim());
        Assert.True(stateMachine.DisplayLines[1].IsSelected);
        Assert.Single(registry.History);
    }

    [Fact]
    public void CancelKeyDiscardsOpeningAndReturnsToStartupMenu()
    {
        var registry = new BusinessDayRegistry();
        var stateMachine = new RegisterStateMachine(registry);
        stateMachine.HoldPowerKey();
        Assert.True(stateMachine.ActivateSelectedMenuItem());
        stateMachine.DayOpeningDraft!.ApproveEntry(CashAmount.Huf(500));

        var cancelled = stateMachine.CancelDayOpening();

        Assert.True(cancelled);
        Assert.Equal(RegisterState.StartupMenu, stateMachine.State);
        Assert.Null(stateMachine.DayOpeningDraft);
        Assert.Null(stateMachine.ConfirmationDialog);
        Assert.Null(registry.ActiveDay);
        Assert.Empty(registry.History);
        Assert.True(registry.TryBeginOpening(out var nextDraft));
        Assert.NotNull(nextDraft);
    }

    [Fact]
    public void HoldingPowerKeyDuringOpeningCancelsDraftAndReturnsToClosedMenu()
    {
        var registry = new BusinessDayRegistry();
        var stateMachine = new RegisterStateMachine(registry);
        stateMachine.HoldPowerKey();
        Assert.True(stateMachine.ActivateSelectedMenuItem());

        stateMachine.HoldPowerKey();

        Assert.Equal(RegisterState.StartupMenu, stateMachine.State);
        Assert.Null(stateMachine.DayOpeningDraft);
        Assert.Null(registry.ActiveDay);
        Assert.Empty(registry.History);
        Assert.True(stateMachine.DisplayLines[0].IsSelected);
        Assert.Equal("Napnyitás", stateMachine.DisplayLines[0].Text.Trim());
    }

    [Fact]
    public void ConfirmingYesOpensHufEurCurrencyMenuWithHufSelected()
    {
        var stateMachine = StartDayOpening();

        Assert.True(stateMachine.ActivateCurrentSelection());

        Assert.Equal(RegisterState.DayOpeningCurrencySelection, stateMachine.State);
        Assert.Equal(DayOpeningStep.SelectCurrency, stateMachine.DayOpeningDraft!.Step);
        Assert.Equal(
            new[] { "HUF", "EUR" },
            stateMachine.DisplayLines.Select(line => line.Text.Trim()));
        Assert.True(stateMachine.DisplayLines[0].IsSelected);
        Assert.False(stateMachine.DisplayLines[1].IsSelected);
    }

    [Fact]
    public void SelectingEitherCurrencyPassesItToTheAmountEntryStep()
    {
        var stateMachine = StartDayOpening();
        Assert.True(stateMachine.ActivateCurrentSelection());

        stateMachine.MoveSelectionDown();
        Assert.True(stateMachine.DisplayLines[1].IsSelected);
        stateMachine.MoveSelectionUp();
        Assert.True(stateMachine.DisplayLines[0].IsSelected);
        stateMachine.MoveSelectionDown();
        Assert.True(stateMachine.DisplayLines[1].IsSelected);
        Assert.True(stateMachine.ActivateCurrentSelection());

        Assert.Equal(RegisterState.DayOpeningAmountEntry, stateMachine.State);
        Assert.Equal(DayOpeningStep.EnterAmount, stateMachine.DayOpeningDraft!.Step);
        Assert.Equal(Currency.Eur, stateMachine.DayOpeningDraft.SelectedCurrency);
        Assert.Equal("Összeg:", stateMachine.DisplayLines[0].Text.Trim());
        Assert.Equal("0", stateMachine.DisplayLines[^1].Text.Trim());
    }

    [Fact]
    public void SelectingDefaultHufPassesItToTheAmountEntryStep()
    {
        var stateMachine = StartDayOpening();
        Assert.True(stateMachine.ActivateCurrentSelection());
        Assert.True(stateMachine.ActivateCurrentSelection());

        Assert.Equal(RegisterState.DayOpeningAmountEntry, stateMachine.State);
        Assert.Equal(DayOpeningStep.EnterAmount, stateMachine.DayOpeningDraft!.Step);
        Assert.Equal(Currency.Huf, stateMachine.DayOpeningDraft.SelectedCurrency);
        Assert.Equal("Összeg:", stateMachine.DisplayLines[0].Text.Trim());
        Assert.Equal("0", stateMachine.DisplayLines[^1].Text.Trim());
    }

    [Fact]
    public void CancelKeyCancelsCurrencySelectionAndAmountEntry()
    {
        var stateMachine = StartDayOpening();
        Assert.True(stateMachine.ActivateCurrentSelection());

        Assert.True(stateMachine.CancelDayOpening());
        Assert.Equal(RegisterState.StartupMenu, stateMachine.State);
        Assert.Null(stateMachine.DayOpeningDraft);

        stateMachine = StartDayOpening();
        Assert.True(stateMachine.ActivateCurrentSelection());
        Assert.True(stateMachine.ActivateCurrentSelection());

        stateMachine.HoldPowerKey();
        Assert.Equal(RegisterState.StartupMenu, stateMachine.State);
        Assert.Null(stateMachine.DayOpeningDraft);
    }

    [Fact]
    public void ConfirmingAmountOpensAnotherChangePromptWithYesSelected()
    {
        var stateMachine = StartAmountEntry(Currency.Huf);
        Assert.True(stateMachine.InputAmountDigit(5));

        Assert.True(stateMachine.ApproveDayOpeningAmount());

        Assert.Equal(RegisterState.DayOpeningConfirmation, stateMachine.State);
        Assert.Equal(DayOpeningStep.RegisterAnotherPrompt, stateMachine.DayOpeningDraft!.Step);
        Assert.Equal("REGISZTRÁL MÉG VÁLTÓT?", stateMachine.ConfirmationDialog!.Prompt);
        Assert.Equal(ConfirmationAnswer.Yes, stateMachine.ConfirmationDialog.SelectedAnswer);
        Assert.Single(stateMachine.DayOpeningDraft.Entries);
    }

    [Fact]
    public void ConfirmingYesAgainReturnsToCurrencySelectionAndPreservesEarlierEntries()
    {
        var stateMachine = StartAmountEntry(Currency.Huf);
        stateMachine.InputAmountDigit(5);
        Assert.True(stateMachine.ApproveDayOpeningAmount());

        Assert.True(stateMachine.ActivateCurrentSelection());

        Assert.Equal(RegisterState.DayOpeningCurrencySelection, stateMachine.State);
        Assert.Equal(DayOpeningStep.SelectCurrency, stateMachine.DayOpeningDraft!.Step);
        Assert.Single(stateMachine.DayOpeningDraft.Entries);
        Assert.Equal(Currency.Huf, stateMachine.DayOpeningDraft.Entries[0].Amount.Currency);
        Assert.True(stateMachine.DisplayLines[0].IsSelected);
        Assert.Equal("HUF", stateMachine.DisplayLines[0].Text.Trim());
    }

    [Fact]
    public void RepeatedSameCurrencyEntriesArePreserved()
    {
        var stateMachine = StartAmountEntry(Currency.Huf);
        stateMachine.InputAmountDigit(5);
        Assert.True(stateMachine.ApproveDayOpeningAmount());
        Assert.True(stateMachine.ActivateCurrentSelection());
        Assert.True(stateMachine.ActivateCurrentSelection());
        stateMachine.InputAmountDigit(7);

        Assert.True(stateMachine.ApproveDayOpeningAmount());

        Assert.Equal(
            new[] { 5m, 7m },
            stateMachine.DayOpeningDraft!.Entries.Select(entry => entry.Amount.Value));
        Assert.All(stateMachine.DayOpeningDraft.Entries, entry =>
            Assert.Equal(Currency.Huf, entry.Amount.Currency));
    }

    [Fact]
    public void RepeatedCycleCanSelectDifferentCurrencyWithoutReplacingEarlierEntry()
    {
        var stateMachine = StartAmountEntry(Currency.Huf);
        stateMachine.InputAmountDigit(5);
        Assert.True(stateMachine.ApproveDayOpeningAmount());
        Assert.True(stateMachine.ActivateCurrentSelection());
        stateMachine.MoveSelectionDown();
        Assert.True(stateMachine.ActivateCurrentSelection());
        stateMachine.InputAmountDigit(2);
        Assert.True(stateMachine.InputAmountDecimalSeparator());
        stateMachine.InputAmountDigit(5);

        Assert.True(stateMachine.ApproveDayOpeningAmount());

        Assert.Equal(
            new[] { Currency.Huf, Currency.Eur },
            stateMachine.DayOpeningDraft!.Entries.Select(entry => entry.Amount.Currency));
        Assert.Equal(new[] { 5m, 2.5m },
            stateMachine.DayOpeningDraft.Entries.Select(entry => entry.Amount.Value));
    }

    [Fact]
    public void InitialNoFinalizesWithoutEntriesAndRaisesWarningFlag()
    {
        var registry = new BusinessDayRegistry();
        var stateMachine = new RegisterStateMachine(
            registry,
            new FrozenTimeProvider(new DateTimeOffset(2026, 12, 19, 22, 30, 0, TimeSpan.Zero)));
        stateMachine.HoldPowerKey();
        Assert.True(stateMachine.ActivateCurrentSelection());
        stateMachine.MoveSelectionDown();

        Assert.True(stateMachine.ShouldWarnAboutSkippedChange);
        Assert.True(stateMachine.ActivateCurrentSelection());

        Assert.Equal(RegisterState.Normal, stateMachine.State);
        Assert.False(stateMachine.ShouldWarnAboutSkippedChange);
        Assert.Equal(
            "A pénztárgép lehetővé teszi a 0 váltópénzzel történő napnyitást, de ez a törvények szerint illegális.",
            RegisterStateMachine.InitialNoWarningMessage);
        Assert.NotNull(registry.ActiveDay);
        Assert.Equal(ChangeRegistrationFact.Skipped, registry.ActiveDay!.RegistrationFact);
        Assert.Empty(registry.ActiveDay.Entries);
        Assert.Equal(new DateOnly(2026, 12, 19), registry.ActiveDay.BusinessDate);
        Assert.Equal(TimeSpan.FromHours(1), registry.ActiveDay.OpenedAt.Offset);
        Assert.Equal("Pénztáros:TESZT", stateMachine.DisplayLines[0].Text.TrimEnd());
        Assert.Equal(string.Empty, stateMachine.DisplayLines[1].Text.Trim());
        Assert.Equal(string.Empty, stateMachine.DisplayLines[2].Text.Trim());
        Assert.Equal("0", stateMachine.DisplayLines[3].Text.Trim());
        Assert.DoesNotContain(registry.ActiveDay.Receipt.Lines, line => line.Contains("KÉSZPÉNZ:", StringComparison.Ordinal));
    }

    [Fact]
    public void RepeatedNoFinalizesAndKeepsApprovedEntries()
    {
        var registry = new BusinessDayRegistry();
        var stateMachine = new RegisterStateMachine(registry);
        stateMachine.HoldPowerKey();
        Assert.True(stateMachine.ActivateCurrentSelection());
        Assert.True(stateMachine.ActivateCurrentSelection());
        Assert.True(stateMachine.ActivateCurrentSelection());
        stateMachine.InputAmountDigit(5);
        Assert.True(stateMachine.ApproveDayOpeningAmount());
        stateMachine.MoveSelectionDown();

        Assert.True(stateMachine.ActivateCurrentSelection());

        Assert.Equal(RegisterState.Normal, stateMachine.State);
        Assert.NotNull(registry.ActiveDay);
        Assert.Equal(ChangeRegistrationFact.Registered, registry.ActiveDay!.RegistrationFact);
        Assert.Equal(CashAmount.Huf(5), Assert.Single(registry.ActiveDay.Entries).Amount);
        Assert.Equal("Pénztáros:TESZT", stateMachine.DisplayLines[0].Text.TrimEnd());
        Assert.Equal("0", stateMachine.DisplayLines[3].Text.Trim());
    }

    [Fact]
    public void FinalizationUsesInjectedUtcTimeConvertedToBudapestBusinessDate()
    {
        var registry = new BusinessDayRegistry();
        var stateMachine = new RegisterStateMachine(
            registry,
            new FrozenTimeProvider(new DateTimeOffset(2026, 12, 19, 23, 30, 0, TimeSpan.Zero)));
        stateMachine.HoldPowerKey();
        Assert.True(stateMachine.ActivateCurrentSelection());
        stateMachine.MoveSelectionDown();

        Assert.True(stateMachine.ActivateCurrentSelection());

        Assert.Equal(new DateOnly(2026, 12, 20), registry.ActiveDay!.BusinessDate);
        Assert.Equal(new DateTimeOffset(2026, 12, 20, 0, 30, 0, TimeSpan.FromHours(1)),
            registry.ActiveDay.OpenedAt);
    }

    [Fact]
    public void CancellingAfterApprovedEntryDiscardsAllPendingEntries()
    {
        var registry = new BusinessDayRegistry();
        var stateMachine = new RegisterStateMachine(registry);
        stateMachine.HoldPowerKey();
        Assert.True(stateMachine.ActivateCurrentSelection());
        Assert.True(stateMachine.ActivateCurrentSelection());
        Assert.True(stateMachine.ActivateCurrentSelection());
        stateMachine.InputAmountDigit(5);
        Assert.True(stateMachine.ApproveDayOpeningAmount());

        Assert.True(stateMachine.CancelDayOpening());

        Assert.Equal(RegisterState.StartupMenu, stateMachine.State);
        Assert.Null(stateMachine.DayOpeningDraft);
        Assert.Null(registry.ActiveDay);
        Assert.Empty(registry.History);
        Assert.True(registry.TryBeginOpening(out var nextDraft));
        Assert.NotNull(nextDraft);
        Assert.Empty(nextDraft.Entries);
    }

    private static RegisterStateMachine StartAmountEntry(Currency currency)
    {
        var stateMachine = StartDayOpening();
        Assert.True(stateMachine.ActivateCurrentSelection());
        if (currency == Currency.Eur)
        {
            stateMachine.MoveSelectionDown();
        }

        Assert.True(stateMachine.ActivateCurrentSelection());
        return stateMachine;
    }

    private sealed class FrozenTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private static RegisterStateMachine StartDayOpening()
    {
        var stateMachine = new RegisterStateMachine();
        stateMachine.HoldPowerKey();
        Assert.True(stateMachine.ActivateCurrentSelection());
        return stateMachine;
    }
}
