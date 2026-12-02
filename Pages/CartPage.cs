using OpenQA.Selenium;

namespace SauceDemoUiTests.Pages
{
    /// <summary>Себет беті (/cart.html).</summary>
    public class CartPage : BasePage
    {
        private readonly By _itemNames = By.ClassName("inventory_item_name");
        private readonly By _checkout = By.CssSelector("[data-test='checkout']");

        public CartPage(IWebDriver driver) : base(driver) { }

        public void WaitLoaded()
        {
            WaitUrlContains("cart.html");
            WaitVisible(_checkout);
        }

        public IReadOnlyList<string> ItemNames =>
            Driver.FindElements(_itemNames).Select(e => e.Text).ToList();

        public CheckoutInfoPage Checkout()
        {
            Click(_checkout);
            var page = new CheckoutInfoPage(Driver);
            page.WaitLoaded();
            return page;
        }
    }
}
