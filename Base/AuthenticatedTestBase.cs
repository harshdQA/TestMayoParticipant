using NUnit.Framework;
using AppiumTests.Config;

namespace AppiumTests.Base;

/// <summary>
/// Intermediate base class for any fixture that requires a fully authenticated session.
/// Performs a complete login from the Login screen and lands on the authenticated dashboard.
/// Inherit this when your tests need to start with an active logged-in user.
/// </summary>
public abstract class AuthenticatedTestBase : LoginPageTestBase
{
    [OneTimeSetUp]
    public void AuthenticatedSetUp()
    {
        LoginPage.Login(AppConfig.TestUsername, AppConfig.TestPassword);
        Log("Login submitted — waiting for authenticated state...");
        // TODO: Assert on a dashboard/home element once the post-login screen is mapped.
        // Assert.That(DashboardPage.IsDisplayed(), Is.True, "Dashboard did not load after login.");
    }

    [OneTimeTearDown]
    public void AuthenticatedTearDown()
    {
        // Ensure clean state after authenticated tests
        try { RestartApp(); } catch { /* best effort */ }
    }
}
