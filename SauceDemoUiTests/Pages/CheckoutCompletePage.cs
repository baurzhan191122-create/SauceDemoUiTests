using OpenQA.Selenium;

namespace SauceDemoUiTests.Pages
{
    /// <summary>Тапсырыс аяқталды беті (/checkout-complete.html).</summary>
    public class CheckoutCompletePage : BasePage
    {
        private readonly By _header = By.ClassName("complete-header");

        public CheckoutCompletePage(IWebDriver driver) : base(driver) { }

        public void WaitLoaded()
        {
            WaitUrlContains("checkout-complete.html");
            WaitVisible(_header);
        }

        public string Header => TextOf(_header);
    }
}
