// 5-ҚАДАМ. Қатені түзеткеннен кейін осы файлды Tests/OrderCalculatorRegressionTests.cs
// деген атпен Tests бумасына көшіріңіз (.txt кеңейтімін алып тастаңыз).
//
// Бұл тест табылған регрессияны браузерсіз, бір секундта қайталайды:
// енді Truncate қайта енгізілсе, UI тестке жетпей-ақ модульдік деңгейде ұсталады.

using NUnit.Framework;
using SauceDemoUiTests.Helpers;

namespace SauceDemoUiTests.Tests
{
    /// <summary>
    /// BUG-001 регрессиясы: салық дөңгелектелудің орнына кесіліп тасталды
    /// (39.98 × 8% = 3.1984 → 3.19 болып шықты, дұрысы 3.20).
    /// </summary>
    [TestFixture]
    [Category("Unit")]
    [Category("Smoke")]
    [Category("Regression")]
    public class OrderCalculatorRegressionTests
    {
        [TestCase(39.98, 3.20)]   // Backpack + Bike Light — қате дәл осы жерде табылды
        [TestCase(29.99, 2.40)]   // 2.3992 → 2.40
        [TestCase(9.99, 0.80)]    // 0.7992 → 0.80
        [TestCase(15.99, 1.28)]   // 1.2792 → 1.28
        [TestCase(7.99, 0.64)]    // 0.6392 → 0.64
        [Description("BUG-001: Салық 2 таңбаға дейін ДӨҢГЕЛЕКТЕЛУІ керек, кесілмеуі керек")]
        public void Tax_FractionalAmount_IsRoundedNotTruncated(decimal subtotal, decimal expectedTax)
        {
            Assert.That(OrderCalculator.Tax(subtotal), Is.EqualTo(expectedTax));
        }

        [Test, Description("BUG-001: Backpack + Bike Light тапсырысының жалпы сомасы 43.18")]
        public void Total_BackpackAndBikeLight_Is43_18()
        {
            Assert.That(OrderCalculator.Total(TestData.BackpackPrice, TestData.BikeLightPrice),
                        Is.EqualTo(43.18m));
        }
    }
}
