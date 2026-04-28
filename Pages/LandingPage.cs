using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using AppiumTests.Base;
using AppiumTests.Config;

namespace AppiumTests.Pages;

/// <summary>
/// Page Object for the Mayo Clinic Landing screen (pre-login native screen).
/// This is the first screen shown after the Splash screen.
/// </summary>
public class LandingPage : BasePage
{
    // ── Locators ──────────────────────────────────────────────
    private readonly By _logoButton = By.XPath("//*[@resource-id='login.logo.button']");
    private readonly By _loginTileContainer = By.XPath("//*[@resource-id='login.tile.container']");
    private readonly By _titleText = MobileBy.AndroidUIAutomator(
        "new UiSelector().text(\"Research Beyond Walls\")");
    private readonly By _subtitleText = MobileBy.AndroidUIAutomator(
        "new UiSelector().text(\"Please login using your patient portal username and password\")");
    private readonly By _loginButton = MobileBy.AccessibilityId("Log in");
    private readonly By _logButton = MobileBy.AndroidUIAutomator(
        "new UiSelector().text(\"LOG\")");
    private readonly By _chromeCloseButton = MobileBy.Id("com.android.chrome:id/close_button");

    public LandingPage(AndroidDriver driver) : base(driver) { }

    // ── Actions ───────────────────────────────────────────────

    /// <summary>
    /// Verify the landing screen is displayed by checking key elements.
    /// </summary>
    public bool IsLandingScreenDisplayed(int timeoutSeconds = 5)
    {
        // For speed, we only check the main title text. 
        // If the title is there, we are on the Landing screen.
        bool isDisplayed = IsElementDisplayed(_titleText, timeoutSeconds);
        Log($"Is Landing screen displayed? {isDisplayed}");
        return isDisplayed;
    }

    /// <summary>
    /// Get the title text displayed on the landing screen.
    /// </summary>
    public string GetTitleText()
    {
        return WaitAndGetText(_titleText);
    }

    /// <summary>
    /// Get the subtitle / description text.
    /// </summary>
    public string GetSubtitleText()
    {
        return WaitAndGetText(_subtitleText);
    }

    /// <summary>
    /// Check if the Mayo Clinic logo is displayed.
    /// </summary>
    public bool IsLogoDisplayed()
    {
        bool isDisplayed = IsElementDisplayed(_logoButton);
        Log($"Is Logo displayed? {isDisplayed}");
        return isDisplayed;
    }

    /// <summary>
    /// Check if the login tile container is displayed.
    /// </summary>
    public bool IsLoginTileDisplayed()
    {
        bool isDisplayed = IsElementDisplayed(_loginTileContainer);
        Log($"Is Login tile container displayed? {isDisplayed}");
        return isDisplayed;
    }

    /// <summary>
    /// Tap the "Log in" button to navigate to the login webview.
    /// </summary>
    public LoginPage TapLoginButton()
    {
        Log("Tapping 'Log in' button on Landing screen");
        WaitAndClick(_loginButton);
        return new LoginPage(Driver);
    }

    /// <summary>
    /// Tap the LOG button (bottom-right floating button).
    /// </summary>
    public void TapLogButton()
    {
        WaitAndClick(_logButton);
    }

    /// <summary>
    /// Tap the Mayo Clinic logo (hidden/debug action).
    /// </summary>
    public void TapLogo()
    {
        WaitAndClick(_logoButton);
    }
}
