using OpenQA.Selenium;

namespace SauceDemoUiTests.Pages
{
    /// <summary>Тауарлар тізімі беті (/inventory.html).</summary>
    public class InventoryPage : BasePage
    {
        private readonly By _title = By.ClassName("title");
        private readonly By _cartBadge = By.ClassName("shopping_cart_badge");
        private readonly By _cartLink = By.ClassName("shopping_cart_link");

        public InventoryPage(IWebDriver driver) : base(driver) { }

        public void WaitLoaded()
        {
            WaitUrlContains("inventory.html");
            WaitVisible(_title);
        }

        public string Title => TextOf(_title);

        /// <summary>
        /// Тауарды атауы бойынша себетке қосу.
        /// "Sauce Labs Backpack" → data-test="add-to-cart-sauce-labs-backpack"
        /// </summary>
        public InventoryPage AddToCart(string productName)
        {
            var slug = productName.ToLowerInvariant().Replace(' ', '-');
            Click(By.CssSelector($"[data-test='add-to-cart-{slug}']"));
            // Батырма "Remove"-ға ауысқанша күтеміз — тауар шынымен қосылды
            WaitVisible(By.CssSelector($"[data-test='remove-{slug}']"));
            return this;
        }

        public int CartCount
        {
            get
            {
                var badges = Driver.FindElements(_cartBadge);
                return badges.Count == 0 ? 0 : int.Parse(badges[0].Text);
            }
        }

        /// <summary>Себет белгісінде күтілген сан пайда болғанша күтеді.</summary>
        public InventoryPage WaitCartCount(int expected)
        {
            Wait.Until(_ => CartCount == expected);
            return this;
        }

        public CartPage OpenCart()
        {
            Click(_cartLink);
            var cart = new CartPage(Driver);
            cart.WaitLoaded();
            return cart;
        }
    }
}
