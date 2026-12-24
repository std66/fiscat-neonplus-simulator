namespace FisCatNeonSimulator.UiAutomation.Tests;

[STATestClass]
[DoNotParallelize]
public sealed class SalesWorkflowTests : UiAutomationTestBase
{
    [TestMethod]
    public void AddsAndRepeatsCollectorItemThenClosesCashReceipt()
    {
        OpenZeroChangeBusinessDay();
        EnterPrice("1500");
        PressKeyboardKey("Gyűjtő 3 / C");
        Assert.IsTrue(
            WaitForRegisterDisplayText("GYŰJTŐ 3", out var itemDisplayDiagnostic),
            $"A rögzített tétel gyűjtőjének meg kell jelennie a kijelzőn. {itemDisplayDiagnostic}");
        StringAssert.Contains(ReadReceiptText(), "GYŰJTŐ 3");
        StringAssert.Contains(ReadReceiptText(), "1 500 C00");

        PressKeyboardKey("Gyűjtő 3 / C");
        var openReceipt = ReadReceiptText();
        Assert.AreEqual(1, CountOccurrences(openReceipt, "GYŰJTŐ 3"));
        StringAssert.Contains(openReceipt, "2 DB * 1 500 Ft");

        PressKeyboardKey("Készpénz összesen");
        var completedReceipt = ReadReceiptText();
        StringAssert.Contains(completedReceipt, "ÖSSZESEN:");
        StringAssert.Contains(completedReceipt, "3 000 Ft");
        StringAssert.Contains(completedReceipt, "KÉSZPÉNZ:");
        StringAssert.Contains(completedReceipt, "VISSZAJÁRÓ:");
        StringAssert.Contains(completedReceipt, "0001/000001");
        Assert.IsNotNull(WaitForDisplayState("NORMÁL ÁLLAPOT · TESZT · FORINT"));
        Assert.IsTrue(
            WaitForRegisterDisplayText("Pénztáros:TESZT", out var idleDisplayDiagnostic),
            $"A nyugta lezárása után az értékesítési kezdőképernyőre kell visszaállni. {idleDisplayDiagnostic}");
    }

    [TestMethod]
    public void EntersQuantityAndUnitPriceThenClosesTheReceiptWithLineTotal()
    {
        OpenZeroChangeBusinessDay();
        PressKeyboardKey("4");
        PressKeyboardKey("Szorzás / fióknyitás");
        Assert.IsTrue(
            WaitForRegisterDisplayText("X 4,000", out var quantityDiagnostic),
            $"A szorzómódnak a darabszámot kell mutatnia. {quantityDiagnostic}");
        Assert.IsTrue(
            WaitForRegisterDisplayText("0", out var initialPriceDiagnostic),
            $"A szorzómód az egységár bevitelére várjon. {initialPriceDiagnostic}");

        PressKeyboardKey("1");
        PressKeyboardKey("00");
        PressKeyboardKey("Gyűjtő 3 / C");
        Assert.IsTrue(
            WaitForRegisterDisplayText("GYŰJTŐ 3", out var itemDiagnostic),
            $"A mennyiségi tétel gyűjtőjének meg kell jelennie. {itemDiagnostic}");
        Assert.IsTrue(
            WaitForRegisterDisplayText("400Ft", out var totalDiagnostic),
            $"A kijelzőn a teljes sorérték jelenjen meg. {totalDiagnostic}");
        StringAssert.Contains(ReadReceiptText(), "  4 DB * 100 Ft");
        StringAssert.Contains(ReadReceiptText(), "GYŰJTŐ 3      400 C00");

        PressKeyboardKey("Készpénz összesen");
        var completedReceipt = ReadReceiptText();
        StringAssert.Contains(completedReceipt, "ÖSSZESEN:");
        StringAssert.Contains(completedReceipt, "400 Ft");
        Assert.IsNotNull(WaitForDisplayState("NORMÁL ÁLLAPOT · TESZT · FORINT"));
        Assert.IsTrue(
            WaitForRegisterDisplayText("Pénztáros:TESZT", out var idleDisplayDiagnostic),
            $"A lezárt mennyiségi nyugta után az értékesítés kezdőképernyője jelenjen meg. {idleDisplayDiagnostic}");
    }

