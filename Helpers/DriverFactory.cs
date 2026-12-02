using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemoUiTests.Helpers
{
    /// <summary>
    /// Браузерді құру. Selenium 4.6+ құрамындағы Selenium Manager
    /// chromedriver-ді өзі жүктейді — қолмен орнатудың қажеті жоқ.
    /// </summary>
    public static class DriverFactory
    {
        /// <summary>
        /// Тест CI серверінде орындалып жатыр ма? GitHub Actions пен GitLab CI
        /// CI=true айнымалысын өздері орнатады.
        /// </summary>
        public static bool IsCi =>
            string.Equals(Environment.GetEnvironmentVariable("CI"), "true", StringComparison.OrdinalIgnoreCase);

        public static IWebDriver CreateChrome()
        {
            var options = new ChromeOptions();

            // HEADLESS=1 немесе CI серверінде — браузер терезесіз іске қосылады
            if (Environment.GetEnvironmentVariable("HEADLESS") == "1" || IsCi)
                options.AddArgument("--headless=new");

            // Linux CI контейнерінде Chrome тұрақты жұмыс істеуі үшін
            if (IsCi)
            {
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
            }

            options.AddArgument("--window-size=1366,900");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-features=PasswordLeakDetection");

            // Chrome-ның «құпиясөзді сақтау/ауыстыру» терезелері тестке кедергі келтірмеуі үшін
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_enabled", false);
            options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

            IWebDriver driver = new ChromeDriver(options);

            // Айқын емес (implicit) күтуді 0-де қалдырамыз — тек айқын (explicit) күту қолданылады
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
            return driver;
        }
    }
}
