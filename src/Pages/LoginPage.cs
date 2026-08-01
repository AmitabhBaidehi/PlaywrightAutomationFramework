using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightAutomationFramework.Pages;

public class LoginPage
{
    private readonly IPage _page;
    private readonly string _baseUrl;

    private ILocator UsernameInput => _page.Locator("[data-test=\"username\"]");
    private ILocator PasswordInput => _page.Locator("[data-test=\"password\"]");
    private ILocator LoginButton => _page.Locator("[data-test=\"login-button\"]");
    private ILocator ErrorContainer => _page.Locator("[data-test=\"error\"]");

    public LoginPage(IPage page, string baseUrl)
    {
        _page = page;
        _baseUrl = baseUrl;
    }

    public async Task NavigateAsync()
    {
        await _page.GotoAsync(_baseUrl);
    }

    public async Task EnterUsernameAsync(string username)
    {
        await UsernameInput.FillAsync(username);
    }

    public async Task EnterPasswordAsync(string password)
    {
        await PasswordInput.FillAsync(password);
    }

    public async Task ClickLoginAsync()
    {
        await LoginButton.ClickAsync();
    }

    public async Task LoginAsync(string username, string password)
    {
        await EnterUsernameAsync(username);
        await EnterPasswordAsync(password);
        await ClickLoginAsync();
    }

    public async Task<string> GetErrorMessageAsync()
    {
        return await ErrorContainer.TextContentAsync() ?? string.Empty;
    }

    public async Task<bool> IsErrorMessageDisplayedAsync()
    {
        return await ErrorContainer.IsVisibleAsync();
    }

    public async Task<bool> IsLoginPageDisplayedAsync()
    {
        return await LoginButton.IsVisibleAsync();
    }
}
