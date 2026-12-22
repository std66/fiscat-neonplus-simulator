using System.Globalization;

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
    private static readonly IReadOnlyList<RegisterDisplayLine> IdleSalesDisplay =
        Array.AsReadOnly(new[]
        {
            new RegisterDisplayLine(FormatLine($"Pénztáros:{CashierName}"), false),
            new RegisterDisplayLine(FormatLine(string.Empty), false),
            new RegisterDisplayLine(FormatLine(string.Empty), false),
            new RegisterDisplayLine(FormatLine("0".PadLeft(DisplayColumns)), false)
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
    private NumberInputDialog? _saleAmountInputDialog;
    private IReadOnlyList<RegisterDisplayLine>? _menuFeedback;
    private bool _showSubtotal;
    private bool _lastOperationWasSubtotal;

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
    public NumberInputDialog? CurrentAmountInputDialog =>
        State == RegisterState.DayOpeningAmountEntry ? _amountInputDialog :
        State == RegisterState.SaleAmountEntry ? _saleAmountInputDialog : null;
    public OpenBusinessDay? ActiveBusinessDay => _businessDayRegistry.ActiveDay;
    public SaleRecord? ActiveSale => ActiveBusinessDay?.CurrentSale;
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
            RegisterState.SaleAmountEntry => CreateSaleAmountEntryDisplay(),
            RegisterState.Normal => CreateNormalDisplay(),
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
        _showSubtotal = false;
        _lastOperationWasSubtotal = false;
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

    public bool InputSaleAmountDigit(int digit)
    {
        if (State == RegisterState.Normal && !BeginSaleAmountEntry())
        {
            return false;
        }

        if (State != RegisterState.SaleAmountEntry ||
            _saleAmountInputDialog is null ||
            !_saleAmountInputDialog.AppendDigit(digit))
        {
            return false;
        }

        return true;
    }

    public bool InputSaleAmountDoubleZero()
    {
        if (State == RegisterState.Normal && !BeginSaleAmountEntry())
        {
            return false;
        }

        return State == RegisterState.SaleAmountEntry &&
            _saleAmountInputDialog is not null &&
            _saleAmountInputDialog.AppendDoubleZero();
    }

    public bool CorrectSaleAmountInput()
    {
        return State == RegisterState.SaleAmountEntry &&
            _saleAmountInputDialog is not null &&
            _saleAmountInputDialog.Correct();
    }

    public bool RegisterSaleItem(int collectorNumber)
    {
        if (collectorNumber is < 1 or > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(collectorNumber));
        }

        if (State == RegisterState.Normal)
        {
            var sale = ActiveBusinessDay?.CurrentSale;
            if (sale is null || sale.Items[^1].CollectorNumber != collectorNumber)
            {
                return false;
            }

            AppendSaleItem(new SaleItem(collectorNumber, sale.Items[^1].Amount));
            return true;
        }

        if (State != RegisterState.SaleAmountEntry || _saleAmountInputDialog is null)
        {
            return false;
        }

        var amountValue = decimal.Parse(
            _saleAmountInputDialog.RawInput,
            NumberStyles.None,
            CultureInfo.InvariantCulture);
        var amount = CashAmount.Create(Currency.Huf, amountValue);
        if (ActiveBusinessDay?.CurrentSale is { } currentSale &&
            currentSale.Subtotal.Value + amount.Value > CashAmount.MaximumAmount)
        {
            throw new AmountLimitExceededException();
        }

        amount = _saleAmountInputDialog.Confirm();
        AppendSaleItem(new SaleItem(collectorNumber, amount));
        _saleAmountInputDialog = null;
        State = RegisterState.Normal;
        return true;
    }

    public bool CompleteSale(SalePaymentMethod paymentMethod)
    {
        if (!Enum.IsDefined(paymentMethod))
        {
            throw new ArgumentOutOfRangeException(nameof(paymentMethod));
        }

        if (State != RegisterState.Normal ||
            ActiveBusinessDay is not { CurrentSale: { } sale } day)
        {
            return false;
        }

        var closedAt = GetBusinessTime();
        var completedSale = sale.Complete(paymentMethod, closedAt, sale.Receipt);
        var receipt = SaleReceiptGenerator.GenerateCompleted(
            completedSale,
            day.OpeningNumber,
            day.Cashier);
        completedSale = completedSale.WithReceipt(receipt);
        if (!_businessDayRegistry.TryUpdateSale(completedSale))
        {
            throw new InvalidOperationException("Az értékesítés lezárása nem sikerült.");
        }

        _showSubtotal = false;
        _lastOperationWasSubtotal = false;
        return true;
    }

    public bool ShowSubtotal()
    {
        if (State != RegisterState.Normal)
        {
            return false;
        }

        if (_lastOperationWasSubtotal)
        {
            return false;
        }

        var sale = ActiveBusinessDay?.CurrentSale;
        if (sale is not null)
        {
            var receipt = SaleReceiptGenerator.AppendSubtotal(
                sale.Receipt,
                sale.Subtotal.Value);
            var updatedSale = sale.WithReceipt(receipt);
            if (!_businessDayRegistry.TryUpdateSale(updatedSale))
            {
                throw new InvalidOperationException("A részösszeg rögzítése nem sikerült.");
            }
        }

        _showSubtotal = true;
        _lastOperationWasSubtotal = true;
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
        var openedAt = GetBusinessTime();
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
        _saleAmountInputDialog = null;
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

    private IReadOnlyList<RegisterDisplayLine> CreateSaleAmountEntryDisplay()
    {
        var amount = _saleAmountInputDialog?.DisplayValue
            ?? throw new InvalidOperationException("Az árbevitelhez nincs aktív beviteli dialógus.");
        if (amount.Length > DisplayColumns)
        {
            amount = amount[^DisplayColumns..];
        }

        var lines = new[]
        {
            FormatLine($"Pénztáros:{CashierName}"),
            FormatLine(string.Empty),
            FormatLine(string.Empty),
            FormatLine(amount.PadLeft(DisplayColumns))
        };
        return Array.AsReadOnly(lines.Select(line => new RegisterDisplayLine(line, false)).ToArray());
    }

    private IReadOnlyList<RegisterDisplayLine> CreateNormalDisplay()
    {
        if (_showSubtotal)
        {
            var subtotalSale = ActiveBusinessDay?.CurrentSale;
            var amount = subtotalSale?.Subtotal.Value
                ?? 0m;
            var amountText = $"{amount.ToString("#,##0", CultureInfo.InvariantCulture).Replace(',', ' ')}Ft";
            var subtotalRecentItems = subtotalSale?.Items.TakeLast(2).ToArray()
                ?? Array.Empty<SaleItem>();
            var subtotalEmptyLineCount = 2 - subtotalRecentItems.Length;
            var subtotalLines = Enumerable.Repeat(
                    new RegisterDisplayLine(FormatLine(string.Empty), false),
                    subtotalEmptyLineCount)
                .Concat(subtotalRecentItems.Select(item =>
                    new RegisterDisplayLine(FormatSaleDisplayLine(item), false)))
                .Concat(new[]
                {
                    new RegisterDisplayLine(FormatLine("Részösszeg:"), false),
                    new RegisterDisplayLine(FormatLine(amountText.PadLeft(DisplayColumns)), false)
                })
                .ToArray();
            return Array.AsReadOnly(subtotalLines);
        }

        if (ActiveBusinessDay?.CurrentSale is not { } sale)
        {
            return IdleSalesDisplay;
        }

        var recentItems = sale.Items.TakeLast(DisplayRows).ToArray();
        var emptyLineCount = DisplayRows - recentItems.Length;
        var lines = Enumerable.Repeat(
                new RegisterDisplayLine(FormatLine(string.Empty), false),
                emptyLineCount)
            .Concat(recentItems.Select(item =>
                new RegisterDisplayLine(FormatSaleDisplayLine(item), false)))
            .ToArray();
        return Array.AsReadOnly(lines);
    }

    private bool BeginSaleAmountEntry()
    {
        if (State != RegisterState.Normal || ActiveBusinessDay is null)
        {
            return false;
        }

        _showSubtotal = false;
        _saleAmountInputDialog = new NumberInputDialog(Currency.Huf);
        State = RegisterState.SaleAmountEntry;
        return true;
    }

    private void AppendSaleItem(SaleItem item)
    {
        var day = ActiveBusinessDay
            ?? throw new InvalidOperationException("Értékesítéshez nyitott nap szükséges.");
        var currentSale = day.CurrentSale;
        var items = currentSale is null
            ? new[] { item }
            : currentSale.Items.Append(item).ToArray();
        var receipt = currentSale is null
            ? SaleReceiptGenerator.GenerateOpen(items)
            : SaleReceiptGenerator.AppendOpenItem(currentSale.Receipt, item);
        var updatedSale = currentSale is null
            ? new SaleRecord(
                Guid.NewGuid(),
                day.Sales.Count + 1,
                GetBusinessTime(),
                items,
                receipt)
            : currentSale.WithItems(items, receipt);
        var saved = currentSale is null
            ? _businessDayRegistry.TryStartSale(updatedSale)
            : _businessDayRegistry.TryUpdateSale(updatedSale);
        if (!saved)
        {
            throw new InvalidOperationException("A tétel rögzítése nem sikerült.");
        }

        _showSubtotal = false;
        _lastOperationWasSubtotal = false;
    }

    private DateTimeOffset GetBusinessTime()
    {
        return TimeZoneInfo.ConvertTime(_timeProvider.GetUtcNow(), BusinessTimeZone);
    }

    private static string FormatSaleDisplayLine(SaleItem item)
    {
        var collectorLabel = $"GYŰJTŐ{item.CollectorNumber}";
        var amountWidth = DisplayColumns - collectorLabel.Length;
        var amount = item.Amount.Value
            .ToString("#,##0", CultureInfo.InvariantCulture)
            .Replace(',', ' ') + "Ft";
        if (amount.Length > amountWidth)
        {
            amount = item.Amount.Value.ToString("0", CultureInfo.InvariantCulture);
        }

        return $"{collectorLabel}{amount.PadLeft(amountWidth)}";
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
