using NUnit.Framework;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using Allure.Net.Commons;
using PARABANK.TEST.Pages;
using PARABANK.TEST.Hooks;

namespace PARABANK.TEST.Tests
{
    [TestFixture]
    [AllureNUnit]
    public class RegistrationTests
    {
        private RegisterPage? _registerPage;

        [SetUp]
        public async Task Setup()
        {
       
            _registerPage = new RegisterPage(AllureHooks.TestPage!);
            await _registerPage.NavigateAsync();
        }

        [Test]
        [AllureTag("registration", "positive")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Subhram")]
        public async Task ValidRegistrationTest()
        {
            await _registerPage!.RegisterAsync("testuser", "password123");
            Assert.True(await _registerPage.IsRegisteredAsync(), "Registration should succeed with valid data");
        }

        [Test]
        [AllureTag("registration", "negative")]
        [AllureSeverity(SeverityLevel.normal)]
        [AllureOwner("Subhram")]
        public async Task InvalidRegistrationTest()
        {
            await _registerPage!.RegisterAsync("", ""); // invalid input
            var error = await _registerPage.GetErrorMessageAsync();
            Assert.That(error, Does.Contain("error"), "Registration should fail with invalid data");
        }
    }
}