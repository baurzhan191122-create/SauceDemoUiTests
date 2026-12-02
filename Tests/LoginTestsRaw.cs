using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SauceDemoUiTests.Helpers;

namespace SauceDemoUiTests.Tests
{
    /// <summary>
    /// 3-тапсырма: Page Object-ке ДЕЙІНГІ бастапқы нұсқа.
    /// Локаторлар тікелей тест ішінде жазылған — салыстыру үшін қалдырылды.
    /// </summary>
    [TestFixture]
    [Category("Raw")]
    [Category("Regression")]
    public class LoginTestsRaw : BaseTest
    {
        [Test]
        public void Login_ValidUser_OpensInventory_Raw()
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));

            Driver.Navigate().GoToUrl(TestData.BaseUrl);
            Driver.FindElement(By.Id("user-name")).SendKeys(TestData.StandardUser);
            Driver.FindElement(By.Id("password")).SendKeys(TestData.Password);
            Driver.FindElement(By.Id("login-button")).Click();

            // Thread.Sleep орнына — URL өзгергенше айқын күту
            wait.Until(d => d.Url.Contains("inventory"));

            Assert.That(Driver.Url, Does.Contain("inventory"));
        }

        [Test]
        public void Login_WrongPassword_ShowsError_Raw()
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));

            Driver.Navigate().GoToUrl(TestData.BaseUrl);
            Driver.FindElement(By.Id("user-name")).SendKeys(TestData.StandardUser);
            Driver.FindElement(By.Id("password")).SendKeys(TestData.WrongPassword);
            Driver.FindElement(By.Id("login-button")).Click();

            var error = wait.Until(d => d.FindElement(By.CssSelector("[data-test='error']")));

            Assert.That(error.Text, Is.EqualTo(TestData.ErrWrongCredentials));
        }
    }
}
