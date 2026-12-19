using System.Globalization;

namespace FisCatNeonSimulator.Core;

public sealed class NumberInputDialog
{
    public const int MaximumInputLength = RegisterStateMachine.DisplayColumns;
    public const string CharacterLimitMessage = "Maximális karakterlimit elérve.";

    private bool _isConfirmed;

    public NumberInputDialog(Currency currency)
    {
        if (!Enum.IsDefined(currency))
        {
            throw new ArgumentOutOfRangeException(nameof(currency));
        }

        Currency = currency;
    }

    public Currency Currency { get; }
    public string RawInput { get; private set; } = "0";
    public bool IsConfirmed => _isConfirmed;
    public bool LastOperationHitCharacterLimit { get; private set; }

    public string DisplayValue => RawInput.Length == 0 ? "0" : RawInput;

    public bool AppendDigit(int digit)
    {
        EnsureNotConfirmed();
        LastOperationHitCharacterLimit = false;
        if (digit is < 0 or > 9)
        {
            throw new ArgumentOutOfRangeException(nameof(digit));
        }

        var separatorIndex = RawInput.IndexOf(',');
        if (Currency == Currency.Eur &&
            separatorIndex >= 0 &&
            RawInput.Length - separatorIndex - 1 >= 2)
        {
            return false;
        }

        var digitText = digit.ToString(CultureInfo.InvariantCulture);
        if (!TryMakeRoom(1))
        {
            return false;
        }

        RawInput = RawInput == "0" && digit != 0 ? digitText : RawInput + digitText;
        return true;
    }

    public bool AppendDoubleZero()
    {
        EnsureNotConfirmed();
        LastOperationHitCharacterLimit = false;
        var separatorIndex = RawInput.IndexOf(',');
        if (Currency == Currency.Eur &&
            separatorIndex >= 0 &&
            RawInput.Length - separatorIndex - 1 > 0)
        {
            return false;
        }

        if (!TryMakeRoom(2))
        {
            return false;
        }

        RawInput += "00";
        return true;
    }

    public bool AppendDecimalSeparator()
    {
        EnsureNotConfirmed();
        LastOperationHitCharacterLimit = false;
        if (Currency != Currency.Eur || RawInput.Length == 0 || RawInput.Contains(','))
        {
            return false;
        }

        if (!TryMakeRoom(1))
        {
            return false;
        }

        RawInput += ",";
        return true;
    }

    public bool Correct()
    {
        EnsureNotConfirmed();
        LastOperationHitCharacterLimit = false;
        if (RawInput == "0")
        {
            return false;
        }

        var correctedInput = RawInput[..^1];
        RawInput = correctedInput.Length == 0 ? "0" : correctedInput;
        return true;
    }

    public CashAmount Confirm()
    {
        EnsureNotConfirmed();
        LastOperationHitCharacterLimit = false;

        var normalizedInput = RawInput.Replace(',', '.');
        if (!decimal.TryParse(
                normalizedInput.Length == 0 ? "0" : normalizedInput,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out var value))
        {
            throw new FormatException("A beírt összeg nem alakítható pénzösszeggé.");
        }

        var amount = CashAmount.Create(Currency, value);
        _isConfirmed = true;
        return amount;
    }

    private void EnsureNotConfirmed()
    {
        if (_isConfirmed)
        {
            throw new InvalidOperationException("A jóváhagyott összegbevitel már nem módosítható.");
        }
    }

    private bool TryMakeRoom(int requiredLength)
    {
        var charactersToRemove = Math.Max(0, RawInput.Length + requiredLength - MaximumInputLength);
        if (charactersToRemove == 0)
        {
            return true;
        }

        var leadingZeroCount = RawInput.TakeWhile(character => character == '0').Count();
        if (leadingZeroCount >= charactersToRemove)
        {
            RawInput = RawInput[charactersToRemove..];
            return true;
        }

        LastOperationHitCharacterLimit = true;
        return false;
    }
}
