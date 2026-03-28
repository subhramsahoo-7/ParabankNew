using Microsoft.Playwright;
using PARABANK.TEST.locators;

namespace PARABANK.TEST.Pages
{
    public class HomePage
    {
        private readonly IPage _page;
        private readonly LoginLocators _locators;

        public HomePage(IPage page)
        {
            _page = page;
            _locators = new LoginLocators();
        }

        public async Task<bool> IsLoggedInAsync()
        {
            try
            {
                var element = await _page.WaitForSelectorAsync(_locators.AccountOverviewLink, new()
                {
                    Timeout = 5000,
                    State = WaitForSelectorState.Visible
                });

                return element != null;
            }
            catch
            {
                return false;
            }
        }
    }
}