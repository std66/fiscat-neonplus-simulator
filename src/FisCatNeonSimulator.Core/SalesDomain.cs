namespace FisCatNeonSimulator.Core;

public enum SalePaymentMethod
{
    Cash,
    BankCard
}

public sealed record SaleItem
{
    public SaleItem(int collectorNumber, CashAmount amount)
    {
        if (collectorNumber is < 1 or > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(collectorNumber));
        }

        ArgumentNullException.ThrowIfNull(amount);
        if (amount.Currency != Currency.Huf)
        {
            throw new ArgumentException("Az egyszerű értékesítés csak forintösszeget fogad.", nameof(amount));
        }

        CollectorNumber = collectorNumber;
        Amount = amount;
    }

    public int CollectorNumber { get; }
    public char CollectorCode => (char)('A' + CollectorNumber - 1);
    public CashAmount Amount { get; }
}

public sealed record SaleRecord
{
    public SaleRecord(
        Guid id,
        int number,
        DateTimeOffset openedAt,
        IReadOnlyList<SaleItem> items,
        ReceiptSnapshot receipt,
        SalePaymentMethod? paymentMethod = null,
        DateTimeOffset? closedAt = null)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Az értékesítés azonosítója nem lehet üres.", nameof(id));
        }

        if (number < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(number));
        }

        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(receipt);
        if (items.Count == 0)
        {
            throw new ArgumentException("Az értékesítés legalább egy tételt tartalmaz.", nameof(items));
        }

        if (paymentMethod.HasValue != closedAt.HasValue ||
            (paymentMethod.HasValue && !Enum.IsDefined(paymentMethod.Value)) ||
            (closedAt.HasValue && closedAt.Value < openedAt))
        {
            throw new ArgumentException("A fizetési módnak és a lezárási időnek együtt kell szerepelnie.");
        }

        Id = id;
        Number = number;
        OpenedAt = openedAt;
        Items = Array.AsReadOnly(items.Select(item =>
        {
            ArgumentNullException.ThrowIfNull(item);
            return new SaleItem(item.CollectorNumber, item.Amount);
        }).ToArray());
        Receipt = new ReceiptSnapshot(receipt.Lines);
        PaymentMethod = paymentMethod;
        ClosedAt = closedAt;
        Subtotal = CashAmount.Create(Currency.Huf, Items.Sum(item => item.Amount.Value));
    }

    public Guid Id { get; }
    public int Number { get; }
    public DateTimeOffset OpenedAt { get; }
    public IReadOnlyList<SaleItem> Items { get; }
    public ReceiptSnapshot Receipt { get; }
    public SalePaymentMethod? PaymentMethod { get; }
    public DateTimeOffset? ClosedAt { get; }
    public CashAmount Subtotal { get; }
    public bool IsCompleted => PaymentMethod.HasValue;

    public SaleRecord WithItems(IReadOnlyList<SaleItem> items, ReceiptSnapshot receipt)
    {
        if (IsCompleted)
        {
            throw new InvalidOperationException("A lezárt értékesítés tételei nem módosíthatók.");
        }

        return new SaleRecord(Id, Number, OpenedAt, items, receipt);
    }

    public SaleRecord Complete(
        SalePaymentMethod paymentMethod,
        DateTimeOffset closedAt,
        ReceiptSnapshot receipt)
    {
        if (IsCompleted)
        {
            throw new InvalidOperationException("Az értékesítés már le van zárva.");
        }

        return new SaleRecord(Id, Number, OpenedAt, Items, receipt, paymentMethod, closedAt);
    }

    public SaleRecord WithReceipt(ReceiptSnapshot receipt) => new(
        Id,
        Number,
        OpenedAt,
        Items,
        receipt,
        PaymentMethod,
        ClosedAt);
}
