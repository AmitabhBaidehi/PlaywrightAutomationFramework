using System.Threading.Tasks;
using NUnit.Framework;
using PlaywrightAutomationFramework.Core;
using PlaywrightAutomationFramework.Pages;

namespace PlaywrightAutomationFramework.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    private LoginPage _loginPage = null!;

    [SetUp]
    public async Task SetupPageAsync()
    {
        _loginPage = new LoginPage(Page, Settings.BaseUrl);
        await _loginPage.NavigateAsync();
    }

    [Test]
    public async Task SuccessfulLogin_WithValidCredentials_NavigatesToDashboard()
    {
        await _loginPage.LoginAsync("standard_user", "secret_sauce");
        
        var dashboardPage = new DashboardPage(Page);
        var isDisplayed = await dashboardPage.IsDashboardDisplayedAsync();

        Assert.That(isDisplayed, Is.True, "Dashboard page title 'Products' should be displayed upon successful login.");
    }

    [Test]
    public async Task LoginFailure_WithLockedOutUser_DisplaysLockedOutErrorMessage()
    {
        await _loginPage.LoginAsync("locked_out_user", "secret_sauce");

        var errorMessage = await _loginPage.GetErrorMessageAsync();

        Assert.That(errorMessage, Does.Contain("Sorry, this user has been locked out."), "Error message should indicate user is locked out.");
    }

    [Test]
    public async Task LoginFailure_WithInvalidPassword_DisplaysInvalidCredentialsErrorMessage()
    {
        await _loginPage.LoginAsync("standard_user", "invalid_password");

        var errorMessage = await _loginPage.GetErrorMessageAsync();

        Assert.That(errorMessage, Does.Contain("Username and password do not match"), "Error message should indicate credentials do not match.");
    }

    [Test]
    public async Task LoginFailure_WithEmptyCredentials_DisplaysUsernameRequiredErrorMessage()
    {
        await _loginPage.ClickLoginAsync();

        var errorMessage = await _loginPage.GetErrorMessageAsync();

        Assert.That(errorMessage, Does.Contain("Username is required"), "Error message should indicate username is required.");
    }
}
