using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Automation;
using Microsoft.VisualStudio.TestTools.UnitTesting.Windows.UIAutomation;

namespace FisCatNeonSimulator.UiAutomation.Tests;

public abstract class UiAutomationTestBase : WindowTest
{
    protected override ProcessStartInfo CreateProcessStartInfo()
    {
        var startInfo = new ProcessStartInfo(
            Path.Combine(AppContext.BaseDirectory, "FisCatNeonSimulator.exe"));
        startInfo.ArgumentList.Add("--stay-on-top");
        return startInfo;
    }

    protected void HoldPowerKey()
    {
        AssertMainWindowIsTopmost();
        var powerKey = MainWindow.FindFirst(
            TreeScope.Descendants,
            new AndCondition(
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button),
                new PropertyCondition(
                    AutomationElement.NameProperty,
                    "Törlés / be- és kikapcsolás (hosszan nyomva)")));
        Assert.IsNotNull(powerKey, "A bekapcsológombnak meg kell jelennie.");

        var bounds = powerKey.Current.BoundingRectangle;
        if (!SetCursorPos(
                (int)(bounds.Left + bounds.Width / 2),
                (int)(bounds.Top + bounds.Height / 2)))
        {
            throw new InvalidOperationException("Nem sikerült az egérmutatót a bekapcsológomb fölé mozgatni.");
        }

