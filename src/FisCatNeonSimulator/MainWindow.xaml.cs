using FisCatNeonSimulator.Core;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace FisCatNeonSimulator;

public partial class MainWindow : Window {
    private const int PowerKeyNumber = 33;
    private const int UpMenuKeyNumber = 7;
    private const int DownMenuKeyNumber = 15;
    private const int CorrectionKeyNumber = 25;
    private const int DecimalSeparatorKeyNumber = 36;
    private const int ConfirmKeyNumber = 40;
    private const int BankCardKeyNumber = 32;
    private const int SubtotalKeyNumber = 39;
    private const int SaleQuantityMultiplierKeyNumber = 9;
    private static readonly TimeSpan RestartDelay = TimeSpan.FromSeconds(2);

    private static readonly Brush PoweredOffBrush = CreateFrozenBrush(6, 27, 70);
    private static readonly Brush BacklitBrush = CreateFrozenBrush(30, 133, 220);

    private readonly RegisterStateMachine _stateMachine = new();
    private readonly DispatcherTimer _powerKeyHoldTimer;

    private static readonly string[] KeyboardLabels =
    [
        "Papírtovábbítás / mérleg beolvasása", "Visszáru", "Menü / pénztáros", "PLU / gyűjtő",
        "Gyűjtő 5 / E", "Gyűjtő 10", "Plusz százalék", "Irányváltás",
        "Szorzás / fióknyitás", "7", "8", "9",
        "Gyűjtő 4 / D", "Gyűjtő 9", "Mínusz százalék", "Pénz be",
        "Sztornó / nyugta megszakítása", "4", "5", "6",
        "Gyűjtő 3 / C", "Gyűjtő 8", "Euró", "Pénz ki",
        "Javítás", "1", "2", "3",
        "Gyűjtő 2 / B", "Gyűjtő 7", "Papírköteg ikon", "Bankkártya",
        "Törlés / be- és kikapcsolás (hosszan nyomva)", "0", "00", "Tizedesvessző",
        "Gyűjtő 1 / A", "Gyűjtő 6", "Részösszeg", "Készpénz összesen"
    ];

    private static readonly IReadOnlyList<KeyboardKey> KeyboardKeys = CreateKeyboardKeys();

    public MainWindow() {
        InitializeComponent();

        _powerKeyHoldTimer = new DispatcherTimer {
            Interval = TimeSpan.FromSeconds(1)
        };
        _powerKeyHoldTimer.Tick += PowerKeyHoldTimer_Tick;

        Keyboard.ItemsSource = KeyboardKeys;
        UpdateDisplay();
    }

