using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightAutomationFramework.Core;

public static class BrowserFactory
{
    public static async Task<IPlaywright> CreatePlaywrightAsync()
    {
        return await Playwright.CreateAsync();
    }

    public static async Task<IBrowser> CreateBrowserAsync(IPlaywright playwright, TestSettings settings)
    {
        var options = new BrowserTypeLaunchOptions
        {
            Headless = settings.Headless,
            Timeout = settings.DefaultTimeout
        };

        return settings.Browser.ToLowerInvariant() switch
        {
            "firefox" => await playwright.Firefox.LaunchAsync(options),
            "webkit" => await playwright.Webkit.LaunchAsync(options),
            _ => await playwright.Chromium.LaunchAsync(options)
        };
    }

    public static async Task<IBrowserContext> CreateContextAsync(IBrowser browser, TestSettings settings)
    {
        var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = settings.BaseUrl,
            ViewportSize = new ViewportSize { Width = 1280, Height = 720 }
        });

        context.SetDefaultTimeout(settings.DefaultTimeout);
        return context;
    }

    public static async Task<IPage> CreatePageAsync(IBrowserContext context)
    {
        return await context.NewPageAsync();
    }
}
