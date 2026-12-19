namespace FisCatNeonSimulator.Core;

public sealed class ConfirmationDialog
{
    private const int OptionWidth = RegisterStateMachine.DisplayColumns / 2;
    private readonly MenuDialog _answers = new(
        new[] { "Igen", "Nem" },
        visibleItemCount: 2);
    private readonly IReadOnlyList<string> _promptLines;
    private ConfirmationAnswer? _confirmedAnswer;

    public ConfirmationDialog(
        string prompt,
        ConfirmationAnswer defaultAnswer = ConfirmationAnswer.Yes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        if (!Enum.IsDefined(defaultAnswer))
        {
            throw new ArgumentOutOfRangeException(nameof(defaultAnswer));
        }

        Prompt = prompt;
        _promptLines = Array.AsReadOnly(WrapPrompt(prompt));
        if (defaultAnswer == ConfirmationAnswer.No)
        {
            _answers.MoveSelectionDown();
        }
    }

    public string Prompt { get; }

    public ConfirmationAnswer SelectedAnswer =>
        _answers.SelectedItemIndex == 0
            ? ConfirmationAnswer.Yes
            : ConfirmationAnswer.No;

    public ConfirmationAnswer? ConfirmedAnswer => _confirmedAnswer;

    public IReadOnlyList<ConfirmationDialogOption> Options => Array.AsReadOnly(
        _answers.Items
            .Select((label, index) => new ConfirmationDialogOption(
                index == 0 ? ConfirmationAnswer.Yes : ConfirmationAnswer.No,
                label,
                index * OptionWidth,
                OptionWidth,
                index == _answers.SelectedItemIndex))
            .ToArray());

    public IReadOnlyList<RegisterDisplayLine> DisplayLines
    {
        get
        {
            var lines = _promptLines
                .Select(line => new RegisterDisplayLine(line, false))
                .ToList();
            var optionLine = Options
                .Select(option => option.Label.PadRight(option.Width))
                .Aggregate(string.Concat);
            var selectedOption = Options.Single(option => option.IsSelected);
            lines.Add(new RegisterDisplayLine(
                optionLine,
                false,
                selectedOption.StartColumn,
                selectedOption.Width));
            return Array.AsReadOnly(lines.ToArray());
        }
    }

    public void MoveSelectionUp()
    {
        EnsureNotConfirmed();
        _answers.MoveSelectionUp();
    }

    public void MoveSelectionDown()
    {
        EnsureNotConfirmed();
        _answers.MoveSelectionDown();
    }

    public ConfirmationAnswer Confirm()
    {
        EnsureNotConfirmed();
        _confirmedAnswer = SelectedAnswer;
        return _confirmedAnswer.Value;
    }

    private void EnsureNotConfirmed()
    {
        if (_confirmedAnswer.HasValue)
        {
            throw new InvalidOperationException("A jóváhagyott dialógus már nem módosítható.");
        }
    }

    private static string[] WrapPrompt(string prompt)
    {
        var words = prompt.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var lines = new List<string>(RegisterStateMachine.DisplayRows - 1);
        var currentLine = string.Empty;

        foreach (var word in words)
        {
            if (word.Length > RegisterStateMachine.DisplayColumns)
            {
                throw new ArgumentException("A kérdés szava nem fér el a kijelző egy sorában.", nameof(prompt));
            }

            var candidate = currentLine.Length == 0 ? word : $"{currentLine} {word}";
            if (candidate.Length <= RegisterStateMachine.DisplayColumns)
            {
                currentLine = candidate;
                continue;
            }

            lines.Add(currentLine.PadRight(RegisterStateMachine.DisplayColumns));
            if (lines.Count >= RegisterStateMachine.DisplayRows - 1)
            {
                throw new ArgumentException("A kérdés nem fér el a kijelző első három sorában.", nameof(prompt));
            }

            currentLine = word;
        }

        if (currentLine.Length > 0)
        {
            lines.Add(currentLine.PadRight(RegisterStateMachine.DisplayColumns));
        }

        return lines
            .Concat(Enumerable.Repeat(new string(' ', RegisterStateMachine.DisplayColumns), RegisterStateMachine.DisplayRows - 1))
            .Take(RegisterStateMachine.DisplayRows - 1)
            .ToArray();
    }
}

public sealed record ConfirmationDialogOption(
    ConfirmationAnswer Answer,
    string Label,
    int StartColumn,
    int Width,
    bool IsSelected);
