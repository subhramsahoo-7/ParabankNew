using FluentAssertions;
using PARABANK.TEST.Pages;
using Reqnroll;

namespace PARABANK.TEST.Steps
{
    [Binding]
    public class LoginSteps
    {
        private readonly LoginPage _loginPage;
        private readonly HomePage _homePage;

        public LoginSteps(LoginPage loginPage, HomePage homePage)
        {
            _loginPage = loginPage;
            _homePage = homePage;
        }

        [Given(@"I navigate to the login page")]
        public async Task Navigate()
        {
            await _loginPage.NavigateAsync();
        }

        [When(@"I enter valid username and password")]
        public async Task ValidLogin()
        {
            await _loginPage.LoginAsync("jyoti", "test1");
        }

        [When(@"I enter invalid username and password")]
        public async Task InvalidLogin()
        {
            await _loginPage.LoginAsync("wronguser", "wrongpass");
        }

        [When(@"I leave the login username field empty")]
        public async Task EmptyUsername()
        {
            await _loginPage.LoginAsync("", "test1");
        }

        [When(@"I leave the password field empty")]
        public async Task EmptyPassword()
        {
            await _loginPage.LoginAsync("jyoti", "");
        }

        [Then(@"I should see login error ""(.*)""")]
        public async Task VerifyLoginError(string expectedMessage)
        {
            var actualMessage = await _loginPage.GetErrorMessageAsync();

            actualMessage.Should().NotBe("No error message found",
                because: "an error message should be displayed when login fails");

            actualMessage.Should().Be(expectedMessage,
                because: "the error message should match exactly what the application shows");
        }

        [Then(@"I should see the login account overview page")]
        public async Task VerifyLogin()
        {
            var isLoggedIn = await _homePage.IsLoggedInAsync();
            isLoggedIn.Should().BeTrue("the account overview page should be visible after successful login");
        }
    }
}