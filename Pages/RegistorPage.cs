using Microsoft.Playwright;
using System.Threading.Tasks;
using PARABANK.TEST.Hooks;

namespace PARABANK.TEST.Pages
{
    public class RegisterPage
    {
        private readonly IPage _page;

        public RegisterPage(IPage page)
        {
            _page = page;
            AllureHooks.TestPage = _page;
        }

        public async Task NavigateAsync()
        {
            await _page.GotoAsync("https://parabank.parasoft.com/parabank/register.htm");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task RegisterAsync(string username, string password)
        {
            // ✅ Fill ALL required fields
            await _page.FillAsync("#customer\\.firstName", "Test");
            await _page.FillAsync("#customer\\.lastName", "User");
            await _page.FillAsync("#customer\\.address\\.street", "Test Street");
            await _page.FillAsync("#customer\\.address\\.city", "City");
            await _page.FillAsync("#customer\\.address\\.state", "State");
            await _page.FillAsync("#customer\\.address\\.zipCode", "123456");
            await _page.FillAsync("#customer\\.phoneNumber", "9999999999");
            await _page.FillAsync("#customer\\.ssn", "123456789");

            await _page.FillAsync("#customer\\.username", username);
            await _page.FillAsync("#customer\\.password", password);
            await _page.FillAsync("#repeatedPassword", password);

            await _page.ClickAsync("input[value='Register']");
        }

        public async Task<bool> IsRegisteredAsync()
        {
            try
            {
                var text = await _page.InnerTextAsync("#rightPanel");
                return text.Contains("Welcome");
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GetErrorMessageAsync()
        {
            try
            {
                return await _page.InnerTextAsync(".error");
            }
            catch
            {
                return "No error message found";
            }
        }
    }
}