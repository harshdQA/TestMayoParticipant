using NUnit.Framework;
using AppiumTests.Base;

namespace AppiumTests.Tests;

/// <summary>
/// Read-only UI presence checks for the Mayo Clinic B2C Login screen.
/// Navigation to the login screen and tab teardown are handled by LoginPageTestBase.
/// All tests here are stateless — they only read UI state, never mutate it.
/// </summary>
[TestFixture]
[Category("LoginScreen")]
public class LoginScreenTests : LoginPageTestBase
{
    [Test, Order(0)]
    [Description("Verify navigation from Landing to Login screen succeeded")]
    public void Test_Navigation_ToLoginScreen()
    {
        Assert.That(LoginPage.IsLoginScreenDisplayed(30), Is.True,
            "Login screen should be fully loaded and displayed");
    }

    [Test, Order(2)]
    [Description("Verify the Welcome text is shown on the login screen")]
    public void Test_LoginScreen_WelcomeText()
    {
        var welcomeText = LoginPage.GetWelcomeText();
        Assert.That(welcomeText, Is.EqualTo("Welcome"),
            "Welcome text should be displayed on login screen");
    }

    [Test, Order(3)]
    [Description("Verify the login header shows the correct app name")]
    public void Test_LoginScreen_HeaderText()
    {
        var header = LoginPage.GetLoginHeaderText();
        Assert.That(header, Does.Contain("Research Beyond"),
            "Login header should contain 'Research Beyond'");
    }

    [Test, Order(4)]
    [Description("Verify the URL bar shows the B2C login domain")]
    public void Test_LoginScreen_UrlBar()
    {
        var url = LoginPage.GetUrlBarText();
        Assert.That(url, Does.Contain("b2clogin.com"),
            "URL bar should show the Mayo B2C login domain");
    }

    [Test, Order(5)]
    [Description("Verify the username input field is displayed")]
    public void Test_LoginScreen_UsernameFieldDisplayed()
    {
        Assert.That(LoginPage.IsUsernameFieldDisplayed(), Is.True,
            "Username field should be visible");
    }

    [Test, Order(6)]
    [Description("Verify the password input field is displayed")]
    public void Test_LoginScreen_PasswordFieldDisplayed()
    {
        Assert.That(LoginPage.IsPasswordFieldDisplayed(), Is.True,
            "Password field should be visible");
    }

    [Test, Order(7)]
    [Description("Verify the 'Forgot username or password?' link is displayed")]
    public void Test_LoginScreen_ForgotPasswordLinkDisplayed()
    {
        Assert.That(LoginPage.IsForgotPasswordLinkDisplayed(), Is.True,
            "Forgot password link should be visible");
    }

    [Test, Order(8)]
    [Description("Verify the 'Create one now' link is displayed")]
    public void Test_LoginScreen_CreateAccountLinkDisplayed()
    {
        Assert.That(LoginPage.IsCreateAccountLinkDisplayed(), Is.True,
            "Create account link should be visible");
    }
}
