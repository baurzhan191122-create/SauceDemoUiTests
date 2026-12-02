using NUnit.Framework;
using SauceDemoUiTests.Helpers;
using SauceDemoUiTests.Pages;

namespace SauceDemoUiTests.Tests
{
    /// <summary>
    /// 7-тапсырма: скриншот механизмін көрсету үшін ӘДЕЙІ құлайтын тест.
    /// [Explicit] — жалпы іске қосуда орындалмайды, тек жеке шақырғанда:
    ///   dotnet test --filter "FullyQualifiedName~ScreenshotDemo"
    /// </summary>
    [TestFixture]
    [Category("Demo")]
    [Explicit("Скриншотты көрсетуге арналған әдейі құлайтын тест")]
    public class ScreenshotDemoTests : BaseTest
    {
        [Test]
        public void Demo_WrongExpectedTitle_FailsAndSavesScreenshot()
        {
            var inventory = new LoginPage(Driver).Open()
                .LoginAs(TestData.StandardUser, TestData.Password);

            // Әдейі қате күтілетін мән — тест құлайды, TearDown скриншот сақтайды
            Assert.That(inventory.Title, Is.EqualTo("Тауарлар"));
        }
    }
}
