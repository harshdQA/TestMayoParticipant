using NUnit.Framework;
using AppiumTests.Pages;

namespace AppiumTests.Base;

/// <summary>
/// Intermediate base class for any fixture that needs to start on the Login screen.
/// Navigates from the Landing screen to the B2C Login screen once per fixture,
/// and closes the Chrome tab after the fixture completes.
/// Inherit this instead of LandingPageTestBase when your tests begin on the Login screen.
/// </summary>
public abstract class LoginPageTestBase : LandingPageTestBase
{
    protected LoginPage LoginPage = null!;

    [OneTimeSetUp]
    public void LoginPageSetUp()
    {
        LoginPage = LandingPage.TapLoginButton();
        Assert.That(LoginPage.IsLoginScreenDisplayed(30), Is.True,
            "Login screen did not appear after tapping 'Log in'. Aborting fixture.");
        Log("Login screen confirmed.");
    }

    [OneTimeTearDown]
    public void LoginPageTearDown()
    {
        try { LoginPage.CloseLoginTab(); } catch { /* best effort */ }
    }
}
