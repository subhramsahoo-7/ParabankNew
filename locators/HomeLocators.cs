namespace PARABANK.TEST.locators
{
    public class HomeLocators
    {
        public string AccountOverviewLink => "a[href*='overview.htm']";
        public string LogoutLink => "a[href*='logout.htm']";
        public string WelcomeMessage => "h1:has-text('Welcome')";
    }
}