using Microsoft.VisualStudio.TestTools.UnitTesting.Windows.UIAutomation;

namespace FisCatNeonSimulator.UiAutomation.Tests;

[STATestClass]
public sealed class StartupMenuNavigationTests : UiAutomationTestBase
{
    [TestMethod]
    public void UpAndDownKeysMoveTheStartupMenuSelectionWithinItsBounds()
    {
        HoldPowerKey();

        Assert.IsTrue(
            IsStartupMenuVisible(FindRegisterDisplay(), 0, out var initialMenuDiagnostic),
            $"Bekapcsoláskor a Napnyitásnak kell kijelöltnek lennie. {initialMenuDiagnostic}");

        PressKeyboardKey("Plusz százalék");
        Assert.IsTrue(
            IsMenuSelectionVisible(FindRegisterDisplay(), 0, out var firstUpDiagnostic),
            $"A Fel gomb nem léptethet a menü eleje elé. {firstUpDiagnostic}");

        PressKeyboardKey("Mínusz százalék");
        Assert.IsTrue(
            IsMenuSelectionVisible(FindRegisterDisplay(), 1, out var firstDownDiagnostic),
            $"A Le gombnak a P módra kell léptetnie. {firstDownDiagnostic}");

        PressKeyboardKey("Plusz százalék");
        Assert.IsTrue(
            IsMenuSelectionVisible(FindRegisterDisplay(), 0, out var secondUpDiagnostic),
            $"A Fel gombnak vissza kell léptetnie a Napnyitásra. {secondUpDiagnostic}");

        PressKeyboardKey("Mínusz százalék");
        PressKeyboardKey("Mínusz százalék");
        Assert.IsTrue(
            IsMenuSelectionVisible(FindRegisterDisplay(), 2, out var twoDownDiagnostic),
            $"Két Le gombnyomás után az S módnak kell kijelöltnek lennie. {twoDownDiagnostic}");

        PressKeyboardKey("Plusz százalék");
        PressKeyboardKey("Plusz százalék");
        Assert.IsTrue(
            IsMenuSelectionVisible(FindRegisterDisplay(), 0, out var twoUpDiagnostic),
            $"Két Fel gombnyomás után a Napnyitásnak kell kijelöltnek lennie. {twoUpDiagnostic}");
    }

    [TestMethod]
    public void StartupMenuScrollsToRestartAndBackToDayOpening()
    {
        HoldPowerKey();

        for (var press = 0; press < 4; press++)
        {
            PressKeyboardKey("Mínusz százalék");
        }

        Assert.IsTrue(
            WaitForMenuItemSelected("Újraindítás", 3, out var restartMenuDiagnostic),
            $"Lefelé léptetve az Újraindításnak kell megjelennie és kijelöltnek lennie. {restartMenuDiagnostic}");

        for (var press = 0; press < 4; press++)
        {
            PressKeyboardKey("Plusz százalék");
        }

        Assert.IsTrue(
            WaitForMenuItemSelected("Napnyitás", 0, out var dayOpeningMenuDiagnostic),
            $"Felfelé léptetve újra a Napnyitásnak kell megjelennie és kijelöltnek lennie. {dayOpeningMenuDiagnostic}");
    }
}
