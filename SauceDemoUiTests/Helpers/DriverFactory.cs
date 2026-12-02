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
        public static IWebDriver CreateChrome()
        {
            var options = new ChromeOptions();

            // HEADLESS=1 болса — браузер терезесіз іске қосылады (CI үшін)
            if (Environment.GetEnvironmentVariable("HEADLESS") == "1")
                options.AddArgument("--headless=new");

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
