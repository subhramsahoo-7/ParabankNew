using Microsoft.Playwright;
using System.Threading.Tasks;
using PARABANK.TEST.Hooks;

namespace PARABANK.TEST.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        public LoginPage(IPage page)
        {
            _page = page;
            AllureHooks.TestPage = _page; 
        }

        public async Task NavigateAsync()
        {
            await _page.GotoAsync("https://parabank.parasoft.com/parabank/index.htm");
        }

        public async Task LoginAsync(string username, string password)
        {
            await _page.FillAsync("input[name='username']", username);
            await _page.FillAsync("input[name='password']", password);
            await _page.ClickAsync("input[value='Log In']");
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return await _page.InnerTextAsync(".error");
        }
    }
}