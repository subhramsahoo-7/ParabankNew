using Microsoft.Playwright;
using Reqnroll;
using PARABANK.TEST.Pages;

namespace PARABANK.TEST.Hooks
{
    [Binding]
    public class Hooks
    {
        private IPlaywright? _playwright;
        private IBrowser? _browser;
        private IBrowserContext? _context;
        private IPage? _page;

       [BeforeScenario]
public async Task Setup(ScenarioContext scenarioContext)
{
    Console.WriteLine("Launching browser...");

    _playwright = await Playwright.CreateAsync();

    _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
   
    {
        Headless = false,
        SlowMo = 500
    });
    Console.WriteLine("Browser launched successfully");

    _context = await _browser.NewContextAsync();
    _page = await _context.NewPageAsync();

    scenarioContext.ScenarioContainer.RegisterInstanceAs<IPage>(_page);
    scenarioContext.ScenarioContainer.RegisterTypeAs<RegisterPage, RegisterPage>();
    scenarioContext.ScenarioContainer.RegisterTypeAs<LoginPage, LoginPage>();

    AllureHooks.TestPage = _page;
}
        [AfterScenario]
        public async Task TearDown()
        {
            if (_context != null)
                await _context.CloseAsync();

            if (_browser != null)
                await _browser.CloseAsync();

            _playwright?.Dispose();
        }
    }
}