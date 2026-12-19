using FisCatNeonSimulator.Core;

namespace FisCatNeonSimulator.Tests;

public class NumberInputDialogTests
{
    [Fact]
    public void HufAcceptsDigitsAndRejectsDecimalSeparator()
    {
        var dialog = new NumberInputDialog(Currency.Huf);

        Assert.True(dialog.AppendDigit(3));
        Assert.True(dialog.AppendDigit(2));
        Assert.False(dialog.AppendDecimalSeparator());
        Assert.Equal("32", dialog.RawInput);
        Assert.Equal(CashAmount.Huf(32), dialog.Confirm());
    }

    [Fact]
    public void EurAcceptsOneSeparatorAndAtMostTwoFractionalDigits()
    {
        var dialog = new NumberInputDialog(Currency.Eur);

        Assert.True(dialog.AppendDigit(1));
        Assert.True(dialog.AppendDigit(2));
        Assert.True(dialog.AppendDecimalSeparator());
        Assert.False(dialog.AppendDecimalSeparator());
        Assert.True(dialog.AppendDigit(3));
        Assert.True(dialog.AppendDigit(4));
        Assert.False(dialog.AppendDigit(5));
        Assert.Equal("12,34", dialog.RawInput);
        Assert.Equal(CashAmount.Eur(12.34m), dialog.Confirm());
    }

    [Fact]
    public void EurTrailingSeparatorIsConfirmedAsZeroFractionalDigits()
    {
        var dialog = new NumberInputDialog(Currency.Eur);
        dialog.AppendDigit(1);
        dialog.AppendDigit(2);
        dialog.AppendDecimalSeparator();

        Assert.Equal(CashAmount.Eur(12m), dialog.Confirm());
    }

    [Fact]
    public void StartsWithZeroAndSingleZeroKeyAppendsAnotherZero()
    {
        var dialog = new NumberInputDialog(Currency.Huf);

        Assert.Equal("0", dialog.RawInput);
        Assert.Equal("0", dialog.DisplayValue);
        Assert.True(dialog.AppendDigit(0));
        Assert.Equal("00", dialog.RawInput);
        Assert.Equal("00", dialog.DisplayValue);
        Assert.Equal(CashAmount.Huf(0), dialog.Confirm());
    }

    [Fact]
    public void DoubleZeroKeyAppendsTwoZerosToInitialZero()
    {
        var dialog = new NumberInputDialog(Currency.Huf);

        Assert.True(dialog.AppendDoubleZero());

        Assert.Equal("000", dialog.RawInput);
        Assert.Equal("000", dialog.DisplayValue);
    }

    [Fact]
    public void FirstNonzeroDigitReplacesInitialZero()
    {
        var dialog = new NumberInputDialog(Currency.Huf);

        Assert.Equal("0", dialog.DisplayValue);
        Assert.True(dialog.AppendDigit(3));

        Assert.Equal("3", dialog.RawInput);
        Assert.Equal("3", dialog.DisplayValue);
    }

    [Fact]
    public void CorrectingLastDigitRestoresZeroAndNextZeroAppendsOnce()
    {
        var dialog = new NumberInputDialog(Currency.Huf);
        dialog.AppendDigit(3);

        Assert.True(dialog.Correct());
        Assert.Equal("0", dialog.RawInput);
        Assert.Equal("0", dialog.DisplayValue);

        Assert.True(dialog.AppendDigit(0));
        Assert.Equal("00", dialog.RawInput);
        Assert.Equal("00", dialog.DisplayValue);
    }

    [Fact]
    public void CorrectionRemovesTrailingSeparatorBeforeRemovingDigits()
    {
        var dialog = new NumberInputDialog(Currency.Eur);
        dialog.AppendDigit(1);
        dialog.AppendDigit(2);
        dialog.AppendDecimalSeparator();

        Assert.True(dialog.Correct());
        Assert.Equal("12", dialog.RawInput);
        Assert.True(dialog.Correct());
        Assert.Equal("1", dialog.RawInput);
        Assert.True(dialog.Correct());
        Assert.Equal("0", dialog.RawInput);
        Assert.False(dialog.Correct());
        Assert.Equal("0", dialog.DisplayValue);
    }

