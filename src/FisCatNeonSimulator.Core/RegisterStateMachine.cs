namespace FisCatNeonSimulator.Core;

public sealed class RegisterStateMachine
{
    public const int DisplayColumns = 16;
    public const int DisplayRows = 4;
    public const string CashierName = "TESZT";
    public const string InitialNoWarningMessage =
        "A pénztárgép lehetővé teszi a 0 váltópénzzel történő napnyitást, de ez a törvények szerint illegális.";
    private static readonly TimeZoneInfo BusinessTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Budapest");
    private static readonly IReadOnlyList<RegisterDisplayLine> NormalDisplay =
        Array.AsReadOnly(new[]
        {
            new RegisterDisplayLine(FormatLine("TESZT"), false),
            new RegisterDisplayLine(FormatLine("FORINT"), false),
            new RegisterDisplayLine(FormatLine(string.Empty), false),
            new RegisterDisplayLine(FormatLine(string.Empty), false)
        });

    private static readonly IReadOnlyList<RegisterDisplayLine> PoweredOffDisplay =
        Array.AsReadOnly(Enumerable
            .Repeat(new RegisterDisplayLine(new string(' ', DisplayColumns), false), DisplayRows)
            .ToArray());

    private readonly MenuDialog _startupMenu = new(
        new[] { "Napnyitás", "P mód", "S mód", "Infó", "Újraindítás" },
        DisplayRows);
    private readonly string[] _currencyMenuItems = ["HUF", "EUR"];
    private readonly BusinessDayRegistry _businessDayRegistry;
    private readonly TimeProvider _timeProvider;
    private DayOpeningDraft? _dayOpeningDraft;
    private ConfirmationDialog? _confirmationDialog;
    private MenuDialog? _currencyMenu;
    private NumberInputDialog? _amountInputDialog;
    private IReadOnlyList<RegisterDisplayLine>? _menuFeedback;

