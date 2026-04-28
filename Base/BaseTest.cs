using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.Service;
using System.Diagnostics;
using NUnit.Framework;
using AppiumTests.Utils;
using AppiumTests.Config;

namespace AppiumTests.Base;

/// <summary>
/// Base test class that manages Appium driver lifecycle.
/// All test classes should inherit from this.
/// </summary>
public class BaseTest
{
    protected AndroidDriver Driver { get; private set; } = null!;
    private static AppiumLocalService? _appiumService;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        // 1. Start Appium Server automatically
        StartAppiumServer();

        // 2. Start Emulator if not running
        EnsureEmulatorIsRunning();
        var options = new AppiumOptions
        {
            PlatformName = AppConfig.PlatformName,
            AutomationName = AppConfig.AutomationName,
            DeviceName = AppConfig.DeviceName,
        };

        options.AddAdditionalAppiumOption("appPackage", AppConfig.AppPackage);
        options.AddAdditionalAppiumOption("appActivity", AppConfig.AppActivity);
        
        if (!string.IsNullOrEmpty(AppConfig.AppPath))
        {
            options.AddAdditionalAppiumOption("app", AppConfig.AppPath);
            Log($"Setting 'app' capability to: {AppConfig.AppPath}");
        }

        options.AddAdditionalAppiumOption("noReset", AppConfig.NoReset);
        options.AddAdditionalAppiumOption("newCommandTimeout", 300);
        options.AddAdditionalAppiumOption("autoGrantPermissions", true);
        options.AddAdditionalAppiumOption("appium:enforceXPath1", true);

        Log($"Initializing Driver at {AppConfig.AppiumServerUrl}...");
        Driver = new AndroidDriver(new Uri(AppConfig.AppiumServerUrl), options, TimeSpan.FromSeconds(Common.AppLaunchTimeout));
        Log("Driver initialized successfully.");

        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(Common.ImplicitWait);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        Log("Tearing down test environment...");
        try { Driver?.Quit(); } catch {}
        try { Driver?.Dispose(); } catch {}
        try { _appiumService?.Dispose(); } catch {}
        
        // Fast cleanup - ensure node (Appium) is dead if it hangs
        Log("Cleanup complete.");
    }

    private void StartAppiumServer()
    {
        if (_appiumService != null && _appiumService.IsRunning) return;

        Log("Starting Appium Server...");
        _appiumService = new AppiumServiceBuilder()
            .WithIPAddress("127.0.0.1")
            .UsingPort(4723)
            .WithLogFile(new FileInfo("appium.log")) // Also save to file
            .Build();
        
        _appiumService.Start();
        Log($"Appium Server started at: {_appiumService.ServiceUrl}");
    }

    private void EnsureEmulatorIsRunning()
    {
        // Basic check for running emulator (simplified)
        var process = Process.GetProcessesByName("qemu-system-x86_64").FirstOrDefault() 
                     ?? Process.GetProcessesByName("emulator").FirstOrDefault();

        if (process == null)
        {
            Log($"Emulator {AppConfig.AvdName} not detected. Attempting to start...");
            // Use absolute path to avoid PATH issues
            string sdkPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Android", "Sdk");
            string emulatorPath = Path.Combine(sdkPath, "emulator", "emulator.exe");
            string adbPath = Path.Combine(sdkPath, "platform-tools", "adb.exe");

            Process.Start(new ProcessStartInfo
            {
                FileName = emulatorPath,
                Arguments = $"-avd {AppConfig.AvdName} -no-snapshot-load",
                UseShellExecute = false,
                CreateNoWindow = true
            });
            
            // Wait for emulator to be visible to ADB
            Log("Waiting for emulator to be detected by ADB...");
            var adbWait = Process.Start(new ProcessStartInfo
            {
                FileName = adbPath,
                Arguments = "wait-for-device",
                UseShellExecute = false,
                CreateNoWindow = true
            });
            adbWait?.WaitForExit(30000); // Wait up to 30s for the device to appear
            
            // Wait for boot completion (Explicitly check via ADB)
            Log("Waiting for system to finish booting (sys.boot_completed)...");
            bool booted = false;
            int retries = 0;
            while (!booted && retries < 30) // Wait up to 30 more seconds
            {
                var bootCheck = Process.Start(new ProcessStartInfo
                {
                    FileName = adbPath,
                    Arguments = "shell getprop sys.boot_completed",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                });
                string? output = bootCheck?.StandardOutput.ReadToEnd().Trim();
                if (output == "1") booted = true;
                else
                {
                    Thread.Sleep(1000); // We still need a tiny pause between ADB polls, but this is a retry loop
                    retries++;
                }
            }
            Log("Boot completion detected.");
        }
    }

    /// <summary>
    /// Takes a screenshot and saves it to the test output directory.
    /// </summary>
    protected string TakeScreenshot(string name)
    {
        var screenshot = Driver.GetScreenshot();
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
        Directory.CreateDirectory(directory);
        var filePath = Path.Combine(directory, $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
        screenshot.SaveAsFile(filePath);
        TestContext.AddTestAttachment(filePath, name);
        return filePath;
    }

    /// <summary>
    /// Restarts the application to ensure a clean state.
    /// </summary>
    protected void RestartApp()
    {
        Console.WriteLine($"[LOG][{DateTime.Now:HH:mm:ss}] Restarting application: {AppConfig.AppPackage}");
        Driver.TerminateApp(AppConfig.AppPackage);
        Driver.ActivateApp(AppConfig.AppPackage);
    }

    protected void Log(string message)
    {
        Console.WriteLine(Common.FormatLog(message));
    }
}
