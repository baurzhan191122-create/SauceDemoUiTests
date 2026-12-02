using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemoUiTests.Pages
{
    /// <summary>
    /// Барлық Page Object кластарына ортақ базалық класс.
    /// Мұнда айқын күту (WebDriverWait) әдістері жинақталған — Thread.Sleep қолданылмайды.
    /// </summary>
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            Wait.IgnoreExceptionTypes(typeof(NoSuchElementException),
                                      typeof(StaleElementReferenceException));
        }

        /// <summary>Элемент DOM-да пайда болып, көрінгенше күтеді.</summary>
        protected IWebElement WaitVisible(By locator) =>
            Wait.Until(d =>
            {
                var el = d.FindElement(locator);
                return el.Displayed ? el : null;
            });

        /// <summary>Элемент көрініп, белсенді (басуға болатын) болғанша күтеді.</summary>
        protected IWebElement WaitClickable(By locator) =>
            Wait.Until(d =>
            {
                var el = d.FindElement(locator);
                return el.Displayed && el.Enabled ? el : null;
            });

        protected void Click(By locator) => WaitClickable(locator).Click();

        protected void Type(By locator, string text)
        {
            var el = WaitVisible(locator);
            el.Clear();
            if (!string.IsNullOrEmpty(text))
                el.SendKeys(text);
        }

        protected string TextOf(By locator) => WaitVisible(locator).Text;

        /// <summary>URL берілген бөлікті қамтығанша күтеді.</summary>
        public void WaitUrlContains(string part) => Wait.Until(d => d.Url.Contains(part));

        public string CurrentUrl => Driver.Url;
    }
}
