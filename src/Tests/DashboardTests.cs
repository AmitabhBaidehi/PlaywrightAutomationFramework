using System.Threading.Tasks;
using NUnit.Framework;
using PlaywrightAutomationFramework.Core;
using PlaywrightAutomationFramework.Pages;

namespace PlaywrightAutomationFramework.Tests;

[TestFixture]
public class DashboardTests : BaseTest
{
    private DashboardPage _dashboardPage = null!;

    [SetUp]
    public async Task SetupDashboardAsync()
    {
        var loginPage = new LoginPage(Page, Settings.BaseUrl);
        await loginPage.NavigateAsync();
        await loginPage.LoginAsync("standard_user", "secret_sauce");
        
        _dashboardPage = new DashboardPage(Page);
        var isDashboardLoaded = await _dashboardPage.IsDashboardDisplayedAsync();
        Assert.That(isDashboardLoaded, Is.True, "Precondition failed: Login to dashboard was not successful.");
    }

    [Test]
    public async Task Dashboard_DisplaysExpectedInventoryItems()
    {
        var itemCount = await _dashboardPage.GetInventoryItemCountAsync();

        Assert.That(itemCount, Is.GreaterThan(0), "Inventory should contain available product items.");
        Assert.That(itemCount, Is.EqualTo(6), "Expected 6 product items on Saucedemo dashboard.");
    }

    [Test]
    public async Task Logout_NavigatesBackToLoginPage()
    {
        await _dashboardPage.ClickLogoutAsync();

        var loginPage = new LoginPage(Page, Settings.BaseUrl);
        var isLoginPageDisplayed = await loginPage.IsLoginPageDisplayedAsync();

        Assert.That(isLoginPageDisplayed, Is.True, "Logout action should navigate back to the login page.");
    }
}
