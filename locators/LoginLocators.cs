namespace PARABANK.TEST.locators
{
    public class LoginLocators
    {
        public string LoginUsernameField => "input[name='username']";
        public string LoginPasswordField => "input[name='password']";
        public string LoginButton => "input[value='Log In']";
        public string LoginErrorMessage => "span.error";
        public string AccountOverviewLink => "a[href*='overview.htm']";
    }
}