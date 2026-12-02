using NUnit.Framework;
using SauceDemoUiTests.Helpers;
using SauceDemoUiTests.Pages;

namespace SauceDemoUiTests.Tests
{
    /// <summary>4-тапсырма: көп қадамды сценарий — себетке қосу және тапсырыс рәсімдеу.</summary>
    [TestFixture]
    [Category("Checkout")]
    [Category("Regression")]   // 13-зертхана: толық регрессиялық жиынтыққа кіреді
    public class CheckoutTests : BaseTest
    {
        private InventoryPage _inventory;

        [SetUp]
        public void LoginFirst()
        {
            _inventory = new LoginPage(Driver).Open()
                .LoginAs(TestData.StandardUser, TestData.Password);
        }

        [Test, Description("TC-C01: Екі тауарды себетке қосып, тапсырысты толық рәсімдеу")]
        [Category("Smoke")]    // негізгі бизнес-сценарий — түтін тестіне кіреді
        public void Checkout_TwoProducts_OrderCompleted()
        {
            // 1. Себетке екі тауар қосу
            _inventory.AddToCart(TestData.Backpack)
                      .AddToCart(TestData.BikeLight)
                      .WaitCartCount(2);
            Assert.That(_inventory.CartCount, Is.EqualTo(2), "Себет белгісі 2 болуы керек");

            // 2. Себетті ашу және құрамын тексеру
            var cart = _inventory.OpenCart();
            Assert.That(cart.ItemNames,
                Is.EquivalentTo(new[] { TestData.Backpack, TestData.BikeLight }));

            // 3. Сатып алушы деректерін енгізу
            var overview = cart.Checkout()
                               .FillAndContinue("Бауыржан", "Тоганасов", "010000");

            // 4. Сомаларды тексеру: күтілетін мәндерді OrderCalculator есептейді
            //    29.99 + 9.99 = 39.98; салық 8% = 3.20; барлығы 43.18
            var expectedSubtotal = OrderCalculator.Subtotal(TestData.BackpackPrice, TestData.BikeLightPrice);
            var expectedTax = OrderCalculator.Tax(expectedSubtotal);
            var expectedTotal = OrderCalculator.Total(TestData.BackpackPrice, TestData.BikeLightPrice);

            Assert.Multiple(() =>
            {
                Assert.That(overview.ItemNames, Has.Count.EqualTo(2));
                Assert.That(overview.Subtotal, Is.EqualTo(expectedSubtotal), "Item total");
                Assert.That(overview.Tax, Is.EqualTo(expectedTax), "Tax (8%)");
                Assert.That(overview.Total, Is.EqualTo(expectedTotal), "Total");
            });

            // 5. Тапсырысты аяқтау
            var complete = overview.Finish();
            Assert.That(complete.Header, Is.EqualTo(TestData.OrderCompleteHeader));
        }

        [Test, Description("TC-C02: Аты бос → 'First Name is required'")]
        public void Checkout_EmptyFirstName_ShowsError()
        {
            var info = _inventory.AddToCart(TestData.Backpack).OpenCart().Checkout();
            info.FillExpectingError("", "Тоганасов", "010000");
            Assert.That(info.ErrorMessage, Is.EqualTo(TestData.ErrFirstNameRequired));
        }

        [Test, Description("TC-C03: Пошта индексі бос → 'Postal Code is required'")]
        public void Checkout_EmptyPostalCode_ShowsError()
        {
            var info = _inventory.AddToCart(TestData.Backpack).OpenCart().Checkout();
            info.FillExpectingError("Бауыржан", "Тоганасов", "");
            Assert.That(info.ErrorMessage, Is.EqualTo(TestData.ErrPostalCodeRequired));
        }
    }
}
