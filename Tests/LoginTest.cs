using NUnit.Framework;
using AppiumTests.Base;
using AppiumTests.Config;

namespace AppiumTests.Tests;

/// <summary>
/// Positive end-to-end login test.
/// Verifies that a user with valid credentials can successfully authenticate
/// from the Landing screen through to a logged-in state.
///
/// Navigation to the login screen is provided by LoginPageTestBase.
/// Requires TestData__DefaultUser__Username and TestData__DefaultUser__Password
/// to be set in your .env file or Azure pipeline variables.
/// </summary>
[TestFixture]
[Category("Login")]
public class LoginTest : LoginPageTestBase
{
    [Test]
    [Description("Verify a user with valid credentials can successfully log in")]
    public void Test_Login_ValidCredentials_Success()
    {
        LoginPage.Login(AppConfig.TestUsername, AppConfig.TestPassword);

        Assert.That(LoginPage.IsLoginScreenDisplayed(5), Is.False,
            "User should no longer be on the B2C login screen after a successful login");

        TakeScreenshot("Login_Success");
    }
}
