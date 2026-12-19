using FisCatNeonSimulator.Core;

namespace FisCatNeonSimulator.Tests;

public class ConfirmationDialogTests
{
    [Theory]
    [InlineData("REGISZTRÁL VÁLTÓT?")]
    [InlineData("REGISZTRÁL MÉG VÁLTÓT?")]
    public void StartsWithYesSelectedAndDisplaysThePromptAndBothOptions(string prompt)
    {
        var dialog = new ConfirmationDialog(prompt);

        Assert.Equal(ConfirmationAnswer.Yes, dialog.SelectedAnswer);
        Assert.Equal(
            new[] { ConfirmationAnswer.Yes, ConfirmationAnswer.No },
            dialog.Options.Select(option => option.Answer));
        Assert.Equal(
            new[] { "Igen", "Nem" },
            dialog.Options.Select(option => option.Label));
        Assert.True(dialog.Options[0].IsSelected);
        Assert.False(dialog.Options[1].IsSelected);
        Assert.Equal(0, dialog.Options[0].StartColumn);
        Assert.Equal(8, dialog.Options[1].StartColumn);
        Assert.All(dialog.Options, option => Assert.Equal(8, option.Width));

        Assert.Equal(RegisterStateMachine.DisplayRows, dialog.DisplayLines.Count);
        Assert.All(dialog.DisplayLines, line =>
            Assert.Equal(RegisterStateMachine.DisplayColumns, line.Text.Length));
        Assert.All(dialog.DisplayLines.Take(3), line =>
        {
            Assert.Null(line.SelectionStart);
            Assert.Equal(0, line.SelectionLength);
        });
        Assert.Equal(prompt, string.Join(" ", dialog.DisplayLines.Take(3)
            .Select(line => line.Text.Trim())
            .Where(line => line.Length > 0)));
        Assert.Equal("Igen    Nem     ", dialog.DisplayLines[^1].Text);
        Assert.False(dialog.DisplayLines[^1].IsSelected);
        Assert.Equal(0, dialog.DisplayLines[^1].SelectionStart);
        Assert.Equal(8, dialog.DisplayLines[^1].SelectionLength);

        dialog.MoveSelectionDown();

        Assert.Equal(8, dialog.DisplayLines[^1].SelectionStart);
    }

    [Fact]
    public void AllowsNoToBeTheConfiguredDefaultAnswer()
    {
        var dialog = new ConfirmationDialog("Folytatja?", ConfirmationAnswer.No);

        Assert.Equal(ConfirmationAnswer.No, dialog.SelectedAnswer);
        Assert.False(dialog.Options[0].IsSelected);
        Assert.True(dialog.Options[1].IsSelected);
    }

    [Fact]
    public void MovesSelectionBetweenAnswersWithoutWrapping()
    {
        var dialog = new ConfirmationDialog("Folytatja?");

        dialog.MoveSelectionUp();
        Assert.Equal(ConfirmationAnswer.Yes, dialog.SelectedAnswer);

        dialog.MoveSelectionDown();
        Assert.Equal(ConfirmationAnswer.No, dialog.SelectedAnswer);
        Assert.True(dialog.Options[1].IsSelected);

        dialog.MoveSelectionDown();
        Assert.Equal(ConfirmationAnswer.No, dialog.SelectedAnswer);

        dialog.MoveSelectionUp();
        Assert.Equal(ConfirmationAnswer.Yes, dialog.SelectedAnswer);
    }

    [Fact]
    public void ConfirmReturnsSelectedAnswerAndPreventsFurtherChanges()
    {
        var dialog = new ConfirmationDialog("Folytatja?");
        dialog.MoveSelectionDown();

        Assert.Equal(ConfirmationAnswer.No, dialog.Confirm());
        Assert.Equal(ConfirmationAnswer.No, dialog.ConfirmedAnswer);
        Assert.Throws<InvalidOperationException>(dialog.MoveSelectionUp);
        Assert.Throws<InvalidOperationException>(dialog.MoveSelectionDown);
        Assert.Throws<InvalidOperationException>(() => dialog.Confirm());
    }

    [Fact]
    public void WrapsPromptAcrossThreeDisplayRows()
    {
        var dialog = new ConfirmationDialog("Első kérdés sora Második kérdés Harmadik");

        Assert.Equal(
            new[]
            {
                "Első kérdés sora",
                "Második kérdés",
                "Harmadik"
            },
            dialog.DisplayLines.Take(3).Select(line => line.Text.Trim()));
    }

    [Fact]
    public void RejectsPromptThatCannotFitOnDisplay()
    {
        Assert.Throws<ArgumentException>(() =>
            new ConfirmationDialog("Ez a kérdés túl sok szöveget tartalmaz, hogy elférjen a kijelző első három sorában"));
        Assert.Throws<ArgumentException>(() => new ConfirmationDialog("szóköz nélküli-hosszú-szövegszakasz"));
        Assert.Throws<ArgumentException>(() => new ConfirmationDialog(" "));
    }
}
