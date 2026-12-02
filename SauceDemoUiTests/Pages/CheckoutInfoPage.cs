using OpenQA.Selenium;

namespace SauceDemoUiTests.Pages
{
    /// <summary>Тапсырыс рәсімдеу, 1-қадам: сатып алушы деректері (/checkout-step-one.html).</summary>
    public class CheckoutInfoPage : BasePage
    {
        private readonly By _firstName = By.CssSelector("[data-test='firstName']");
        private readonly By _lastName = By.CssSelector("[data-test='lastName']");
        private readonly By _postalCode = By.CssSelector("[data-test='postalCode']");
        private readonly By _continue = By.CssSelector("[data-test='continue']");
        private readonly By _error = By.CssSelector("[data-test='error']");

        public CheckoutInfoPage(IWebDriver driver) : base(driver) { }

        public void WaitLoaded()
        {
            WaitUrlContains("checkout-step-one.html");
            WaitVisible(_continue);
        }

        private void Fill(string first, string last, string zip)
        {
            Type(_firstName, first);
            Type(_lastName, last);
            Type(_postalCode, zip);
            Click(_continue);
        }

        public CheckoutOverviewPage FillAndContinue(string first, string last, string zip)
        {
            Fill(first, last, zip);
            var overview = new CheckoutOverviewPage(Driver);
            overview.WaitLoaded();
            return overview;
        }

        public CheckoutInfoPage FillExpectingError(string first, string last, string zip)
        {
            Fill(first, last, zip);
            WaitVisible(_error);
            return this;
        }

        public string ErrorMessage => TextOf(_error);
    }
}