    private void KeyboardKey_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e) {
        if (IsPowerKey(sender)) {
            _powerKeyHoldTimer.Stop();
            _powerKeyHoldTimer.Start();
        }
    }

    private async void KeyboardKey_Click(object sender, RoutedEventArgs e) {
        if (sender is not Button { DataContext: KeyboardKey key }) {
            return;
        }

        if (key.Number == PowerKeyNumber) {
            if (_stateMachine.CancelDayOpening()) {
                UpdateDisplay();
            }

            return;
        }

        if ((_stateMachine.State is RegisterState.DayOpeningAmountEntry or RegisterState.SaleAmountEntry) &&
            TryGetAmountKeyDigit(key.Number, out var digit)) {
            if (digit == 10) {
                if (_stateMachine.State == RegisterState.DayOpeningAmountEntry) {
                    _stateMachine.InputAmountDoubleZero();
                }
                else {
                    _stateMachine.InputSaleAmountDoubleZero();
                }
            }
            else {
                if (_stateMachine.State == RegisterState.DayOpeningAmountEntry) {
                    _stateMachine.InputAmountDigit(digit);
                }
                else {
                    _stateMachine.InputSaleAmountDigit(digit);
                }
            }

            ShowAmountInputLimitMessageIfNeeded();
            UpdateDisplay();
            return;
        }

        if (_stateMachine.State == RegisterState.DayOpeningAmountEntry) {
            if (key.Number == CorrectionKeyNumber) {
                _stateMachine.CorrectAmountInput();
            }
            else if (key.Number == DecimalSeparatorKeyNumber) {
                _stateMachine.InputAmountDecimalSeparator();
            }
            else if (key.Number == ConfirmKeyNumber) {
                try {
                    _stateMachine.ApproveDayOpeningAmount();
                }
                catch (AmountLimitExceededException) {
                    MessageBox.Show(
                        this,
                        AmountLimitExceededException.UserMessage,
                        "Összegkorlát",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            else {
                return;
            }

            ShowAmountInputLimitMessageIfNeeded();
            UpdateDisplay();
            return;
        }

        if (_stateMachine.State == RegisterState.SaleAmountEntry) {
            if (key.Number == CorrectionKeyNumber) {
                _stateMachine.CorrectSaleAmountInput();
            }
            else if (key.Number == SaleQuantityMultiplierKeyNumber) {
                try {
                    _stateMachine.SetSaleQuantityMultiplier();
                }
                catch (SaleQuantityLimitExceededException) {
                    ShowSaleQuantityLimitMessage();
                }
            }
            else if (TryGetCollectorNumber(key.Number, out var collectorNumber)) {
                try {
                    _stateMachine.RegisterSaleItem(collectorNumber);
                }
                catch (AmountLimitExceededException) {
                    ShowAmountLimitMessage();
                }
                catch (SaleQuantityLimitExceededException) {
                    ShowSaleQuantityLimitMessage();
                }
            }
            else {
                return;
            }

            UpdateDisplay();
            return;
        }

        if (_stateMachine.State == RegisterState.Normal &&
            TryGetAmountKeyDigit(key.Number, out var saleDigit)) {
            if (saleDigit == 10) {
                _stateMachine.InputSaleAmountDoubleZero();
            }
            else {
                _stateMachine.InputSaleAmountDigit(saleDigit);
            }

            ShowAmountInputLimitMessageIfNeeded();
            UpdateDisplay();
            return;
        }

        if (_stateMachine.State == RegisterState.Normal &&
            TryGetCollectorNumber(key.Number, out var repeatedCollectorNumber)) {
            try {
                _stateMachine.RegisterSaleItem(repeatedCollectorNumber);
            }
            catch (AmountLimitExceededException) {
                ShowAmountLimitMessage();
            }
            catch (SaleQuantityLimitExceededException) {
                ShowSaleQuantityLimitMessage();
            }
            UpdateDisplay();
            return;
        }

        if (_stateMachine.State == RegisterState.Normal &&
            key.Number == SubtotalKeyNumber) {
            _stateMachine.ShowSubtotal();
            UpdateDisplay();
            return;
        }

        if (_stateMachine.State == RegisterState.Normal &&
            (key.Number == ConfirmKeyNumber || key.Number == BankCardKeyNumber)) {
            _stateMachine.CompleteSale(
                key.Number == ConfirmKeyNumber
                    ? SalePaymentMethod.Cash
                    : SalePaymentMethod.BankCard);
            UpdateDisplay();
            return;
        }

        switch (key.Number) {
            case UpMenuKeyNumber:
                _stateMachine.MoveSelectionUp();
                break;
            case DownMenuKeyNumber:
                _stateMachine.MoveSelectionDown();
                break;
            case ConfirmKeyNumber:
                if (_stateMachine.ShouldWarnAboutSkippedChange) {
                    MessageBox.Show(
                        this,
                        RegisterStateMachine.InitialNoWarningMessage,
                        "Figyelmeztetés",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }

                if (_stateMachine.IsRestartSelected && _stateMachine.BeginRestart()) {
                    await SimulateRestartAsync();
                    return;
                }

                _stateMachine.ActivateCurrentSelection();
                break;
            default:
                return;
        }

        UpdateDisplay();
    }

    private async Task SimulateRestartAsync() {
        UpdateDisplay();
        await Task.Delay(RestartDelay);
        _stateMachine.CompleteRestart();
        UpdateDisplay();
    }

    private void KeyboardKey_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e) {
        if (IsPowerKey(sender)) {
            _powerKeyHoldTimer.Stop();
        }
    }

    private void KeyboardKey_LostMouseCapture(object sender, MouseEventArgs e) {
        if (IsPowerKey(sender)) {
            _powerKeyHoldTimer.Stop();
        }
    }

    private void PowerKeyHoldTimer_Tick(object? sender, EventArgs e) {
        _powerKeyHoldTimer.Stop();
        _stateMachine.HoldPowerKey();
        UpdateDisplay();
    }

    private static bool IsPowerKey(object sender) {
        return sender is Button { DataContext: KeyboardKey { IsPowerKey: true } };
    }

    private static bool TryGetAmountKeyDigit(int keyNumber, out int digit) {
        digit = keyNumber switch {
            10 => 7,
            11 => 8,
            12 => 9,
            18 => 4,
            19 => 5,
            20 => 6,
            26 => 1,
            27 => 2,
            28 => 3,
            34 => 0,
            35 => 10,
            _ => -1
        };
        return digit >= 0;
    }

    private static bool TryGetCollectorNumber(int keyNumber, out int collectorNumber) {
        collectorNumber = keyNumber switch {
            37 => 1,
            29 => 2,
            21 => 3,
            13 => 4,
            5 => 5,
            38 => 6,
            30 => 7,
            22 => 8,
            14 => 9,
            6 => 10,
            _ => 0
        };
        return collectorNumber != 0;
    }

    private void ShowAmountInputLimitMessageIfNeeded() {
        if (_stateMachine.CurrentAmountInputDialog?.LastOperationHitCharacterLimit == true) {
            MessageBox.Show(
                this,
                NumberInputDialog.CharacterLimitMessage,
                "Beviteli korlát",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ShowAmountLimitMessage() {
        MessageBox.Show(
            this,
            AmountLimitExceededException.UserMessage,
            "Összegkorlát",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }

    private void ShowSaleQuantityLimitMessage() {
        MessageBox.Show(
            this,
            SaleQuantityLimitExceededException.UserMessage,
            "Mennyiségi korlát",
            MessageBoxButton.OK,
            MessageBoxImage.Warning);
    }

    private void UpdateDisplay() {
        var isRestarting = _stateMachine.State == RegisterState.Restarting;
        var isPoweredOn = _stateMachine.State != RegisterState.PoweredOff && !isRestarting;
        var displayBrush = isPoweredOn ? BacklitBrush : PoweredOffBrush;
        RegisterDisplay.Background = displayBrush;
        RegisterDisplay.ItemsSource = _stateMachine.DisplayLines
            .Select(line => {
                var isSplit = line.SelectionStart.HasValue && line.SelectionLength > 0;
                var isSelected = line.IsSelected;
                return new DisplayLineView(
                    line.Text,
                    isSelected ? Brushes.White : displayBrush,
                    isSelected ? displayBrush : Brushes.White,
                    isSplit,
                    CreateDisplaySegment(line, 0, displayBrush),
                    CreateDisplaySegment(line, RegisterStateMachine.DisplayColumns / 2, displayBrush));
            })
            .ToArray();
        ReceiptTextBox.Text = _stateMachine.ActiveBusinessDay?.Receipt.Render() ?? string.Empty;
        DisplayStateText.Text = _stateMachine.State switch {
            RegisterState.PoweredOff => "KIKAPCSOLVA",
            RegisterState.Restarting => "ÚJRAINDÍTÁS...",
            RegisterState.Normal => "NORMÁL ÁLLAPOT · TESZT · FORINT",
            _ => "BEKAPCSOLVA"
        };
    }

    private static Brush CreateFrozenBrush(byte red, byte green, byte blue) {
        var brush = new SolidColorBrush(Color.FromRgb(red, green, blue));
        brush.Freeze();
        return brush;
    }

    private static DisplaySegmentView CreateDisplaySegment(
        RegisterDisplayLine line,
        int startColumn,
        Brush defaultBrush) {
        var length = RegisterStateMachine.DisplayColumns / 2;
        var isSelected = line.SelectionStart is int selectionStart &&
            selectionStart < startColumn + length &&
            selectionStart + line.SelectionLength > startColumn;

        return new DisplaySegmentView(
            line.Text.Substring(startColumn, length),
            isSelected ? Brushes.White : defaultBrush,
            isSelected ? defaultBrush : Brushes.White);
    }

    private static IReadOnlyList<KeyboardKey> CreateKeyboardKeys() {
        return KeyboardLabels
            .Select((label, index) => new KeyboardKey(
                LoadKeyImage(index + 1),
                label,
                index + 1,
                index + 1 == PowerKeyNumber))
            .ToArray();
    }

    private static BitmapImage LoadKeyImage(int keyNumber) {
        var image = new BitmapImage();
        image.BeginInit();
        image.UriSource = new Uri(
            $"pack://application:,,,/FisCatNeonSimulator;component/Assets/Keyboard/key-{keyNumber:00}.png",
            UriKind.Absolute);
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.EndInit();
        image.Freeze();
        return image;
    }

    private sealed record KeyboardKey(ImageSource Image, string Label, int Number, bool IsPowerKey);
    private sealed record DisplaySegmentView(string Text, Brush Background, Brush Foreground);
    private sealed record DisplayLineView(
        string Text,
        Brush Background,
        Brush Foreground,
        bool IsSplit,
        DisplaySegmentView Left,
        DisplaySegmentView Right);
}