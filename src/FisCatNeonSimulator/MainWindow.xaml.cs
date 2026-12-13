using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using FisCatNeonSimulator.Core;

namespace FisCatNeonSimulator;

public partial class MainWindow : Window
{
    private const int PowerKeyNumber = 33;
    private const int UpMenuKeyNumber = 7;
    private const int DownMenuKeyNumber = 15;

    private static readonly Brush PoweredOffBrush = CreateFrozenBrush(6, 27, 70);
    private static readonly Brush BacklitBrush = CreateFrozenBrush(30, 133, 220);

    private readonly RegisterStateMachine _stateMachine = new();
    private readonly DispatcherTimer _powerKeyHoldTimer;

    private static readonly string[] KeyboardLabels =
    [
        "Papírtovábbítás / mérleg beolvasása", "Visszáru", "Menü / pénztáros", "PLU / gyűjtő",
        "Gyűjtő 5 / E", "Gyűjtő 10", "Plusz százalék", "Irányváltás",
        "Fióknyitás", "7", "8", "9",
        "Gyűjtő 4 / D", "Gyűjtő 9", "Mínusz százalék", "Pénz be",
        "Sztornó / nyugta megszakítása", "4", "5", "6",
        "Gyűjtő 3 / C", "Gyűjtő 8", "Euró", "Pénz ki",
        "Javítás", "1", "2", "3",
        "Gyűjtő 2 / B", "Gyűjtő 7", "Papírköteg ikon", "Egyenlőség",
        "Törlés / be- és kikapcsolás (hosszan nyomva)", "0", "00", "Tizedesvessző",
        "Gyűjtő 1 / A", "Gyűjtő 6", "Részösszeg", "Készpénz összesen"
    ];

    private static readonly IReadOnlyList<KeyboardKey> KeyboardKeys = CreateKeyboardKeys();

    public MainWindow()
    {
        InitializeComponent();

        _powerKeyHoldTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _powerKeyHoldTimer.Tick += PowerKeyHoldTimer_Tick;

        Keyboard.ItemsSource = KeyboardKeys;
        UpdateDisplay();
    }

    private void KeyboardKey_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (IsPowerKey(sender))
        {
            _powerKeyHoldTimer.Stop();
            _powerKeyHoldTimer.Start();
        }
    }

    private void KeyboardKey_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: KeyboardKey key } ||
            _stateMachine.State != RegisterState.StartupMenu)
        {
            return;
        }

        switch (key.Number)
        {
            case UpMenuKeyNumber:
                _stateMachine.MoveSelectionUp();
                break;
            case DownMenuKeyNumber:
                _stateMachine.MoveSelectionDown();
                break;
            default:
                return;
        }

        UpdateDisplay();
    }

    private void KeyboardKey_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (IsPowerKey(sender))
        {
            _powerKeyHoldTimer.Stop();
        }
    }

    private void KeyboardKey_LostMouseCapture(object sender, MouseEventArgs e)
    {
        if (IsPowerKey(sender))
        {
            _powerKeyHoldTimer.Stop();
        }
    }

    private void PowerKeyHoldTimer_Tick(object? sender, EventArgs e)
    {
        _powerKeyHoldTimer.Stop();
        _stateMachine.HoldPowerKey();
        UpdateDisplay();
    }

    private static bool IsPowerKey(object sender)
    {
        return sender is Button { DataContext: KeyboardKey { IsPowerKey: true } };
    }

    private void UpdateDisplay()
    {
        var isPoweredOn = _stateMachine.State == RegisterState.StartupMenu;
        var displayBrush = isPoweredOn ? BacklitBrush : PoweredOffBrush;
        RegisterDisplay.Background = displayBrush;
        RegisterDisplay.ItemsSource = _stateMachine.DisplayLines
            .Select(line => new DisplayLineView(
                line.Text,
                line.IsSelected ? Brushes.White : displayBrush,
                line.IsSelected ? displayBrush : Brushes.White))
            .ToArray();
        DisplayStateText.Text = isPoweredOn
            ? "BEKAPCSOLVA · HÁTTÉRVILÁGÍTÁS"
            : "KIKAPCSOLVA";
    }

    private static Brush CreateFrozenBrush(byte red, byte green, byte blue)
    {
        var brush = new SolidColorBrush(Color.FromRgb(red, green, blue));
        brush.Freeze();
        return brush;
    }

    private static IReadOnlyList<KeyboardKey> CreateKeyboardKeys()
    {
        return KeyboardLabels
            .Select((label, index) => new KeyboardKey(
                LoadKeyImage(index + 1),
                label,
                index + 1,
                index + 1 == PowerKeyNumber))
            .ToArray();
    }

    private static BitmapImage LoadKeyImage(int keyNumber)
    {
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
    private sealed record DisplayLineView(string Text, Brush Background, Brush Foreground);
}