    public RegisterStateMachine(
        BusinessDayRegistry? businessDayRegistry = null,
        TimeProvider? timeProvider = null)
    {
        _businessDayRegistry = businessDayRegistry ?? new BusinessDayRegistry();
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public RegisterState State { get; private set; } = RegisterState.PoweredOff;

    public int SelectedMenuItemIndex => _startupMenu.SelectedItemIndex;
    public bool IsRestartSelected =>
        State == RegisterState.StartupMenu &&
        _startupMenu.SelectedItemIndex == _startupMenu.Items.Count - 1;
    public DayOpeningDraft? DayOpeningDraft => _dayOpeningDraft;
    public ConfirmationDialog? ConfirmationDialog => _confirmationDialog;
    public NumberInputDialog? AmountInputDialog => _amountInputDialog;
    public OpenBusinessDay? ActiveBusinessDay => _businessDayRegistry.ActiveDay;
    public bool ShouldWarnAboutSkippedChange =>
        State == RegisterState.DayOpeningConfirmation &&
        _dayOpeningDraft?.Step == DayOpeningStep.RegisterChangePrompt &&
        _confirmationDialog?.SelectedAnswer == ConfirmationAnswer.No;

    public IReadOnlyList<RegisterDisplayLine> DisplayLines =>
        State switch
        {
            RegisterState.PoweredOff or RegisterState.Restarting => PoweredOffDisplay,
            RegisterState.DayOpeningConfirmation => _confirmationDialog!.DisplayLines,
            RegisterState.DayOpeningCurrencySelection => _currencyMenu!.VisibleItems
                .Select(item => new RegisterDisplayLine(FormatLine(item.Text), item.IsSelected))
                .ToArray(),
            RegisterState.DayOpeningAmountEntry => CreateAmountEntryDisplay(),
            RegisterState.Normal => NormalDisplay,
            RegisterState.StartupMenu when _menuFeedback is not null => _menuFeedback,
            _ => _startupMenu.VisibleItems
                .Select(item => new RegisterDisplayLine(
                    FormatLine(item.Text),
                    item.IsSelected))
                .ToArray()
        };

    public void HoldPowerKey()
    {
        if (State == RegisterState.Restarting)
        {
            return;
        }

        if (IsDayOpeningInProgress())
        {
            CancelDayOpening();
            return;
        }

        State = State == RegisterState.PoweredOff ? RegisterState.StartupMenu : RegisterState.PoweredOff;
        _menuFeedback = null;
        _startupMenu.ResetSelection();
    }

    public void MoveSelectionUp()
    {
        if (State == RegisterState.DayOpeningConfirmation)
        {
            _confirmationDialog!.MoveSelectionUp();
        }
        else if (State == RegisterState.DayOpeningCurrencySelection)
        {
            _currencyMenu!.MoveSelectionUp();
        }
        else if (State == RegisterState.StartupMenu)
        {
            _menuFeedback = null;
            _startupMenu.MoveSelectionUp();
        }
    }

    public void MoveSelectionDown()
    {
        if (State == RegisterState.DayOpeningConfirmation)
        {
            _confirmationDialog!.MoveSelectionDown();
        }
        else if (State == RegisterState.DayOpeningCurrencySelection)
        {
            _currencyMenu!.MoveSelectionDown();
        }
        else if (State == RegisterState.StartupMenu)
        {
            _menuFeedback = null;
            _startupMenu.MoveSelectionDown();
        }
    }

    public bool ActivateSelectedMenuItem()
    {
        if (State != RegisterState.StartupMenu || _startupMenu.SelectedItemIndex != 0)
        {
            return false;
        }

        _menuFeedback = null;
        if (!_businessDayRegistry.TryBeginOpening(out _dayOpeningDraft))
        {
            _dayOpeningDraft = null;
            _confirmationDialog = null;
            _menuFeedback = CreateMenuFeedback(
                _businessDayRegistry.ActiveDayId.HasValue
                    ? "MÁR VAN NYITOTT NAP"
                    : "NAPNYITÁS FOLYAMATBAN");
            return false;
        }

        _confirmationDialog = new ConfirmationDialog("REGISZTRÁL VÁLTÓT?");
        State = RegisterState.DayOpeningConfirmation;
        return true;
    }

    public bool BeginRestart()
    {
        if (!IsRestartSelected)
        {
            return false;
        }

        State = RegisterState.Restarting;
        return true;
    }

    public bool CompleteRestart()
    {
        if (State != RegisterState.Restarting)
        {
            return false;
        }

        _menuFeedback = null;
        _startupMenu.ResetSelection();
        State = RegisterState.StartupMenu;
        return true;
    }

    public bool ActivateCurrentSelection()
    {
        return State switch
        {
            RegisterState.StartupMenu => ActivateSelectedMenuItem(),
            RegisterState.DayOpeningConfirmation => ConfirmDayOpeningAnswer(),
            RegisterState.DayOpeningCurrencySelection => SelectDayOpeningCurrency(),
            RegisterState.DayOpeningAmountEntry => ApproveDayOpeningAmount(),
            _ => false
        };
    }

    public bool ConfirmDayOpeningAnswer()
    {
        if (State != RegisterState.DayOpeningConfirmation ||
            _dayOpeningDraft is null ||
            _confirmationDialog is null)
        {
            return false;
        }

        var answer = _confirmationDialog.Confirm();
        _dayOpeningDraft.SelectAnswer(answer);
        if (answer == ConfirmationAnswer.No)
        {
            return FinalizeDayOpening();
        }

        _dayOpeningDraft.SetStep(DayOpeningStep.SelectCurrency);
        _currencyMenu = new MenuDialog(_currencyMenuItems, DisplayRows);
        State = RegisterState.DayOpeningCurrencySelection;
        return true;
    }

    public bool SelectDayOpeningCurrency()
    {
        if (State != RegisterState.DayOpeningCurrencySelection ||
            _dayOpeningDraft is null ||
            _currencyMenu is null)
        {
            return false;
        }

        var currency = _currencyMenu.SelectedItemIndex switch
        {
            0 => Currency.Huf,
            1 => Currency.Eur,
            _ => throw new InvalidOperationException("A pénznemlista érvénytelen kijelölést tartalmaz.")
        };

        _dayOpeningDraft.SelectCurrency(currency);
        _dayOpeningDraft.SetStep(DayOpeningStep.EnterAmount);
        _currencyMenu = null;
        _amountInputDialog = new NumberInputDialog(currency);
        _dayOpeningDraft.SetRawInput(_amountInputDialog.RawInput);
        State = RegisterState.DayOpeningAmountEntry;
        return true;
    }

    public bool InputAmountDigit(int digit)
    {
        if (State != RegisterState.DayOpeningAmountEntry ||
            _amountInputDialog is null ||
            _amountInputDialog.IsConfirmed ||
            !_amountInputDialog.AppendDigit(digit))
        {
            return false;
        }

        _dayOpeningDraft!.SetRawInput(_amountInputDialog.RawInput);
        return true;
    }

    public bool InputAmountDoubleZero()
    {
        if (State != RegisterState.DayOpeningAmountEntry ||
            _amountInputDialog is null ||
            _amountInputDialog.IsConfirmed ||
            !_amountInputDialog.AppendDoubleZero())
        {
            return false;
        }

        _dayOpeningDraft!.SetRawInput(_amountInputDialog.RawInput);
        return true;
    }

    public bool InputAmountDecimalSeparator()
    {
        if (State != RegisterState.DayOpeningAmountEntry ||
            _amountInputDialog is null ||
            _amountInputDialog.IsConfirmed ||
            !_amountInputDialog.AppendDecimalSeparator())
        {
            return false;
        }

        _dayOpeningDraft!.SetRawInput(_amountInputDialog.RawInput);
        return true;
    }

    public bool CorrectAmountInput()
    {
        if (State != RegisterState.DayOpeningAmountEntry ||
            _amountInputDialog is null ||
            _amountInputDialog.IsConfirmed ||
            !_amountInputDialog.Correct())
        {
            return false;
        }

        _dayOpeningDraft!.SetRawInput(_amountInputDialog.RawInput);
        return true;
    }

    public bool ApproveDayOpeningAmount()
    {
        if (State != RegisterState.DayOpeningAmountEntry ||
            _dayOpeningDraft is null ||
            _amountInputDialog is null ||
            _amountInputDialog.IsConfirmed)
        {
            return false;
        }

        var amount = _amountInputDialog.Confirm();
        _dayOpeningDraft.ApproveEntry(amount);
        _dayOpeningDraft.SetStep(DayOpeningStep.RegisterAnotherPrompt);
        _amountInputDialog = null;
        _confirmationDialog = new ConfirmationDialog("REGISZTRÁL MÉG VÁLTÓT?");
        State = RegisterState.DayOpeningConfirmation;
        return true;
    }

    private bool FinalizeDayOpening()
    {
        var draft = _dayOpeningDraft
            ?? throw new InvalidOperationException("Nincs véglegesíthető napnyitás.");
        draft.SetStep(DayOpeningStep.Finalizing);
        var openedAt = TimeZoneInfo.ConvertTime(_timeProvider.GetUtcNow(), BusinessTimeZone);
        var businessDate = DateOnly.FromDateTime(openedAt.DateTime);
        var receipt = DayOpeningReceiptGenerator.Generate(draft, openedAt);
        if (!_businessDayRegistry.TryFinalize(
                draft,
                businessDate,
                openedAt,
                CashierName,
                receipt,
                out _))
        {
            throw new InvalidOperationException("A napnyitás véglegesítése nem sikerült.");
        }

        _confirmationDialog = null;
        _currencyMenu = null;
        _amountInputDialog = null;
        State = RegisterState.Normal;
        return true;
    }

    public bool CancelDayOpening()
    {
        if (!IsDayOpeningInProgress() || _dayOpeningDraft is null)
        {
            return false;
        }

        var cancelled = _businessDayRegistry.CancelOpening(_dayOpeningDraft);
        if (!cancelled)
        {
            return false;
        }

        _dayOpeningDraft = null;
        _confirmationDialog = null;
        _currencyMenu = null;
        _amountInputDialog = null;
        _menuFeedback = null;
        _startupMenu.ResetSelection();
        State = RegisterState.StartupMenu;
        return true;
    }

    private bool IsDayOpeningInProgress()
    {
        return State is RegisterState.DayOpeningConfirmation
            or RegisterState.DayOpeningCurrencySelection
            or RegisterState.DayOpeningAmountEntry;
    }

    private IReadOnlyList<RegisterDisplayLine> CreateAmountEntryDisplay()
    {
        var amount = _amountInputDialog?.DisplayValue
            ?? throw new InvalidOperationException("Az összegbevitelhez nincs aktív beviteli dialógus.");
        if (amount.Length > DisplayColumns)
        {
            amount = amount[^DisplayColumns..];
        }

        var lines = new[]
        {
            FormatLine("Összeg:"),
            FormatLine(string.Empty),
            FormatLine(string.Empty),
            FormatLine(amount.PadLeft(DisplayColumns))
        };
        return Array.AsReadOnly(lines.Select(line => new RegisterDisplayLine(line, false)).ToArray());
    }

    private static IReadOnlyList<RegisterDisplayLine> CreateMenuFeedback(string message)
    {
        var lines = new[]
        {
            FormatLine(message[..Math.Min(message.Length, DisplayColumns)]),
            FormatLine(message.Length > DisplayColumns ? message[DisplayColumns..] : string.Empty),
            FormatLine(string.Empty),
            FormatLine(string.Empty)
        };
        return Array.AsReadOnly(lines.Select(line => new RegisterDisplayLine(line, false)).ToArray());
    }

    private static string FormatLine(string text)
    {
        return text.PadRight(DisplayColumns);
    }
}
