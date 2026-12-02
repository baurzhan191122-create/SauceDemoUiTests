using NUnit.Framework;
using SauceDemoUiTests.Helpers;
using SauceDemoUiTests.Pages;

namespace SauceDemoUiTests.Tests
{
    /// <summary>3, 6-тапсырмалар: кіру сценарийлері (Page Object нұсқасы).</summary>
    [TestFixture]
    [Category("Login")]
    [Category("Regression")]   // 13-зертхана: толық регрессиялық жиынтыққа кіреді
    public class LoginTests : BaseTest
    {
        private LoginPage _login;

        [SetUp]
        public void OpenLoginPage()
        {
            // BaseTest.SetUp алдымен орындалады (браузер ашылады), содан кейін — осы әдіс
            _login = new LoginPage(Driver).Open();
        }

        // ---------- Позитивті сценарий ----------

        [Test, Description("TC-L01: Дұрыс логин/құпиясөз → тауарлар беті ашылады")]
        [Category("Smoke")]
        public void Login_ValidCredentials_OpensInventoryPage()
        {
            var inventory = _login.LoginAs(TestData.StandardUser, TestData.Password);

            Assert.Multiple(() =>
            {
                Assert.That(inventory.CurrentUrl, Does.Contain("inventory.html"));
                Assert.That(inventory.Title, Is.EqualTo("Products"));
            });
        }

        // ---------- Негативті сценарийлер ----------

        [Test, Description("TC-L02: Қате құпиясөз → қате туралы хабарлама")]
        [Category("Smoke")]
        public void Login_WrongPassword_ShowsError()
        {
            _login.LoginExpectingError(TestData.StandardUser, TestData.WrongPassword);

            Assert.Multiple(() =>
            {
                Assert.That(_login.ErrorMessage, Is.EqualTo(TestData.ErrWrongCredentials));
                Assert.That(_login.CurrentUrl, Does.Not.Contain("inventory"));
            });
        }

        [Test, Description("TC-L03: Бос логин → 'Username is required'")]
        public void Login_EmptyUsername_ShowsError()
        {
            _login.LoginExpectingError("", TestData.Password);
            Assert.That(_login.ErrorMessage, Is.EqualTo(TestData.ErrUsernameRequired));
        }

        [Test, Description("TC-L04: Бос құпиясөз → 'Password is required'")]
        public void Login_EmptyPassword_ShowsError()
        {
            _login.LoginExpectingError(TestData.StandardUser, "");
            Assert.That(_login.ErrorMessage, Is.EqualTo(TestData.ErrPasswordRequired));
        }

        [Test, Description("TC-L05: Екі өріс те бос → бірінші логин тексеріледі")]
        public void Login_BothFieldsEmpty_ShowsUsernameError()
        {
            _login.LoginExpectingError("", "");
            Assert.That(_login.ErrorMessage, Is.EqualTo(TestData.ErrUsernameRequired));
        }

        [Test, Description("TC-L06: Бұғатталған пайдаланушы → 'locked out'")]
        public void Login_LockedOutUser_ShowsError()
        {
            _login.LoginExpectingError(TestData.LockedUser, TestData.Password);
            Assert.That(_login.ErrorMessage, Is.EqualTo(TestData.ErrLockedOut));
        }
    }
}
