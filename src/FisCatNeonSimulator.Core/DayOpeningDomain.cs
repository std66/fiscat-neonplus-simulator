namespace FisCatNeonSimulator.Core;

public enum DayOpeningStep
{
    RegisterChangePrompt,
    SelectCurrency,
    EnterAmount,
    RegisterAnotherPrompt,
    Finalizing,
    Completed,
    Cancelled
}

public enum ConfirmationAnswer
{
    Yes,
    No
}

public enum ChangeRegistrationFact
{
    Skipped,
    Registered
}

public enum OpeningMode
{
    Forint,
    Euro
}

public enum BusinessDayStatus
{
    Open,
    Closed
}

public sealed record ChangeEntry
{
    public ChangeEntry(CashAmount amount)
        : this(Guid.NewGuid(), amount)
    {
    }

    public ChangeEntry(Guid id, CashAmount amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        if (id == Guid.Empty)
        {
            throw new ArgumentException("A bejegyzés azonosítója nem lehet üres.", nameof(id));
        }

        Id = id;
        Amount = amount;
    }

    public Guid Id { get; }
    public CashAmount Amount { get; }
}

public sealed class DayOpeningDraft
{
    private readonly object _syncRoot = new();
    private readonly List<ChangeEntry> _entries = new();
    private DayOpeningStep _step = DayOpeningStep.RegisterChangePrompt;
    private ConfirmationAnswer _selectedAnswer = ConfirmationAnswer.Yes;
    private Currency _selectedCurrency = Currency.Huf;
    private string _rawInput = string.Empty;

    public DayOpeningDraft()
    {
        Id = Guid.NewGuid();
    }

    public Guid Id { get; }

    public DayOpeningStep Step
    {
        get
        {
            lock (_syncRoot)
            {
                return _step;
            }
        }
    }

    public ConfirmationAnswer SelectedAnswer
    {
        get
        {
            lock (_syncRoot)
            {
                return _selectedAnswer;
            }
        }
    }

    public Currency SelectedCurrency
    {
        get
        {
            lock (_syncRoot)
            {
                return _selectedCurrency;
            }
        }
    }

    public string RawInput
    {
        get
        {
            lock (_syncRoot)
            {
                return _rawInput;
            }
        }
    }

    public IReadOnlyList<ChangeEntry> Entries
    {
        get
        {
            lock (_syncRoot)
            {
                return Array.AsReadOnly(_entries.ToArray());
            }
        }
    }

    public bool IsCancelled => Step == DayOpeningStep.Cancelled;

    internal bool IsTerminal
    {
        get
        {
            var step = Step;
            return step is DayOpeningStep.Completed or DayOpeningStep.Cancelled;
        }
    }

    public void SetStep(DayOpeningStep step)
    {
        if (!Enum.IsDefined(step) || step is DayOpeningStep.Completed or DayOpeningStep.Cancelled)
        {
            throw new ArgumentOutOfRangeException(nameof(step), "A lezáró lépések csak a nyilvántartáson keresztül állíthatók be.");
        }

        lock (_syncRoot)
        {
            EnsureNotTerminal();
            _step = step;
        }
    }

    public void SelectAnswer(ConfirmationAnswer answer)
    {
        if (!Enum.IsDefined(answer))
        {
            throw new ArgumentOutOfRangeException(nameof(answer));
        }

        lock (_syncRoot)
        {
            EnsureNotTerminal();
            _selectedAnswer = answer;
        }
    }

    public void SelectCurrency(Currency currency)
    {
        if (!Enum.IsDefined(currency))
        {
            throw new ArgumentOutOfRangeException(nameof(currency));
        }

        lock (_syncRoot)
        {
            EnsureNotTerminal();
            _selectedCurrency = currency;
        }
    }

    public void SetRawInput(string rawInput)
    {
        ArgumentNullException.ThrowIfNull(rawInput);
        lock (_syncRoot)
        {
            EnsureNotTerminal();
            _rawInput = rawInput;
        }
    }

    public ChangeEntry ApproveEntry(CashAmount amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        lock (_syncRoot)
        {
            EnsureNotTerminal();
            var entry = new ChangeEntry(amount);
            _entries.Add(entry);
            return entry;
        }
    }

    public decimal GetTotal(Currency currency)
    {
        lock (_syncRoot)
        {
            return CashAmount.Sum(currency, _entries);
        }
    }

    public void Cancel()
    {
        lock (_syncRoot)
        {
            if (_step == DayOpeningStep.Completed)
            {
                throw new InvalidOperationException("A véglegesített napnyitás nem szakítható meg.");
            }

            _step = DayOpeningStep.Cancelled;
            _rawInput = string.Empty;
            _entries.Clear();
        }
    }

    public ChangeRegistrationFact GetRegistrationFact()
    {
        lock (_syncRoot)
        {
            return _entries.Count == 0
                ? ChangeRegistrationFact.Skipped
                : ChangeRegistrationFact.Registered;
        }
    }

    internal bool TryComplete(Action<ChangeEntry[], ChangeRegistrationFact> commit)
    {
        ArgumentNullException.ThrowIfNull(commit);

        lock (_syncRoot)
        {
            if (IsTerminal)
            {
                return false;
            }

            var entries = _entries.ToArray();
            var registrationFact = entries.Length == 0
                ? ChangeRegistrationFact.Skipped
                : ChangeRegistrationFact.Registered;
            commit(entries, registrationFact);
            _step = DayOpeningStep.Completed;
            _rawInput = string.Empty;
            return true;
        }
    }

