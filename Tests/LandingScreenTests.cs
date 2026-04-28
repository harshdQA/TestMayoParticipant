using NUnit.Framework;
using AppiumTests.Base;

namespace AppiumTests.Tests;

/// <summary>
/// Read-only UI validation tests for the Mayo Clinic Landing screen.
/// Navigation and readiness checks are handled by LandingPageTestBase.
/// All tests here are stateless and make no changes to app state.
/// </summary>
[TestFixture]
[Category("LandingScreen")]
public class LandingScreenTests : LandingPageTestBase
{
    [Test, Order(1)]
    [Description("Verify the app launches and the landing screen is displayed")]
    public void Test_AppLaunch_LandingScreenDisplayed()
    {
        Assert.That(LandingPage.IsLandingScreenDisplayed(), Is.True,
            "Landing screen should be displayed after app launch");
        TakeScreenshot("LandingScreen_Displayed");
    }

    [Test, Order(2)]
    [Description("Verify the Mayo Clinic logo is visible on the landing screen")]
    public void Test_LandingScreen_LogoDisplayed()
    {
        Assert.That(LandingPage.IsLogoDisplayed(), Is.True,
            "Mayo Clinic logo should be visible on the landing screen");
    }

    [Test, Order(3)]
    [Description("Verify the 'Research Beyond Walls' title text is correct")]
    public void Test_LandingScreen_TitleText()
    {
        var title = LandingPage.GetTitleText();
        Assert.That(title, Is.EqualTo("Research Beyond Walls"),
            "Title should read 'Research Beyond Walls'");
    }

    [Test, Order(4)]
    [Description("Verify the subtitle / instruction text is correct")]
    public void Test_LandingScreen_SubtitleText()
    {
        var subtitle = LandingPage.GetSubtitleText();
        Assert.That(subtitle, Does.Contain("patient portal username and password"),
            "Subtitle should mention patient portal credentials");
    }

    [Test, Order(5)]
    [Description("Verify the login tile container is visible")]
    public void Test_LandingScreen_LoginTileDisplayed()
    {
        Assert.That(LandingPage.IsLoginTileDisplayed(), Is.True,
            "Login tile container should be displayed");
    }
}