        SendMouseInput(MouseLeftDown);
        try
        {
            Thread.Sleep(TimeSpan.FromMilliseconds(1200));
        }
        finally
        {
            SendMouseInput(MouseLeftUp);
        }
    }

    protected void PressKeyboardKey(string keyName)
    {
        var key = MainWindow.FindFirst(
            TreeScope.Descendants,
            new AndCondition(
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button),
                new PropertyCondition(AutomationElement.NameProperty, keyName)));
        Assert.IsNotNull(key, $"A(z) „{keyName}” billentyűnek meg kell jelennie.");

        var bounds = key.Current.BoundingRectangle;
        if (!SetCursorPos(
                (int)(bounds.Left + bounds.Width / 2),
                (int)(bounds.Top + bounds.Height / 2)))
        {
            throw new InvalidOperationException("Nem sikerült az egérmutatót a billentyű fölé mozgatni.");
        }

        SendMouseInput(MouseLeftDown);
        SendMouseInput(MouseLeftUp);
        Thread.Sleep(TimeSpan.FromMilliseconds(100));
    }

    protected AutomationElement FindRegisterDisplay()
    {
        var display = MainWindow.FindFirst(
            TreeScope.Descendants,
            new PropertyCondition(
                AutomationElement.NameProperty,
                "Négysoros, soronként 16 karakteres pénztárgép-kijelző"));
        Assert.IsNotNull(display, "A pénztárgép-kijelzőnek meg kell jelennie.");
        return display;
    }

    protected bool IsMenuItemSelected(
        AutomationElement display,
        string expectedMenuItem,
        int selectedItemIndex,
        out string diagnostic)
    {
        diagnostic = string.Empty;
        var textElements = display.FindAll(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text));
        var visibleText = textElements
            .Cast<AutomationElement>()
            .Select(element => element.Current.Name.Trim())
            .Where(name => name.Length > 0)
            .ToArray();
        if (!visibleText.Contains(expectedMenuItem, StringComparer.Ordinal))
        {
            diagnostic = $"A kijelzett szövegek: [{string.Join(", ", visibleText)}].";
            return false;
        }

        var bounds = display.Current.BoundingRectangle;
        var desktop = GetDC(IntPtr.Zero);
        if (desktop == IntPtr.Zero)
        {
            throw new InvalidOperationException("Nem sikerült elérni az asztal képernyőfelületét.");
        }

        try
        {
            var selectedRowBackground = GetPixel(
                desktop,
                (int)bounds.Right - 4,
                (int)(bounds.Top + bounds.Height * (selectedItemIndex + 0.5) / 4));
            if (!IsBrightColor(selectedRowBackground))
            {
                diagnostic = $"A(z) „{expectedMenuItem}” nincs kijelölve (háttérszín: 0x{selectedRowBackground:X8}).";
                return false;
            }

            return true;
        }
        finally
        {
            ReleaseDC(IntPtr.Zero, desktop);
        }
    }

    protected bool IsStartupMenuVisible(
        AutomationElement display,
        int selectedItemIndex,
        out string diagnostic)
    {
        diagnostic = string.Empty;
        var textElements = display.FindAll(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text));
        var visibleText = textElements
            .Cast<AutomationElement>()
            .Select(element => element.Current.Name.Trim())
            .Where(name => name.Length > 0)
            .ToArray();
        string[] expectedMenuItems = ["Napnyitás", "P mód", "S mód", "Infó"];
        if (!expectedMenuItems.SequenceEqual(visibleText))
        {
            diagnostic = $"A kijelzett szövegek: [{string.Join(", ", visibleText)}].";
            return false;
        }

        return IsMenuSelectionVisible(display, selectedItemIndex, out diagnostic);
    }

    protected bool IsMenuSelectionVisible(
        AutomationElement display,
        int selectedItemIndex,
        out string diagnostic)
    {
        diagnostic = string.Empty;
        var bounds = display.Current.BoundingRectangle;
        var desktop = GetDC(IntPtr.Zero);
        if (desktop == IntPtr.Zero)
        {
            throw new InvalidOperationException("Nem sikerült elérni az asztal képernyőfelületét.");
        }

        try
        {
            for (var row = 0; row < 4; row++)
            {
                var rowBackground = GetPixel(
                    desktop,
                    (int)bounds.Right - 4,
                    (int)(bounds.Top + bounds.Height * (row + 0.5) / 4));
                if (row == selectedItemIndex)
                {
                    if (!IsBrightColor(rowBackground))
                    {
                        diagnostic = $"A(z) {row + 1}. menüsor nincs kijelölve (háttérszín: 0x{rowBackground:X8}).";
                        return false;
                    }
                }
                else if (!IsBacklitBlueColor(rowBackground))
                {
                    diagnostic = $"A(z) {row + 1}. menüsor kijelölése vagy háttérvilágítása hibás (szín: 0x{rowBackground:X8}).";
                    return false;
                }
            }

            return true;
        }
        finally
        {
            ReleaseDC(IntPtr.Zero, desktop);
        }
    }

    protected bool IsDarkAndEmptyDisplay(AutomationElement display, out string diagnostic)
    {
        diagnostic = string.Empty;
        var bounds = display.Current.BoundingRectangle;
        if (bounds.IsEmpty)
        {
            diagnostic = $"Érvénytelen kijelzőméret: {bounds}.";
            return false;
        }

        var textElements = display.FindAll(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text));
        if (textElements.Count == 0)
        {
            diagnostic = "A kijelző sorai nem érhetők el UI Automation elemekként.";
            return false;
        }

        foreach (AutomationElement textElement in textElements)
        {
            if (!string.IsNullOrWhiteSpace(textElement.Current.Name))
            {
                diagnostic = $"A kijelző nem üres szöveget tartalmaz: „{textElement.Current.Name}”.";
                return false;
            }
        }

        var desktop = GetDC(IntPtr.Zero);
        if (desktop == IntPtr.Zero)
        {
            throw new InvalidOperationException("Nem sikerült elérni az asztal képernyőfelületét.");
        }

        try
        {
            for (var row = 0; row < 4; row++)
            {
                var y = (int)(bounds.Top + bounds.Height * (row + 0.5) / 4);
                foreach (var columnFraction in new[] { 0.25, 0.5, 0.75 })
                {
                    var x = (int)(bounds.Left + bounds.Width * columnFraction);
                    var color = GetPixel(desktop, x, y);
                    var red = (byte)color;
                    var green = (byte)(color >> 8);
                    var blue = (byte)(color >> 16);
                    if (red >= 40 || green >= 45 || blue >= 100)
                    {
                        diagnostic = $"Nem sötét képpont: ({x}, {y}), szín: 0x{color:X8}.";
                        return false;
                    }
                }
            }

            return true;
        }
        finally
        {
            ReleaseDC(IntPtr.Zero, desktop);
        }
    }

    protected bool WaitForRegisterDisplayText(
        string expectedText,
        out string diagnostic)
    {
        diagnostic = string.Empty;
        for (var attempt = 0; attempt < 20; attempt++)
        {
            var display = FindRegisterDisplay();
            var visibleText = GetRegisterDisplayText(display);
            if (visibleText.Any(line => line.Contains(expectedText, StringComparison.Ordinal)))
            {
                return true;
            }

            diagnostic = $"A kijelzett szövegek: [{string.Join(", ", visibleText)}].";
            Thread.Sleep(TimeSpan.FromMilliseconds(50));
        }

        return false;
    }

    protected AutomationElement? WaitForTopLevelWindowContainingText(
        string expectedText,
        out string diagnostic)
    {
        diagnostic = string.Empty;
        const int maximumAttempts = 60;
        var windowCondition = new PropertyCondition(
            AutomationElement.ControlTypeProperty,
            ControlType.Window);
        for (var attempt = 0; attempt < maximumAttempts; attempt++)
        {
            var windows = AutomationElement.RootElement.FindAll(TreeScope.Children, windowCondition);
            foreach (AutomationElement window in windows)
            {
                var textElements = window.FindAll(
                    TreeScope.Descendants,
                    new PropertyCondition(
                        AutomationElement.ControlTypeProperty,
                        ControlType.Text));
                var visibleText = textElements
                    .Cast<AutomationElement>()
                    .Select(element => element.Current.Name)
                    .ToArray();
                if (visibleText.Any(text => text.Contains(expectedText, StringComparison.Ordinal)))
                {
                    return window;
                }
            }

            diagnostic = $"A felső szintű ablakok: [{string.Join(", ", windows.Cast<AutomationElement>().Select(window => window.Current.Name))}].";
            Thread.Sleep(TimeSpan.FromMilliseconds(50));
        }

        return null;
    }

    protected AutomationElement? WaitForDisplayState(string expectedState)
    {
        const int maximumAttempts = 60;
        for (var attempt = 0; attempt < maximumAttempts; attempt++)
        {
            var state = MainWindow.FindFirst(
                TreeScope.Descendants,
                new PropertyCondition(AutomationElement.NameProperty, expectedState));
            if (state is not null)
            {
                return state;
            }

            Thread.Sleep(TimeSpan.FromMilliseconds(50));
        }

        return null;
    }

    protected bool WaitForMenuItemSelected(
        string expectedMenuItem,
        int selectedItemIndex,
        out string diagnostic)
    {
        diagnostic = string.Empty;
        for (var attempt = 0; attempt < 20; attempt++)
        {
            if (IsMenuItemSelected(
                    FindRegisterDisplay(),
                    expectedMenuItem,
                    selectedItemIndex,
                    out diagnostic))
            {
                return true;
            }

            Thread.Sleep(TimeSpan.FromMilliseconds(50));
        }

        return false;
    }

    protected void AssertReceiptIsEmpty()
    {
        Assert.AreEqual(string.Empty, ReadReceiptText());
    }

    protected string ReadReceiptText()
    {
        var receiptTextBox = MainWindow.FindFirst(
            TreeScope.Descendants,
            new PropertyCondition(
                AutomationElement.NameProperty,
                "57 milliméteres papírra nyomtatott blokk előnézete"));
        Assert.IsNotNull(receiptTextBox, "A blokknyomtató előnézetének meg kell jelennie.");
        var valuePattern = receiptTextBox.GetCurrentPattern(ValuePattern.Pattern) as ValuePattern;
        Assert.IsNotNull(valuePattern, "A blokk előnézetének UI Automation Value mintát kell biztosítania.");
        return valuePattern.Current.Value;
    }

    private static string[] GetRegisterDisplayText(AutomationElement display)
    {
        var textElements = display.FindAll(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text));
        return textElements
            .Cast<AutomationElement>()
            .Select(element => element.Current.Name.Trim())
            .Where(name => name.Length > 0)
            .ToArray();
    }

    private static bool IsBrightColor(uint color)
    {
        return (byte)color >= 180 &&
            (byte)(color >> 8) >= 180 &&
            (byte)(color >> 16) >= 180;
    }

    private static bool IsBacklitBlueColor(uint color)
    {
        var red = (byte)color;
        var green = (byte)(color >> 8);
        var blue = (byte)(color >> 16);
        return red < 80 && green > 80 && blue > 150;
    }

    private void AssertMainWindowIsTopmost()
    {
        const int ExtendedWindowStyle = -20;
        const int TopmostWindowStyle = 0x00000008;
        var windowHandle = new IntPtr(MainWindow.Current.NativeWindowHandle);
        Assert.AreNotEqual(
            0,
            GetWindowLong(windowHandle, ExtendedWindowStyle) & TopmostWindowStyle,
            "A UI-teszteknek indított szimulátorablak legyen topmost.");
    }

    private static void SendMouseInput(uint flags)
    {
        var input = new Input
        {
            Type = InputMouse,
            Mouse = new MouseInput { Flags = flags }
        };
        if (SendInput(1, [input], Marshal.SizeOf<Input>()) != 1)
        {
            throw new InvalidOperationException("Nem sikerült egérműveletet küldeni a szimulátornak.");
        }
    }

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern IntPtr GetDC(IntPtr window);

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern int ReleaseDC(IntPtr window, IntPtr deviceContext);

    [DllImport("gdi32.dll", ExactSpelling = true)]
    private static extern uint GetPixel(IntPtr deviceContext, int x, int y);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW", ExactSpelling = true)]
    private static extern int GetWindowLong(IntPtr window, int index);

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern bool SetCursorPos(int x, int y);

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern uint SendInput(uint inputCount, [In] Input[] inputs, int inputSize);

    private const uint InputMouse = 0;
    private const uint MouseLeftDown = 0x0002;
    private const uint MouseLeftUp = 0x0004;

    [StructLayout(LayoutKind.Sequential)]
    private struct Input
    {
        public uint Type;
        public MouseInput Mouse;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MouseInput
    {
        public int X;
        public int Y;
        public uint MouseData;
        public uint Flags;
        public uint Time;
        public UIntPtr ExtraInfo;
    }
}
