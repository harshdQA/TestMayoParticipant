namespace AppiumTests.Utils;

/// <summary>
/// Contains shared constants, timeout values, and reusable utility methods.
/// </summary>
public static class Common
{
    // ── Timeouts ────────────────────────────────────────────────
    public const int DefaultExplicitWait = 20;
    public const int LongExplicitWait = 60;
    public const int ShortExplicitWait = 5;
    public const int AppLaunchTimeout = 300;
    public const int ImplicitWait = 0;

    // ── Other Reusable Constants ────────────────────────────────
    public const string DefaultAvdName = "Medium_Phone";
    public const string DefaultAppPackage = "edu.mayo.ctbw.dev";
    public const string DefaultAppActivity = "edu.mayo.ctbw.MainActivity";

    // ── Utility Methods ─────────────────────────────────────────
    
    /// <summary>
    /// Formats a log message with a timestamp.
    /// </summary>
    public static string FormatLog(string message)
    {
        return $"[LOG][{DateTime.Now:HH:mm:ss}] {message}";
    }
}
