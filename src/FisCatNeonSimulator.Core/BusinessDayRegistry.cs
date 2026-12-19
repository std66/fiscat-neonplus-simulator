namespace FisCatNeonSimulator.Core;

public sealed class BusinessDayRegistry
{
    private readonly object _syncRoot = new();
    private readonly Dictionary<Guid, OpenBusinessDay> _history = new();
    private DayOpeningDraft? _pendingOpening;
    private Guid? _activeDayId;

    public Guid? ActiveDayId
    {
        get
        {
            lock (_syncRoot)
            {
                return _activeDayId;
            }
        }
    }

    public OpenBusinessDay? ActiveDay
    {
        get
        {
            lock (_syncRoot)
            {
                return _activeDayId is Guid id ? _history[id] : null;
            }
        }
    }

    public IReadOnlyList<OpenBusinessDay> History
    {
        get
        {
            lock (_syncRoot)
            {
                return Array.AsReadOnly(_history.Values
                    .OrderBy(day => day.BusinessDate)
                    .ThenBy(day => day.OpenedAt)
                    .ToArray());
            }
        }
    }

    public bool TryBeginOpening(out DayOpeningDraft? draft)
    {
        lock (_syncRoot)
        {
            draft = null;
            ClearFinishedPendingOpening();
            if (_activeDayId.HasValue || _pendingOpening is not null)
            {
                return false;
            }

            draft = new DayOpeningDraft();
            _pendingOpening = draft;
            return true;
        }
    }

    public bool CancelOpening(DayOpeningDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);

        lock (_syncRoot)
        {
            if (!ReferenceEquals(_pendingOpening, draft))
            {
                return false;
            }

            draft.Cancel();
            _pendingOpening = null;
            return true;
        }
    }

    public bool TryFinalize(
        DayOpeningDraft draft,
        DateOnly businessDate,
        DateTimeOffset openedAt,
        string cashier,
        ReceiptSnapshot receipt,
        out OpenBusinessDay? day)
    {
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentException.ThrowIfNullOrWhiteSpace(cashier);
        ArgumentNullException.ThrowIfNull(receipt);

        lock (_syncRoot)
        {
            day = null;
            if (!ReferenceEquals(_pendingOpening, draft) || _activeDayId.HasValue)
            {
                ClearFinishedPendingOpening();
                return false;
            }

            OpenBusinessDay? finalizedDay = null;
            if (!draft.TryComplete((entries, registrationFact) =>
            {
                var newDay = new OpenBusinessDay(
                    Guid.NewGuid(),
                    businessDate,
                    openedAt,
                    cashier,
                    OpeningMode.Forint,
                    entries,
                    registrationFact,
                    receipt);

                _history.Add(newDay.Id, newDay);
                _activeDayId = newDay.Id;
                _pendingOpening = null;
                finalizedDay = newDay;
            }))
            {
                _pendingOpening = null;
                return false;
            }

            day = finalizedDay;
            return true;
        }
    }

    public OpenBusinessDay? GetById(Guid id)
    {
        lock (_syncRoot)
        {
            return _history.GetValueOrDefault(id);
        }
    }

    public bool TryCloseActiveDay(DateTimeOffset closedAt)
    {
        lock (_syncRoot)
        {
            if (_activeDayId is not Guid id)
            {
                return false;
            }

            var active = _history[id];
            if (closedAt < active.OpenedAt)
            {
                throw new ArgumentOutOfRangeException(nameof(closedAt), "A lezárás nem lehet korábbi a napnyitásnál.");
            }

            var closed = active.Close(closedAt);
            _history[id] = closed;
            _activeDayId = null;
            return true;
        }
    }

    public IReadOnlyList<OpenBusinessDay> GetHistoryByDate(DateOnly date)
    {
        lock (_syncRoot)
        {
            return Array.AsReadOnly(_history.Values
                .Where(day => day.BusinessDate == date)
                .OrderBy(day => day.OpenedAt)
                .ToArray());
        }
    }

    private void ClearFinishedPendingOpening()
    {
        if (_pendingOpening is { IsTerminal: true })
        {
            _pendingOpening = null;
        }
    }
}
