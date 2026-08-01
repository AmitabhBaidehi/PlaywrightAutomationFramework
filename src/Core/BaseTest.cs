using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;

namespace PlaywrightAutomationFramework.Core;

[TestFixture]
[Parallelizable(ParallelScope.None)]
public abstract class BaseTest
{
    protected IPlaywright PlaywrightInstance { get; private set; } = null!;
    protected IBrowser Browser { get; private set; } = null!;
    protected IBrowserContext Context { get; private set; } = null!;
    protected IPage Page { get; private set; } = null!;
    protected TestSettings Settings => ConfigReader.Settings;

    [SetUp]
    public async Task BaseSetUpAsync()
    {
        PlaywrightInstance = await BrowserFactory.CreatePlaywrightAsync();
        Browser = await BrowserFactory.CreateBrowserAsync(PlaywrightInstance, Settings);
        Context = await BrowserFactory.CreateContextAsync(Browser, Settings);
        Page = await BrowserFactory.CreatePageAsync(Context);
    }

    [TearDown]
    public async Task BaseTearDownAsync()
    {
        if (Page != null)
        {
            await Page.CloseAsync();
        }

        if (Context != null)
        {
            await Context.CloseAsync();
        }

        if (Browser != null)
        {
            await Browser.CloseAsync();
        }

        PlaywrightInstance?.Dispose();
    }
}
