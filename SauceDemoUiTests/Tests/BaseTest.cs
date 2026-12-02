using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using SauceDemoUiTests.Helpers;

namespace SauceDemoUiTests.Tests
{
    /// <summary>
    /// Барлық UI тесттерге ортақ базалық класс:
    ///  [SetUp]    — әр тест алдында браузерді ашады;
    ///  [TearDown] — тест құласа скриншот сақтайды, содан кейін браузерді жабады.
    /// </summary>
    public abstract class BaseTest
    {
        protected IWebDriver Driver;

        [SetUp]
        public void SetUp()
        {
            Driver = DriverFactory.CreateChrome();
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
                    SaveScreenshot();
            }
            finally
            {
                Driver?.Quit();
                Driver?.Dispose();
            }
        }

        private void SaveScreenshot()
        {
            try
            {
                var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
                Directory.CreateDirectory(dir);

                var safeName = string.Concat(TestContext.CurrentContext.Test.Name
                    .Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
                var file = Path.Combine(dir, $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

                ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(file);

                // Скриншот TRX/HTML есебіне тіркеме ретінде қосылады
                TestContext.AddTestAttachment(file, "Құлаған тест скриншоты");
                TestContext.Progress.WriteLine($"[Скриншот сақталды] {file}");
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine($"Скриншот сақталмады: {ex.Message}");
            }
        }
    }
}
