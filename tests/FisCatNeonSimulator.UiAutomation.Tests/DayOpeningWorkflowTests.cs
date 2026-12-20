using System.Windows.Automation;
using Microsoft.VisualStudio.TestTools.UnitTesting.Windows.UIAutomation;

namespace FisCatNeonSimulator.UiAutomation.Tests;

[STATestClass]
public sealed class DayOpeningWorkflowTests : UiAutomationTestBase
{
    [TestMethod]
    public void CompletingOpeningWithHufAndEurChangePrintsBothEntries()
    {
        StartDayOpening();
        PressKeyboardKey("Készpénz összesen");
        SelectCurrency("HUF");
        EnterAmount("1250", "1", "2", "5", "0");
        PressKeyboardKey("Készpénz összesen");

        Assert.IsTrue(
            WaitForRegisterDisplayText("REGISZTRÁL", out var repeatPromptDiagnostic),
            $"Az első váltó jóváhagyása után újabb váltó regisztrálását kell felajánlani. {repeatPromptDiagnostic}");
        PressKeyboardKey("Készpénz összesen");
        SelectCurrency("EUR");
        EnterAmount("12,50", "1", "2", "Tizedesvessző", "5", "0");
        PressKeyboardKey("Készpénz összesen");
        PressKeyboardKey("Mínusz százalék");
        PressKeyboardKey("Készpénz összesen");

        Assert.IsNotNull(
            WaitForDisplayState("NORMÁL ÁLLAPOT · TESZT · FORINT"),
            "A napnyitás véglegesítése után normál állapotba kell lépni.");

        var receipt = ReadReceiptText();
        StringAssert.Contains(receipt, "NAPNYITÁS");
        StringAssert.Contains(receipt, "1 250FT");
        StringAssert.Contains(receipt, "12,50EUR");
    }

    [TestMethod]
    public void DecliningInitialChangeRegistrationShowsWarningAndOpensZeroChangeDay()
    {
        StartDayOpening();
        PressKeyboardKey("Mínusz százalék");
        PressKeyboardKey("Készpénz összesen");

        var warning = WaitForTopLevelWindowContainingText("illegális", out var warningDiagnostic);
        Assert.IsNotNull(
            warning,
            $"A kezdeti váltóregisztrálás kihagyásakor a jogi figyelmeztető ablaknak kell megjelennie. {warningDiagnostic}");
        var warningText = warning.FindAll(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text));
        StringAssert.Contains(
            string.Join(" ", warningText.Cast<AutomationElement>().Select(element => element.Current.Name)),
            "illegális");

        var closeButton = warning.FindFirst(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button));
        Assert.IsNotNull(closeButton, "A figyelmeztető ablaknak bezárható gombot kell tartalmaznia.");
        var invokePattern = closeButton.GetCurrentPattern(InvokePattern.Pattern) as InvokePattern;
        Assert.IsNotNull(invokePattern, "A figyelmeztető ablak gombjának Invoke mintát kell biztosítania.");
        invokePattern.Invoke();

        Assert.IsNotNull(
            WaitForDisplayState("NORMÁL ÁLLAPOT · TESZT · FORINT"),
            "A figyelmeztetés bezárása után a napnyitásnak véglegesülnie kell.");
        var receipt = ReadReceiptText();
        StringAssert.Contains(receipt, "NAPNYITÁS");
        Assert.IsFalse(
            receipt.Contains("KÉSZPÉNZ:", StringComparison.Ordinal),
            "Kihagyott váltóregisztrálásnál nem jelenhet meg készpénz-összeg a bizonylaton.");
    }

    [TestMethod]
    [DataRow("Kezdő megerősítés")]
    [DataRow("Pénznemválasztás")]
    [DataRow("Összegbevitel")]
    [DataRow("Újabb váltó kérdése")]
    public void CancelingAtEachWorkflowStepReturnsToStartupMenu(string cancelAt)
    {
        StartDayOpening();
        if (cancelAt is "Pénznemválasztás" or "Összegbevitel" or "Újabb váltó kérdése")
        {
            PressKeyboardKey("Készpénz összesen");
        }

        if (cancelAt is "Összegbevitel" or "Újabb váltó kérdése")
        {
            SelectCurrency("HUF");
        }

        if (cancelAt == "Újabb váltó kérdése")
        {
            PressKeyboardKey("5");
            PressKeyboardKey("Készpénz összesen");
        }

        PressKeyboardKey("Törlés / be- és kikapcsolás (hosszan nyomva)");

        Assert.IsTrue(
            IsStartupMenuVisible(FindRegisterDisplay(), 0, out var menuDiagnostic),
            $"A napnyitás megszakításának a Napnyitást kijelölő kezdőmenübe kell visszatérnie ({cancelAt}). {menuDiagnostic}");
        AssertReceiptIsEmpty();

        PressKeyboardKey("Készpénz összesen");
        Assert.IsTrue(
            WaitForRegisterDisplayText("REGISZTRÁL", out var retryDiagnostic),
            $"A megszakított napnyitást újra lehessen kezdeni ({cancelAt}). {retryDiagnostic}");
    }

    private void StartDayOpening()
    {
        HoldPowerKey();
        Assert.IsTrue(
            IsStartupMenuVisible(FindRegisterDisplay(), 0, out var menuDiagnostic),
            $"A Napnyitásnak kell kijelöltnek lennie a kezdőmenüben. {menuDiagnostic}");
        PressKeyboardKey("Készpénz összesen");
        Assert.IsTrue(
            WaitForRegisterDisplayText("REGISZTRÁL", out var promptDiagnostic),
            $"A napnyitás indításakor a váltóregisztrálás kérdésének kell megjelennie. {promptDiagnostic}");
    }

    private void SelectCurrency(string currency)
    {
        Assert.IsTrue(
            WaitForRegisterDisplayText("HUF", out var currencyDiagnostic),
            $"A pénznemválasztó képernyőnek kell megjelennie. {currencyDiagnostic}");
        if (currency == "EUR")
        {
            PressKeyboardKey("Mínusz százalék");
        }

        Assert.IsTrue(
            WaitForRegisterDisplayText(currency, out var selectionDiagnostic),
            $"A(z) {currency} pénznemnek kell kijelöltnek lennie. {selectionDiagnostic}");
        PressKeyboardKey("Készpénz összesen");
        Assert.IsTrue(
            WaitForRegisterDisplayText("Összeg:", out var amountDiagnostic),
            $"A pénznem kiválasztása után összegbevitelnek kell következnie. {amountDiagnostic}");
    }

    private void EnterAmount(string expectedValue, params string[] keys)
    {
        foreach (var key in keys)
        {
            PressKeyboardKey(key);
        }

        Assert.IsTrue(
            WaitForRegisterDisplayText(expectedValue, out var amountDiagnostic),
            $"A bevitt összegnek meg kell jelennie a kijelzőn. {amountDiagnostic}");
    }
}
