namespace FisCatNeonSimulator.Core;

public enum Currency
{
    Huf,
    Eur
}

public sealed class AmountLimitExceededException : Exception
{
    public const string UserMessage =
        "A szimulátor legfeljebb 10 000 000 összeg kezelését támogatja.";

    public AmountLimitExceededException()
        : base(UserMessage)
    {
    }
}

public sealed record CashAmount
{
    public const decimal MaximumAmount = 10_000_000m;

    private CashAmount(Currency currency, decimal value)
    {
        Currency = currency;
        Value = value;
    }

    public Currency Currency { get; }
    public decimal Value { get; }

    public static CashAmount Huf(long value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Az összeg nem lehet negatív.");
        }

        if (value > MaximumAmount)
        {
            throw new AmountLimitExceededException();
        }

        return new CashAmount(Currency.Huf, value);
    }

    public static CashAmount Eur(decimal value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Az összeg nem lehet negatív.");
        }

        var integral = decimal.Truncate(value);
        var scale = GetScale(value);
        if (scale > 2 && decimal.Round(value, 2) != value)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Az EUR összeg legfeljebb két tizedesjegyet tartalmazhat.");
        }

        value = decimal.Round(value, 2);
        if (integral > MaximumAmount)
        {
            throw new AmountLimitExceededException();
        }

        if (value > MaximumAmount)
        {
            throw new AmountLimitExceededException();
        }

        return new CashAmount(Currency.Eur, value);
    }

    public static CashAmount Create(Currency currency, decimal value) => currency switch
    {
        Currency.Huf when value >= 0m && decimal.Truncate(value) == value =>
            Huf((long)value),
        Currency.Huf => throw new ArgumentOutOfRangeException(nameof(value), "A HUF összeg csak egész forint lehet."),
        Currency.Eur => Eur(value),
        _ => throw new ArgumentOutOfRangeException(nameof(currency))
    };

    public static decimal Sum(Currency currency, IEnumerable<ChangeEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        decimal total = 0m;
        foreach (var entry in entries)
        {
            if (entry.Amount.Currency == currency)
            {
                total += entry.Amount.Value;
            }
        }

        if (total > MaximumAmount)
        {
            throw new InvalidOperationException("A pénznemenkénti összeg túllépte a támogatott korlátot.");
        }

        return currency == Currency.Huf
            ? decimal.Truncate(total)
            : decimal.Round(total, 2);
    }

    private static int GetScale(decimal value)
    {
        var bits = decimal.GetBits(value);
        return (bits[3] >> 16) & 0x7F;
    }
}
