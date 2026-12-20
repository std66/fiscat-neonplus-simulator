using System.Windows.Automation;
using Microsoft.VisualStudio.TestTools.UnitTesting.Windows.UIAutomation;

namespace FisCatNeonSimulator.UiAutomation.Tests;

[STATestClass]
[DoNotParallelize]
public sealed class DayOpeningInputTests : UiAutomationTestBase
{
    [TestMethod]
    public void HufIgnoresDecimalSeparatorAndCorrectionUpdatesTheApprovedAmount()
    {
        StartAmountEntry("HUF");
        PressKeyboardKey("1");
        PressKeyboardKey("2");
        PressKeyboardKey("Tizedesvessző");

        PressKeyboardKey("Javítás");
        PressKeyboardKey("0");
        FinalizeCurrentAmount();

        StringAssert.Contains(ReadReceiptText(), "10FT");
    }

    [TestMethod]
    public void EurAllowsTwoFractionalDigitsAndRejectsExtraSeparatorAndDoubleZero()
    {
        StartAmountEntry("EUR");
        PressKeyboardKey("1");
        PressKeyboardKey("Tizedesvessző");
        PressKeyboardKey("2");
        PressKeyboardKey("Tizedesvessző");
        PressKeyboardKey("00");
        PressKeyboardKey("5");
        FinalizeCurrentAmount();

        StringAssert.Contains(ReadReceiptText(), "1,25EUR");
    }

    [TestMethod]
    public void LeadingZerosAreRemovedToMakeRoomWithoutShowingLimitWarning()
    {
        StartAmountEntry("HUF");
        for (var index = 0; index < 15; index++)
        {
            PressKeyboardKey("0");
        }

        PressKeyboardKey("7");
        FinalizeCurrentAmount();

        StringAssert.Contains(ReadReceiptText(), "7FT");
    }

    [TestMethod]
    public void InputBeyondSixteenCharactersShowsWarningAndPreservesTheValue()
    {
        StartAmountEntry("HUF");
        EnterDigits("1234567890123456");

        PressKeyboardKey("7");
        var warning = WaitForTopLevelWindowContainingText(
            "Maximális karakterlimit",
            out var warningDiagnostic);
        Assert.IsNotNull(
            warning,
            $"A 16 karakteres korlát túllépésekor figyelmeztető ablaknak kell megjelennie. {warningDiagnostic}");
        CloseMessageBox(warning);

        for (var index = 0; index < 15; index++)
        {
            PressKeyboardKey("Javítás");
        }

        PressKeyboardKey("5");
        FinalizeCurrentAmount();

        StringAssert.Contains(ReadReceiptText(), "15FT");
    }

    [TestMethod]
    public void AmountAboveMaximumCanBeCorrectedAfterWarning()
    {
        StartAmountEntry("HUF");
        EnterDigits("10000001");
        PressKeyboardKey("Készpénz összesen");

        var warning = WaitForTopLevelWindowContainingText(
            "10 000 000",
            out var warningDiagnostic);
        Assert.IsNotNull(
            warning,
            $"A pénznemenkénti összegkorlát túllépésekor hibaüzenetnek kell megjelennie. {warningDiagnostic}");
        CloseMessageBox(warning);

        PressKeyboardKey("Javítás");
        FinalizeCurrentAmount();

        StringAssert.Contains(ReadReceiptText(), "1 000 000FT");
    }

    private void StartAmountEntry(string currency)
    {
        HoldPowerKey();
        PressKeyboardKey("Készpénz összesen");
        Assert.IsTrue(
            WaitForRegisterDisplayText("REGISZTRÁL", out var promptDiagnostic),
            $"A napnyitás váltóregisztrálási kérdésének kell megjelennie. {promptDiagnostic}");
        PressKeyboardKey("Készpénz összesen");

        Assert.IsTrue(
            WaitForRegisterDisplayText("HUF", out var currencyDiagnostic),
            $"A pénznemválasztónak kell megjelennie. {currencyDiagnostic}");
        if (currency == "EUR")
        {
            PressKeyboardKey("Mínusz százalék");
        }

        PressKeyboardKey("Készpénz összesen");
        Assert.IsTrue(
            WaitForRegisterDisplayText("Összeg:", out var amountDiagnostic),
            $"A kiválasztott pénznem után összegbevitelnek kell következnie. {amountDiagnostic}");
    }

    private void FinalizeCurrentAmount()
    {
        PressKeyboardKey("Készpénz összesen");
        Assert.IsTrue(
            WaitForRegisterDisplayText("REGISZTRÁL", out var promptDiagnostic),
            $"Az összeg jóváhagyása után meg kell jelennie a további váltó kérdésének. {promptDiagnostic}");
        PressKeyboardKey("Mínusz százalék");
        PressKeyboardKey("Készpénz összesen");
        Assert.IsNotNull(
            WaitForDisplayState("NORMÁL ÁLLAPOT · TESZT · FORINT"),
            "A „Nem” válasz után a napnyitásnak véglegesülnie kell.");
    }

    private void EnterDigits(string digits)
    {
        foreach (var digit in digits)
        {
            PressKeyboardKey(digit.ToString());
        }
    }

    private static void CloseMessageBox(AutomationElement messageBox)
    {
        var button = messageBox.FindFirst(
            TreeScope.Descendants,
            new PropertyCondition(
                AutomationElement.ControlTypeProperty,
                ControlType.Button));
        Assert.IsNotNull(button, "A hibaüzenet ablakának bezárható gombot kell tartalmaznia.");
        var invokePattern = button.GetCurrentPattern(InvokePattern.Pattern) as InvokePattern;
        Assert.IsNotNull(invokePattern, "A hibaüzenet bezárógombjának Invoke mintát kell biztosítania.");
        invokePattern.Invoke();
    }
}
