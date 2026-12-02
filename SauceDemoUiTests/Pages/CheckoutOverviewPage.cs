using System.Globalization;
using OpenQA.Selenium;

namespace SauceDemoUiTests.Pages
{
    /// <summary>Тапсырыс рәсімдеу, 2-қадам: тапсырысқа шолу (/checkout-step-two.html).</summary>
    public class CheckoutOverviewPage : BasePage
    {
        private readonly By _itemNames = By.ClassName("inventory_item_name");
        private readonly By _subtotal = By.ClassName("summary_subtotal_label"); // "Item total: $39.98"
        private readonly By _tax = By.ClassName("summary_tax_label");           // "Tax: $3.20"
        private readonly By _total = By.ClassName("summary_total_label");       // "Total: $43.18"
        private readonly By _finish = By.CssSelector("[data-test='finish']");

        public CheckoutOverviewPage(IWebDriver driver) : base(driver) { }

        public void WaitLoaded()
        {
            WaitUrlContains("checkout-step-two.html");
            WaitVisible(_finish);
        }

        public IReadOnlyList<string> ItemNames =>
            Driver.FindElements(_itemNames).Select(e => e.Text).ToList();

        public decimal Subtotal => ParseMoney(TextOf(_subtotal));
        public decimal Tax => ParseMoney(TextOf(_tax));
        public decimal Total => ParseMoney(TextOf(_total));

        public CheckoutCompletePage Finish()
        {
            Click(_finish);
            var page = new CheckoutCompletePage(Driver);
            page.WaitLoaded();
            return page;
        }

        /// <summary>"Item total: $39.98" → 39.98</summary>
        private static decimal ParseMoney(string label)
        {
            var value = label.Substring(label.IndexOf('$') + 1);
            return decimal.Parse(value, CultureInfo.InvariantCulture);
        }
    }
}
