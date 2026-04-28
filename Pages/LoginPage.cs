using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using AppiumTests.Base;
using AppiumTests.Config;

namespace AppiumTests.Pages;

/// <summary>
/// Page Object for the B2C Login screen (Chrome Custom Tab / WebView).
/// This screen appears after tapping "Log in" on the home screen.
/// </summary>
public class LoginPage : BasePage
{
    // ── Locators ──────────────────────────────────────────────
    private readonly By _welcomeText = By.XPath("//*[contains(@text, 'Welcome')]");
    private readonly By _loginHeader = By.XPath("//*[contains(@text, 'Log in to Research Beyond')]");
    private readonly By _usernameField = By.XPath("//*[@resource-id='signInName']");
    private readonly By _passwordField = By.XPath("//*[@resource-id='password']");
    private readonly By _showPasswordButton = MobileBy.AccessibilityId(
        "Show password (Caution, if you are using a screen reader, your password will be read aloud and people around you may hear it as you type). Enter Password as plain text.");
    private readonly By _loginButton = By.XPath("//*[@resource-id='next' or @text='Sign in']");
    private readonly By _forgotPasswordLink = By.XPath("//*[@resource-id='CredentialRecoveryLink' or contains(@text, 'Forgot')]");
    private readonly By _createAccountLink = By.XPath("//*[@resource-id='CreateAccountLink' or contains(@text, 'Create')]");
    private readonly By _accountHelpLink = MobileBy.Id("AccountHelpLink");
    private readonly By _closeTabButton = MobileBy.Id("com.android.chrome:id/close_button");
    private readonly By _urlBar = MobileBy.Id("com.android.chrome:id/url_bar");

    public LoginPage(AndroidDriver driver) : base(driver)
    {
        // Don't switch context in constructor - wait until needed
    }

    // ── Actions ───────────────────────────────────────────────

    /// <summary>
    /// Verify the login screen is displayed.
    /// </summary>
    public bool IsLoginScreenDisplayed(int timeoutSeconds = 2)
    {
        // Use very short timeout for probing
        bool isWelcome = IsElementDisplayed(_welcomeText, timeoutSeconds);
        return isWelcome;
    }

    /// <summary>
    /// Get the welcome header text.
    /// </summary>
    public string GetWelcomeText()
    {
        return WaitAndGetText(_welcomeText);
    }

    /// <summary>
    /// Get the login sub-header text.
    /// </summary>
    public string GetLoginHeaderText()
    {
        return WaitAndGetText(_loginHeader);
    }

    /// <summary>
    /// Get the URL displayed in the Chrome Custom Tab address bar.
    /// </summary>
    public string GetUrlBarText()
    {
        return WaitAndGetText(_urlBar);
    }

    /// <summary>
    /// Enter username into the username field.
    /// </summary>
    public LoginPage EnterUsername(string username)
    {
        Log($"Entering username: {username}");
        WaitClearAndType(_usernameField, username);
        return this;
    }

    /// <summary>
    /// Enter password into the password field.
    /// </summary>
    public LoginPage EnterPassword(string password)
    {
        Log("Entering password (masked)");
        WaitClearAndType(_passwordField, password);
        return this;
    }

    /// <summary>
    /// Tap the Show Password toggle button.
    /// </summary>
    public LoginPage TapShowPassword()
    {
        WaitAndClick(_showPasswordButton);
        return this;
    }

    /// <summary>
    /// Tap the Log in button on the B2C login form.
    /// </summary>
    public void TapLoginButton()
    {
        Log("Tapping 'Sign in' button on B2C form");
        WaitAndClick(_loginButton);
    }

    /// <summary>
    /// Perform a complete login flow: enter credentials and tap login.
    /// </summary>
    public void Login(string username, string password)
    {
        EnterUsername(username);
        EnterPassword(password);
        TapLoginButton();
    }

    /// <summary>
    /// Tap the "Forgot username or password?" link.
    /// </summary>
    public void TapForgotPasswordLink()
    {
        WaitAndClick(_forgotPasswordLink);
    }

    /// <summary>
    /// Tap the "Create one now" link.
    /// </summary>
    public void TapCreateAccountLink()
    {
        WaitAndClick(_createAccountLink);
    }

    /// <summary>
    /// Tap the "Account help" link.
    /// </summary>
    public void TapAccountHelpLink()
    {
        WaitAndClick(_accountHelpLink);
    }

    /// <summary>
    /// Close the Chrome Custom Tab and go back to the landing screen.
    /// </summary>
    public LandingPage CloseLoginTab()
    {
        Log("Closing Chrome Custom Tab");
        SwitchToNativeContext();
        WaitAndClick(_closeTabButton);
        return new LandingPage(Driver);
    }

    /// <summary>
    /// Check if the username field is displayed.
    /// </summary>
    public bool IsUsernameFieldDisplayed()
    {
        return IsElementDisplayed(_usernameField);
    }

    /// <summary>
    /// Check if the password field is displayed.
    /// </summary>
    public bool IsPasswordFieldDisplayed()
    {
        return IsElementDisplayed(_passwordField);
    }

    /// <summary>
    /// Check if the forgot password link is displayed.
    /// </summary>
    public bool IsForgotPasswordLinkDisplayed()
    {
        return IsElementDisplayed(_forgotPasswordLink);
    }

    /// <summary>
    /// Check if the create account link is displayed.
    /// </summary>
    public bool IsCreateAccountLinkDisplayed()
    {
        return IsElementDisplayed(_createAccountLink);
    }
}
