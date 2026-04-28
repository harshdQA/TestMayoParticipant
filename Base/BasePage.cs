using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Support.UI;

using AppiumTests.Utils;
using AppiumTests.Config;

namespace AppiumTests.Base;

/// <summary>
/// Base page object providing common helpers for all page objects.
/// </summary>
public abstract class BasePage
{
    protected readonly AndroidDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(AndroidDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(Common.DefaultExplicitWait));
    }

    /// <summary>
    /// Logs a message to the console.
    /// </summary>
    protected void Log(string message)
    {
        Console.WriteLine(Common.FormatLog(message));
    }

    /// <summary>
    /// Wait until an element is visible and return it.
    /// </summary>
    protected AppiumElement WaitForElement(By locator)
    {
        return (AppiumElement)Wait.Until(d =>
        {
            try
            {
                var el = d.FindElement(locator);
                return el.Displayed ? el : null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
        })!;
    }

    /// <summary>
    /// Wait until an element is visible and click it.
    /// </summary>
    protected void WaitAndClick(By locator)
    {
        WaitForElement(locator).Click();
    }

    /// <summary>
    /// Wait until an element is visible, clear it, and type text.
    /// </summary>
    protected void WaitClearAndType(By locator, string text)
    {
        var element = WaitForElement(locator);
        element.Clear();
        element.SendKeys(text);
    }

    /// <summary>
    /// Get text from an element after waiting for it.
    /// </summary>
    protected string WaitAndGetText(By locator)
    {
        return WaitForElement(locator).Text;
    }

    /// <summary>
    /// Check if an element is displayed (no exception on not found).
    /// </summary>
    protected bool IsElementDisplayed(By locator, int timeoutSeconds = 1)
    {
        try
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutSeconds));
            wait.Until(d => d.FindElement(locator).Displayed);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Scroll down on the screen.
    /// </summary>
    protected void ScrollDown()
    {
        var size = Driver.Manage().Window.Size;
        Driver.ExecuteScript("mobile: scrollGesture", new Dictionary<string, object>
        {
            { "left", size.Width / 4 },
            { "top", size.Height / 4 },
            { "width", size.Width / 2 },
            { "height", size.Height / 2 },
            { "direction", "down" },
            { "percent", 0.75 }
        });
    }

    /// <summary>
    /// Switch to the first available WebView context, waiting if necessary.
    /// </summary>
    protected void SwitchToWebContext(int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutSeconds));
        wait.Until(d =>
        {
            var contexts = Driver.Contexts;
            foreach (var context in contexts)
            {
                if (context.Contains("WEBVIEW"))
                {
                    Driver.Context = context;
                    return true;
                }
            }
            return false;
        });
    }

    /// <summary>
    /// Switch back to the NATIVE_APP context.
    /// </summary>
    protected void SwitchToNativeContext()
    {
        Driver.Context = "NATIVE_APP";
    }
}
