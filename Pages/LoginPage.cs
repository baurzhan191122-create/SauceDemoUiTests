using OpenQA.Selenium;
using SauceDemoUiTests.Helpers;

namespace SauceDemoUiTests.Pages
{
    /// <summary>Кіру беті (https://www.saucedemo.com/).</summary>
    public class LoginPage : BasePage
    {
        // Тұрақты локаторлар — data-test атрибуттары
        private readonly By _username = By.CssSelector("[data-test='username']");
        private readonly By _password = By.CssSelector("[data-test='password']");
        private readonly By _loginButton = By.CssSelector("[data-test='login-button']");
        private readonly By _error = By.CssSelector("[data-test='error']");

        public LoginPage(IWebDriver driver) : base(driver) { }

        public LoginPage Open()
        {
            Driver.Navigate().GoToUrl(TestData.BaseUrl);
            WaitVisible(_loginButton);
            return this;
        }

        /// <summary>Сәтті кіру — тауарлар бетін қайтарады.</summary>
        public InventoryPage LoginAs(string user, string password)
        {
            Submit(user, password);
            var inventory = new InventoryPage(Driver);
            inventory.WaitLoaded();
            return inventory;
        }

        /// <summary>Сәтсіз кіру — осы бетте қалады (қате хабарламасын тексеру үшін).</summary>
        public LoginPage LoginExpectingError(string user, string password)
        {
            Submit(user, password);
            WaitVisible(_error);
            return this;
        }

        private void Submit(string user, string password)
        {
            Type(_username, user);
            Type(_password, password);
            Click(_loginButton);
        }

        public string ErrorMessage => TextOf(_error);
    }
}
