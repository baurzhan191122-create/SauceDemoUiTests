using NUnit.Framework;
using SauceDemoUiTests.Helpers;

namespace SauceDemoUiTests.Tests
{
    /// <summary>
    /// 13-зертхана: OrderCalculator-дың модульдік тесттері.
    /// Браузер ашпайды (BaseTest-тен мұра алмайды) — бір секундта орындалады,
    /// сондықтан түтін (Smoke) жиынтығына да, толық регрессияға (Regression) да кіреді.
    /// </summary>
    [TestFixture]
    [Category("Unit")]
    [Category("Smoke")]
    [Category("Regression")]
    public class OrderCalculatorTests
    {
        // ---------- Subtotal ----------

        [Test, Description("TC-U01: Бағалардың қосындысы")]
        public void Subtotal_TwoPrices_ReturnsSum()
        {
            Assert.That(OrderCalculator.Subtotal(10.00m, 15.00m), Is.EqualTo(25.00m));
        }

        [Test, Description("TC-U02: Бос себет → 0")]
        public void Subtotal_NoPrices_ReturnsZero()
        {
            Assert.That(OrderCalculator.Subtotal(), Is.EqualTo(0m));
        }

        [Test, Description("TC-U03: Теріс баға → қате")]
        public void Subtotal_NegativePrice_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => OrderCalculator.Subtotal(10m, -1m));
        }

        // ---------- Tax ----------

        [TestCase(0.00, 0.00)]
        [TestCase(10.00, 0.80)]
        [TestCase(12.50, 1.00)]
        [TestCase(50.00, 4.00)]
        [TestCase(100.00, 8.00)]
        [Description("TC-U04: Салық 8%")]
        public void Tax_RoundAmounts_Returns8Percent(decimal subtotal, decimal expectedTax)
        {
            Assert.That(OrderCalculator.Tax(subtotal), Is.EqualTo(expectedTax));
        }

        [Test, Description("TC-U05: Теріс сома → қате")]
        public void Tax_NegativeSubtotal_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => OrderCalculator.Tax(-5m));
        }

        // ---------- Total ----------

        [Test, Description("TC-U06: Total = Subtotal + Tax")]
        public void Total_TwoPrices_ReturnsSubtotalPlusTax()
        {
            // 10 + 15 = 25; 25 × 8% = 2.00; барлығы 27.00
            Assert.That(OrderCalculator.Total(10.00m, 15.00m), Is.EqualTo(27.00m));
        }

        // ---------- ParseMoney ----------

        [TestCase("$29.99", 29.99)]
        [TestCase("Item total: $39.98", 39.98)]
        [TestCase("Tax: $3.20", 3.20)]
        [Description("TC-U07: Сайттағы мәтіннен соманы алу")]
        public void ParseMoney_Label_ReturnsNumber(string label, decimal expected)
        {
            Assert.That(OrderCalculator.ParseMoney(label), Is.EqualTo(expected));
        }
    }
}
