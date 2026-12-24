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
                    receipt,
                    openingNumber: checked(_history.Count + 1));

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
            if (active.CurrentSale is not null)
            {
                return false;
            }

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

    public bool TryStartSale(SaleRecord sale)
    {
        ArgumentNullException.ThrowIfNull(sale);

        lock (_syncRoot)
        {
            if (_activeDayId is not Guid id ||
                sale.IsCompleted ||
                sale.Number != _history[id].Sales.Count + 1 ||
                sale.OpenedAt < _history[id].OpenedAt ||
                _history[id].CurrentSale is not null)
            {
                return false;
            }

            var active = _history[id];
            _history[id] = active.WithSalesAndReceipt(
                active.Sales.Append(sale).ToArray(),
                sale.Receipt);
            return true;
        }
    }

    public bool TryUpdateSale(SaleRecord sale)
    {
        ArgumentNullException.ThrowIfNull(sale);

        lock (_syncRoot)
        {
            if (_activeDayId is not Guid id)
            {
                return false;
            }

            var active = _history[id];
            var saleIndex = active.Sales.ToList().FindIndex(existing => existing.Id == sale.Id);
            if (saleIndex < 0)
            {
                return false;
            }

            var existingSale = active.Sales[saleIndex];
            if (existingSale.IsCompleted ||
                existingSale.Number != sale.Number ||
                existingSale.OpenedAt != sale.OpenedAt ||
                !HasValidSaleItemUpdate(existingSale.Items, sale.Items))
            {
                return false;
            }

            var updatedSales = active.Sales.ToArray();
            updatedSales[saleIndex] = sale;
            _history[id] = active.WithSalesAndReceipt(updatedSales, sale.Receipt);
            return true;
        }
    }

    private static bool HasValidSaleItemUpdate(
        IReadOnlyList<SaleItem> existingItems,
        IReadOnlyList<SaleItem> updatedItems)
    {
        if (updatedItems.Count >= existingItems.Count &&
            existingItems.SequenceEqual(updatedItems.Take(existingItems.Count)))
        {
            return true;
        }

        if (existingItems.Count == 0 || updatedItems.Count != existingItems.Count)
        {
            return false;
        }

        var lastIndex = existingItems.Count - 1;
        var previousItem = existingItems[lastIndex];
        var updatedLastItem = updatedItems[lastIndex];
        return existingItems.Take(lastIndex).SequenceEqual(updatedItems.Take(lastIndex)) &&
            previousItem.CollectorNumber == updatedLastItem.CollectorNumber &&
            previousItem.UnitPrice == updatedLastItem.UnitPrice &&
            updatedLastItem.Quantity == previousItem.Quantity + 1 &&
            updatedLastItem.IsQuantityExplicit;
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