    [Fact]
    public void DoubleZeroInputIsAtomicWhenOnlyOneFractionalDigitIsAvailable()
    {
        var dialog = new NumberInputDialog(Currency.Eur);
        dialog.AppendDigit(1);
        dialog.AppendDecimalSeparator();
        dialog.AppendDigit(2);

        Assert.False(dialog.AppendDoubleZero());
        Assert.Equal("1,2", dialog.RawInput);
    }

    [Fact]
    public void InputCannotExceedSixteenCharactersWithoutLeadingZero()
    {
        var dialog = new NumberInputDialog(Currency.Huf);
        InputDigits(dialog, "1234567890123456");

        Assert.False(dialog.AppendDigit(7));

        Assert.Equal(NumberInputDialog.MaximumInputLength, dialog.RawInput.Length);
        Assert.Equal("1234567890123456", dialog.RawInput);
        Assert.True(dialog.LastOperationHitCharacterLimit);
        Assert.Equal("Maximális karakterlimit elérve.", NumberInputDialog.CharacterLimitMessage);
    }

    [Fact]
    public void InputRemovesLeadingZeroToMakeRoomAndReportsLimit()
    {
        var dialog = new NumberInputDialog(Currency.Huf);
        for (var index = 0; index < NumberInputDialog.MaximumInputLength - 1; index++)
        {
            Assert.True(dialog.AppendDigit(0));
        }

        Assert.Equal(NumberInputDialog.MaximumInputLength, dialog.RawInput.Length);
        Assert.True(dialog.AppendDigit(7));

        Assert.Equal(NumberInputDialog.MaximumInputLength, dialog.RawInput.Length);
        Assert.EndsWith("7", dialog.RawInput);
        Assert.False(dialog.LastOperationHitCharacterLimit);
    }

    [Fact]
    public void DoubleZeroIsRejectedAtomicallyWhenNoLeadingZeroCanBeRemoved()
    {
        var dialog = new NumberInputDialog(Currency.Huf);
        InputDigits(dialog, "1234567890123456");

        Assert.False(dialog.AppendDoubleZero());

        Assert.Equal("1234567890123456", dialog.RawInput);
        Assert.True(dialog.LastOperationHitCharacterLimit);
    }

    [Fact]
    public void ConfirmedDialogCannotBeChangedOrConfirmedAgain()
    {
        var dialog = new NumberInputDialog(Currency.Huf);
        dialog.AppendDigit(5);
        dialog.Confirm();

        Assert.True(dialog.IsConfirmed);
        Assert.Throws<InvalidOperationException>(() => dialog.AppendDigit(1));
        Assert.Throws<InvalidOperationException>(() => dialog.Correct());
        Assert.Throws<InvalidOperationException>(() => dialog.Confirm());
    }

    [Fact]
    public void StateMachineDoesNotApproveAmountUntilConfirmation()
    {
        var stateMachine = StartAmountEntry(Currency.Huf);

        Assert.True(stateMachine.InputAmountDigit(4));
        Assert.True(stateMachine.InputAmountDigit(2));
        Assert.Equal("42", stateMachine.DayOpeningDraft!.RawInput);
        Assert.Equal("Összeg:", stateMachine.DisplayLines[0].Text.Trim());
        Assert.Equal("42", stateMachine.DisplayLines[^1].Text.Trim());
        Assert.Empty(stateMachine.DayOpeningDraft.Entries);

        Assert.True(stateMachine.ApproveDayOpeningAmount());
        Assert.False(stateMachine.ApproveDayOpeningAmount());
        Assert.False(stateMachine.InputAmountDigit(3));
        Assert.False(stateMachine.CorrectAmountInput());

        var entry = Assert.Single(stateMachine.DayOpeningDraft.Entries);
        Assert.Equal(CashAmount.Huf(42), entry.Amount);
    }

