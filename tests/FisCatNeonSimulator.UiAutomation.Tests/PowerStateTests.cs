using System.Windows.Automation;
using Microsoft.VisualStudio.TestTools.UnitTesting.Windows.UIAutomation;

namespace FisCatNeonSimulator.UiAutomation.Tests;

[STATestClass]
public sealed class PowerStateTests : UiAutomationTestBase
{
    [TestMethod]
    public void MainWindowStartsPoweredOffWithAnEmptyReceipt()
    {
        var displayState = MainWindow.FindFirst(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.NameProperty, "KIKAPCSOLVA"));
        Assert.IsNotNull(displayState, "A szimulátornak kikapcsolt állapotot kell jeleznie.");

        Assert.IsTrue(
            IsDarkAndEmptyDisplay(FindRegisterDisplay(), out var displayDiagnostic),
            $"A pénztárgép-kijelzőnek üresnek és sötétnek kell lennie. {displayDiagnostic}");
        AssertReceiptIsEmpty();
    }

    [TestMethod]
    public void HoldingPowerKeyTurnsOnTheRegisterAndShowsTheStartupMenu()
    {
        HoldPowerKey();

        var poweredOnState = MainWindow.FindFirst(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.NameProperty, "BEKAPCSOLVA"));
        Assert.IsNotNull(poweredOnState, "A pénztárgépnek bekapcsolt állapotot kell jeleznie.");
        Assert.IsTrue(
            IsStartupMenuVisible(FindRegisterDisplay(), 0, out var displayDiagnostic),
            $"A kijelzőnek fel kell villannia, a Napnyitást kell kijelölnie, és a kezdőmenü első négy elemét kell mutatnia. {displayDiagnostic}");
        AssertReceiptIsEmpty();
    }

    [TestMethod]
    public void HoldingPowerKeyTurnsOffTheRegisterFromTheClosedState()
    {
        HoldPowerKey();

        var poweredOnState = MainWindow.FindFirst(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.NameProperty, "BEKAPCSOLVA"));
        Assert.IsNotNull(poweredOnState, "A kikapcsolás előtt a pénztárgépnek bekapcsolt, zárt állapotban kell lennie.");
        Assert.IsTrue(
            IsStartupMenuVisible(FindRegisterDisplay(), 0, out var menuDiagnostic),
            $"A pénztárgépnek a zárt kezdőmenüben kell lennie a kikapcsolás előtt. {menuDiagnostic}");

        HoldPowerKey();

        var poweredOffState = MainWindow.FindFirst(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.NameProperty, "KIKAPCSOLVA"));
        Assert.IsNotNull(poweredOffState, "A hosszan nyomott bekapcsológombnak ki kell kapcsolnia a pénztárgépet.");
        Assert.IsTrue(
            IsDarkAndEmptyDisplay(FindRegisterDisplay(), out var displayDiagnostic),
            $"Kikapcsolás után a kijelzőnek üresnek és sötétnek kell lennie. {displayDiagnostic}");
        AssertReceiptIsEmpty();
    }
}
