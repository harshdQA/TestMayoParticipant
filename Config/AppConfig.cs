using Microsoft.Extensions.Configuration;
using System.IO;

namespace AppiumTests.Config;

/// <summary>
/// Centralized configuration for Appium test sessions.
/// Reads from testsettings.json and Environment Variables.
/// </summary>
public static class AppConfig
{
    private static readonly IConfiguration _config;

    static AppConfig()
    {
        // Load .env file if it exists (for local development)
        DotNetEnv.Env.Load();

        var builder = new ConfigurationBuilder()
            .AddEnvironmentVariables();

        _config = builder.Build();
    }

    // Appium Server
    public static string AppiumServerUrl => _config["AppiumOptions:ServerUrl"] ?? "http://127.0.0.1:4723/";

    // Device
    public const string PlatformName = "Android";
    public const string DeviceName = "emulator-5554";
    public static string AvdName => _config["AppiumOptions:AvdName"] ?? "Medium_Phone";
    public const string AutomationName = "UiAutomator2";

    // App Under Test
    public static string AppPackage => _config["AppiumOptions:AppPackage"] ?? "edu.mayo.ctbw.dev";
    public static string AppActivity => _config["AppiumOptions:AppActivity"] ?? "edu.mayo.ctbw.MainActivity";

    public static bool NoReset => bool.TryParse(_config["AppiumOptions:NoReset"], out bool result) ? result : true;


    // Optional App Path (for CI/CD installation)
    public static string? AppPath => _config["AppiumOptions:AppPath"];

    // Test Data / Credentials
    public static string TestUsername => _config["TestData:DefaultUser:Username"] ?? "testuser@mayo.edu";
    public static string TestPassword => _config["TestData:DefaultUser:Password"] ?? "Password123!";
}