    [Fact]
    public void EurSelectionIsUsedWhenApprovingAmount()
    {
        var stateMachine = StartAmountEntry(Currency.Eur);
        stateMachine.InputAmountDigit(1);
        stateMachine.InputAmountDecimalSeparator();
        stateMachine.InputAmountDigit(5);

        Assert.True(stateMachine.ApproveDayOpeningAmount());

        var entry = Assert.Single(stateMachine.DayOpeningDraft!.Entries);
        Assert.Equal(Currency.Eur, entry.Amount.Currency);
        Assert.Equal(1.5m, entry.Amount.Value);
    }

    [Fact]
    public void HufMaximumAmountIsAccepted()
    {
        var stateMachine = StartAmountEntry(Currency.Huf);
        InputDigits(stateMachine, "10000000");

        Assert.True(stateMachine.ApproveDayOpeningAmount());

        var entry = Assert.Single(stateMachine.DayOpeningDraft!.Entries);
        Assert.Equal(10_000_000m, entry.Amount.Value);
    }

    [Fact]
    public void HufAmountAboveMaximumRaisesSpecificLimitExceptionWithoutSaving()
    {
        var stateMachine = StartAmountEntry(Currency.Huf);
        InputDigits(stateMachine, "10000001");

        var exception = Assert.Throws<AmountLimitExceededException>(
            () => stateMachine.ApproveDayOpeningAmount());

        Assert.Equal(AmountLimitExceededException.UserMessage, exception.Message);
        Assert.Empty(stateMachine.DayOpeningDraft!.Entries);
        Assert.False(stateMachine.AmountInputDialog!.IsConfirmed);
    }

    [Fact]
    public void EurMaximumAmountIsAccepted()
    {
        var stateMachine = StartAmountEntry(Currency.Eur);
        InputDigits(stateMachine, "10000000");
        Assert.True(stateMachine.InputAmountDecimalSeparator());
        Assert.True(stateMachine.InputAmountDigit(0));
        Assert.True(stateMachine.InputAmountDigit(0));

        Assert.True(stateMachine.ApproveDayOpeningAmount());

        var entry = Assert.Single(stateMachine.DayOpeningDraft!.Entries);
        Assert.Equal(10_000_000m, entry.Amount.Value);
    }

    [Fact]
    public void EurAmountAboveMaximumRaisesSpecificLimitExceptionWithoutSaving()
    {
        var stateMachine = StartAmountEntry(Currency.Eur);
        InputDigits(stateMachine, "10000000");
        Assert.True(stateMachine.InputAmountDecimalSeparator());
        Assert.True(stateMachine.InputAmountDigit(0));
        Assert.True(stateMachine.InputAmountDigit(1));

        var exception = Assert.Throws<AmountLimitExceededException>(
            () => stateMachine.ApproveDayOpeningAmount());

        Assert.Equal(AmountLimitExceededException.UserMessage, exception.Message);
        Assert.Empty(stateMachine.DayOpeningDraft!.Entries);
        Assert.False(stateMachine.AmountInputDialog!.IsConfirmed);
    }

    private static void InputDigits(RegisterStateMachine stateMachine, string digits)
    {
        foreach (var character in digits)
        {
            Assert.True(stateMachine.InputAmountDigit(character - '0'));
        }
    }

    private static void InputDigits(NumberInputDialog dialog, string digits)
    {
        foreach (var character in digits)
        {
            Assert.True(dialog.AppendDigit(character - '0'));
        }
    }

    private static RegisterStateMachine StartAmountEntry(Currency currency)
    {
        var stateMachine = new RegisterStateMachine();
        stateMachine.HoldPowerKey();
        Assert.True(stateMachine.ActivateCurrentSelection());
        Assert.True(stateMachine.ActivateCurrentSelection());
        if (currency == Currency.Eur)
        {
            stateMachine.MoveSelectionDown();
        }

        Assert.True(stateMachine.ActivateCurrentSelection());
        return stateMachine;
    }
}