    [TestMethod]
    public void SubtotalShowsZeroThenCurrentSaleAmountAndDoesNotRepeatAdjacentLine()
    {
        OpenZeroChangeBusinessDay();

        PressKeyboardKey("Részösszeg");
        Assert.IsTrue(
            WaitForRegisterDisplayText("Részösszeg:", out var zeroDiagnostic),
            $"Üres nyugtán a részösszeg címkéjének kell megjelennie. {zeroDiagnostic}");
        Assert.IsTrue(
            WaitForRegisterDisplayText("0Ft", out var zeroAmountDiagnostic),
            $"Üres nyugtán a részösszegnek nullának kell lennie. {zeroAmountDiagnostic}");
        PressKeyboardKey("Részösszeg");
        Assert.IsFalse(ReadReceiptText().Contains("RÉSZ-ÖSSZESEN:", StringComparison.Ordinal));

        EnterPrice("1500");
        PressKeyboardKey("Gyűjtő 3 / C");
        PressKeyboardKey("Részösszeg");
        Assert.IsTrue(
            WaitForRegisterDisplayText("1 500Ft", out var subtotalAmountDiagnostic),
            $"Az aktív nyugta részösszegének meg kell jelennie. {subtotalAmountDiagnostic}");
        var firstSubtotalReceipt = ReadReceiptText();
        Assert.AreEqual(
            1,
            CountOccurrences(firstSubtotalReceipt, "RÉSZ-ÖSSZESEN:"));

        PressKeyboardKey("Részösszeg");
        Assert.AreEqual(
            1,
            CountOccurrences(ReadReceiptText(), "RÉSZ-ÖSSZESEN:"));

        EnterPrice("500");
        PressKeyboardKey("Gyűjtő 2 / B");
        PressKeyboardKey("Részösszeg");
        Assert.AreEqual(
            2,
            CountOccurrences(ReadReceiptText(), "RÉSZ-ÖSSZESEN:"));
    }

    [TestMethod]
    public void BankCardClosesSaleWithoutCashRoundingOrChange()
    {
        OpenZeroChangeBusinessDay();
        EnterPrice("1003");
        PressKeyboardKey("Gyűjtő 10");
        PressKeyboardKey("Bankkártya");

        var receipt = ReadReceiptText();
        StringAssert.Contains(receipt, "ÖSSZESEN:");
        StringAssert.Contains(receipt, "1 003 Ft");
        StringAssert.Contains(receipt, "BANKKÁRTYA:");
        StringAssert.Contains(receipt, "0001/000001");
        Assert.IsFalse(receipt.Contains("KEREKÍTÉS:", StringComparison.Ordinal));
        Assert.IsFalse(receipt.Contains("VISSZAJÁRÓ:", StringComparison.Ordinal));
    }

    [TestMethod]
    public void FirstItemOfNextSaleReplacesPreviousReceiptAndIncrementsReceiptNumber()
    {
        OpenZeroChangeBusinessDay();
        EnterPrice("1500");
        PressKeyboardKey("Gyűjtő 3 / C");
        PressKeyboardKey("Készpénz összesen");
        StringAssert.Contains(ReadReceiptText(), "0001/000001");

        EnterPrice("500");
        PressKeyboardKey("Gyűjtő 2 / B");
        var nextOpenReceipt = ReadReceiptText();
        StringAssert.Contains(nextOpenReceipt, "GYŰJTŐ 2");
        StringAssert.Contains(nextOpenReceipt, "500 B00");
        Assert.IsFalse(nextOpenReceipt.Contains("GYŰJTŐ 3", StringComparison.Ordinal));
        Assert.IsFalse(nextOpenReceipt.Contains("1 500 C00", StringComparison.Ordinal));

        PressKeyboardKey("Készpénz összesen");
        StringAssert.Contains(ReadReceiptText(), "0002/000001");
    }

    private void OpenZeroChangeBusinessDay()
    {
        HoldPowerKey();
        PressKeyboardKey("Készpénz összesen");
        Assert.IsTrue(
            WaitForRegisterDisplayText("REGISZTRÁL", out var openingPromptDiagnostic),
            $"A napnyitás váltóregisztrálási kérdésének kell megjelennie. {openingPromptDiagnostic}");
        PressKeyboardKey("Készpénz összesen");
        Assert.IsTrue(
            WaitForRegisterDisplayText("HUF", out var currencyDiagnostic),
            $"A HUF pénznemválasztónak kell megjelennie. {currencyDiagnostic}");
        PressKeyboardKey("Készpénz összesen");
        Assert.IsTrue(
            WaitForRegisterDisplayText("Összeg:", out var amountEntryDiagnostic),
            $"A HUF összegbeviteli képernyőnek kell megjelennie. {amountEntryDiagnostic}");
        PressKeyboardKey("Készpénz összesen");
        Assert.IsTrue(
            WaitForRegisterDisplayText("REGISZTRÁL", out var repeatPromptDiagnostic),
            $"A váltó jóváhagyása után ismétlési kérdésnek kell megjelennie. {repeatPromptDiagnostic}");
        PressKeyboardKey("Mínusz százalék");
        PressKeyboardKey("Készpénz összesen");
        Assert.IsNotNull(
            WaitForDisplayState("NORMÁL ÁLLAPOT · TESZT · FORINT"),
            "A napnyitás véglegesítése után normál állapotba kell lépni.");
    }

    private void EnterPrice(string price)
    {
        foreach (var digit in price)
        {
            PressKeyboardKey(digit.ToString());
        }

        Assert.IsTrue(
            WaitForRegisterDisplayText(price, out var amountDiagnostic),
            $"A bevitt termékárnak meg kell jelennie a kijelzőn. {amountDiagnostic}");
    }

    private static int CountOccurrences(string text, string value)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += value.Length;
        }

        return count;
    }
}
