using System.Windows.Automation;
using Microsoft.VisualStudio.TestTools.UnitTesting.Windows.UIAutomation;

namespace FisCatNeonSimulator.UiAutomation.Tests;

[STATestClass]
public sealed class RestartTests : UiAutomationTestBase
{
    [TestMethod]
    public void ConfirmingRestartReturnsToThePoweredOnStartupMenu()
    {
        HoldPowerKey();
        for (var press = 0; press < 4; press++)
        {
            PressKeyboardKey("Mínusz százalék");
        }

        Assert.IsTrue(
            WaitForMenuItemSelected("Újraindítás", 3, out var selectionDiagnostic),
            $"Az Újraindításnak kijelöltnek kell lennie az aktiválás előtt. {selectionDiagnostic}");

        PressKeyboardKey("Készpénz összesen");

        var restartingState = WaitForDisplayState("ÚJRAINDÍTÁS...");
        Assert.IsNotNull(restartingState, "Az Újraindítás aktiválásakor a pénztárgépnek újrainduló állapotot kell jeleznie.");
        Assert.IsTrue(
            IsDarkAndEmptyDisplay(FindRegisterDisplay(), out var restartingDisplayDiagnostic),
            $"Újraindítás közben a kijelzőnek sötétnek és üresnek kell lennie. {restartingDisplayDiagnostic}");

        var poweredOnState = WaitForDisplayState("BEKAPCSOLVA");
        Assert.IsNotNull(poweredOnState, "Az újraindítás után a pénztárgépnek vissza kell térnie a bekapcsolt állapotba.");
        Assert.IsTrue(
            IsStartupMenuVisible(FindRegisterDisplay(), 0, out var startupMenuDiagnostic),
            $"Az újraindításnak a Napnyitást kijelölő kezdőmenübe kell visszatérnie. {startupMenuDiagnostic}");
        AssertReceiptIsEmpty();
    }
}
