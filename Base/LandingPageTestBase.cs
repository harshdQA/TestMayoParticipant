using NUnit.Framework;
using AppiumTests.Pages;

namespace AppiumTests.Base;

/// <summary>
/// Intermediate base class for any fixture that needs to start on the Landing screen.
/// Handles navigation to and verification of the landing screen once per fixture.
/// Inherit this instead of BaseTest when your tests begin on the Landing screen.
/// </summary>
public abstract class LandingPageTestBase : BaseTest
{
    protected LandingPage LandingPage = null!;

    [OneTimeSetUp]
    public void LandingPageSetUp()
    {
        LandingPage = new LandingPage(Driver);
        Log("Waiting for Landing screen to be ready...");

        bool ready = LandingPage.IsLandingScreenDisplayed(60);
        if (!ready)
        {
            Log("Landing screen not ready — restarting app once...");
            RestartApp();
            ready = LandingPage.IsLandingScreenDisplayed(60);
            Assert.That(ready, Is.True,
                "App failed to reach the Landing screen after restart. Aborting fixture.");
        }

        Log("Landing screen confirmed.");
    }
}