    private void EnsureNotTerminal()
    {
        if (IsTerminal)
        {
            throw new InvalidOperationException("A lezárt napnyitási folyamat nem módosítható.");
        }
    }
}

public sealed record ReceiptSnapshot
{
    public ReceiptSnapshot(IEnumerable<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var lineArray = lines.ToArray();
        if (lineArray.Any(line => line is null))
        {
            throw new ArgumentException("A bizonylat sora nem lehet null.", nameof(lines));
        }

        Lines = Array.AsReadOnly(lineArray);
    }

    public IReadOnlyList<string> Lines { get; }

    public string Render() => string.Join(Environment.NewLine, Lines);
}

public sealed record OpenBusinessDay
{
    public OpenBusinessDay(
        Guid id,
        DateOnly businessDate,
        DateTimeOffset openedAt,
        string cashier,
        OpeningMode initialMode,
        IReadOnlyList<ChangeEntry> entries,
        ChangeRegistrationFact registrationFact,
        ReceiptSnapshot receipt,
        BusinessDayStatus status = BusinessDayStatus.Open,
        DateTimeOffset? closedAt = null,
        int openingNumber = 1,
        IReadOnlyList<SaleRecord>? sales = null)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("A nap azonosítója nem lehet üres.", nameof(id));
        }

        if (openingNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(openingNumber));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(cashier);
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(receipt);

        if (!Enum.IsDefined(initialMode) || !Enum.IsDefined(registrationFact) || !Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status), "A naprekord egy felsorolt állapotot és módot vár.");
        }

        if ((status == BusinessDayStatus.Open && closedAt.HasValue)
            || (status == BusinessDayStatus.Closed && (!closedAt.HasValue || closedAt.Value < openedAt)))
        {
            throw new ArgumentException("A lezárási időpontnak illeszkednie kell a nap állapotához.", nameof(closedAt));
        }

        var entryArray = entries.Select(entry =>
        {
            ArgumentNullException.ThrowIfNull(entry);
            return new ChangeEntry(entry.Id, entry.Amount);
        }).ToArray();

        if (entryArray.Select(entry => entry.Id).Distinct().Count() != entryArray.Length)
        {
            throw new ArgumentException("A váltóbejegyzések azonosítóinak egyedinek kell lenniük.", nameof(entries));
        }

        if ((registrationFact == ChangeRegistrationFact.Skipped) != (entryArray.Length == 0))
        {
            throw new ArgumentException("A regisztrálás ténye nem egyezik a váltóbejegyzésekkel.", nameof(registrationFact));
        }

        var saleArray = (sales ?? Array.Empty<SaleRecord>()).Select(sale =>
        {
            ArgumentNullException.ThrowIfNull(sale);
            return new SaleRecord(
                sale.Id,
                sale.Number,
                sale.OpenedAt,
                sale.Items,
                sale.Receipt,
                sale.PaymentMethod,
                sale.ClosedAt);
        }).ToArray();
        if (saleArray.Where((sale, index) => sale.Number != index + 1).Any() ||
            saleArray.Select(sale => sale.Id).Distinct().Count() != saleArray.Length ||
            saleArray.Count(sale => !sale.IsCompleted) > 1 ||
            saleArray.Take(Math.Max(0, saleArray.Length - 1)).Any(sale => !sale.IsCompleted) ||
            (status == BusinessDayStatus.Closed && saleArray.Any(sale => !sale.IsCompleted)))
        {
            throw new ArgumentException("Az értékesítések sorrendje vagy lezártsága érvénytelen.", nameof(sales));
        }

        Id = id;
        OpeningNumber = openingNumber;
        BusinessDate = businessDate;
        OpenedAt = openedAt;
        Cashier = cashier;
        InitialMode = initialMode;
        Entries = Array.AsReadOnly(entryArray);
        RegistrationFact = registrationFact;
        Receipt = new ReceiptSnapshot(receipt.Lines);
        Sales = Array.AsReadOnly(saleArray);
        Status = status;
        ClosedAt = closedAt;
    }

    public Guid Id { get; }
    public int OpeningNumber { get; }
    public DateOnly BusinessDate { get; }
    public DateTimeOffset OpenedAt { get; }
    public string Cashier { get; }
    public OpeningMode InitialMode { get; }
    public IReadOnlyList<ChangeEntry> Entries { get; }
    public ChangeRegistrationFact RegistrationFact { get; }
    public ReceiptSnapshot Receipt { get; }
    public IReadOnlyList<SaleRecord> Sales { get; }
    public SaleRecord? CurrentSale => Sales.LastOrDefault(sale => !sale.IsCompleted);
    public BusinessDayStatus Status { get; }
    public DateTimeOffset? ClosedAt { get; }

    public decimal GetTotal(Currency currency) => CashAmount.Sum(currency, Entries);

    internal OpenBusinessDay Close(DateTimeOffset closedAt) => new(
        Id,
        BusinessDate,
        OpenedAt,
        Cashier,
        InitialMode,
        Entries,
        RegistrationFact,
        Receipt,
        BusinessDayStatus.Closed,
        closedAt,
        OpeningNumber,
        Sales);

    internal OpenBusinessDay WithSalesAndReceipt(
        IReadOnlyList<SaleRecord> sales,
        ReceiptSnapshot receipt) => new(
            Id,
            BusinessDate,
            OpenedAt,
            Cashier,
            InitialMode,
            Entries,
            RegistrationFact,
            receipt,
            Status,
            ClosedAt,
            OpeningNumber,
            sales);
}
