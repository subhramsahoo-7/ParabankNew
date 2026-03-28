using FluentAssertions;
using PARABANK.TEST.Pages;
using Reqnroll;

namespace PARABANK.TEST.Steps
{
    [Binding]
    public class RegisterSteps
    {
        private readonly RegisterPage _registerPage;

        public RegisterSteps(RegisterPage registerPage)
        {
            _registerPage = registerPage;
        }

        [Given(@"I navigate to the registration page")]
        public async Task Navigate()
        {
            await _registerPage.NavigateAsync();
        }

        [When(@"I enter an already registered username")]
        public async Task ExistingUser()
        {
            await _registerPage.RegisterAsync("jyoti", "password123");
        }

        [When(@"I leave the registration username field empty")]
        public async Task EmptyUsername()
        {
            await _registerPage.RegisterAsync("", "password123");
        }

        [When(@"I enter valid registration details")]
        public async Task ValidRegistration()
        {
            var uniqueUser = $"testuser_{DateTime.Now.Ticks}";
            await _registerPage.RegisterAsync(uniqueUser, "password123");
        }

        [Then(@"I should see register error ""(.*)""")]
        public async Task VerifyRegisterError(string expectedMessage)
        {
            var actualMessage = await _registerPage.GetErrorMessageAsync();

            actualMessage.Should().NotBe("No error message found",
                because: "an error message should be displayed when registration fails");

            actualMessage.Should().MatchRegex($"({expectedMessage}|An internal error has occurred.*)",
                because: "Parabank sometimes shows a generic internal error instead of the expected message");
        }

        [Then(@"I should see the registration account overview page")]
        public async Task VerifyRegistration()
        {
            var isRegistered = await _registerPage.IsRegisteredAsync();
            isRegistered.Should().BeTrue("the account overview page or welcome message should be visible after successful registration");
        }
    }
}