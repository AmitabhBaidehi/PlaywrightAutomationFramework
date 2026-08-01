using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightAutomationFramework.Pages;

public class DashboardPage
{
    private readonly IPage _page;

    private ILocator Title => _page.Locator(".title");
    private ILocator InventoryItems => _page.Locator(".inventory_item");
    private ILocator MenuButton => _page.Locator("#react-burger-menu-btn");
    private ILocator LogoutLink => _page.Locator("#logout_sidebar_link");

    public DashboardPage(IPage page)
    {
        _page = page;
    }

    public async Task<bool> IsDashboardDisplayedAsync()
    {
        if (await Title.IsVisibleAsync())
        {
            var text = await Title.TextContentAsync();
            return text != null && text.Trim().Equals("Products", System.StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }

    public async Task<string> GetTitleTextAsync()
    {
        return await Title.TextContentAsync() ?? string.Empty;
    }

    public async Task<int> GetInventoryItemCountAsync()
    {
        return await InventoryItems.CountAsync();
    }

    public async Task OpenMenuAsync()
    {
        await MenuButton.ClickAsync();
        await LogoutLink.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible
        });
    }

    public async Task ClickLogoutAsync()
    {
        await OpenMenuAsync();
        await LogoutLink.ClickAsync();
    }
}
