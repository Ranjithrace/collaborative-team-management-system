using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Xunit;
using Xunit.Abstractions;

namespace CollaborativeSWManagementSystem.Tests.System;

public abstract class PlaywrightSmokeTestBase
{
    private static readonly Regex UnsafeEvidenceNameCharacters = new("[^a-zA-Z0-9_-]+", RegexOptions.Compiled);

    private readonly ITestOutputHelper _output;

    protected PlaywrightSmokeTestBase(ITestOutputHelper output)
    {
        _output = output;
    }

    protected static string BaseUrl =>
        (Environment.GetEnvironmentVariable("CSMS_BASE_URL") ?? "http://localhost:5292").TrimEnd('/');

    private static bool RunHeadless =>
        !string.Equals(
            Environment.GetEnvironmentVariable("CSMS_PLAYWRIGHT_HEADLESS"),
            "false",
            StringComparison.OrdinalIgnoreCase);

    private static string EvidenceRoot
    {
        get
        {
            var configuredEvidenceRoot = Environment.GetEnvironmentVariable("CSMS_PLAYWRIGHT_EVIDENCE_DIR");

            if (!string.IsNullOrWhiteSpace(configuredEvidenceRoot))
            {
                return Path.GetFullPath(configuredEvidenceRoot);
            }

            var testProjectDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
            return Path.Combine(testProjectDirectory, "TestResults", "PlaywrightSmoke");
        }
    }

    protected async Task RunSmokeTestAsync(string evidenceName, Func<IPage, Task> testBody)
    {
        var safeEvidenceName = UnsafeEvidenceNameCharacters.Replace(evidenceName, "-").Trim('-');
        var testEvidenceDirectory = Path.Combine(EvidenceRoot, safeEvidenceName);
        Directory.CreateDirectory(testEvidenceDirectory);

        var tracePath = Path.Combine(testEvidenceDirectory, "trace.zip");
        var finalScreenshotPath = Path.Combine(testEvidenceDirectory, "final.png");
        var failureScreenshotPath = Path.Combine(testEvidenceDirectory, "failure.png");

        _output.WriteLine($"CSMS base URL: {BaseUrl}");
        _output.WriteLine($"Playwright evidence directory: {testEvidenceDirectory}");

        using var playwright = await Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = RunHeadless
        });

        var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = BaseUrl,
            ViewportSize = new ViewportSize
            {
                Width = 1366,
                Height = 900
            }
        });

        var page = await context.NewPageAsync();
        var traceStarted = false;

        try
        {
            await context.Tracing.StartAsync(new TracingStartOptions
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });

            traceStarted = true;

            await testBody(page);
            await TryCaptureScreenshotAsync(page, finalScreenshotPath);
        }
        catch
        {
            await TryCaptureScreenshotAsync(page, failureScreenshotPath);
            throw;
        }
        finally
        {
            if (traceStarted)
            {
                await context.Tracing.StopAsync(new TracingStopOptions
                {
                    Path = tracePath
                });
            }

            await context.CloseAsync();
            await browser.CloseAsync();
        }
    }

    protected static async Task LoginAsync(IPage page, string username, string password)
    {
        await page.GotoAsync($"{BaseUrl}/Home/Login", new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle
        });

        await page.GetByLabel("Username").FillAsync(username);
        await page.GetByLabel("Password").FillAsync(password);
        await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Log in" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    protected static async Task ExpectTextVisibleAsync(IPage page, string text)
    {
        await page.GetByText(text, new PageGetByTextOptions { Exact = false })
            .First
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10_000
            });
    }

    protected static async Task ExpectTextNotVisibleAsync(IPage page, string text)
    {
        const int timeoutMs = 3_000;
        const int pollIntervalMs = 100;
        const int requiredStableHiddenChecks = 3;

        var deadline = DateTimeOffset.UtcNow.AddMilliseconds(timeoutMs);
        var stableHiddenChecks = 0;

        while (DateTimeOffset.UtcNow < deadline)
        {
            var locator = page.GetByText(text, new PageGetByTextOptions { Exact = false });
            var visible = await IsAnyVisibleAsync(locator);

            if (!visible)
            {
                stableHiddenChecks++;

                if (stableHiddenChecks >= requiredStableHiddenChecks)
                {
                    return;
                }
            }
            else
            {
                stableHiddenChecks = 0;
            }

            await page.WaitForTimeoutAsync(pollIntervalMs);
        }

        Assert.Fail($"Text should not be visible: {text}");
    }

    protected static async Task ExpectLocatorContainsTextAsync(IPage page, ILocator locator, string expectedText)
    {
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10_000
        });

        for (var attempt = 0; attempt < 50; attempt++)
        {
            var actualText = await locator.InnerTextAsync();

            if (actualText.Contains(expectedText, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            await page.WaitForTimeoutAsync(100);
        }

        var finalText = await locator.InnerTextAsync();
        Assert.True(
            finalText.Contains(expectedText, StringComparison.OrdinalIgnoreCase),
            $"Expected locator text to contain '{expectedText}', but actual text was '{finalText}'.");
    }

    protected static string UniqueSmokeName(string prefix)
    {
        return $"{prefix}-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}";
    }

    private static async Task<bool> IsAnyVisibleAsync(ILocator locator)
    {
        var count = await locator.CountAsync();

        for (var index = 0; index < count; index++)
        {
            if (await locator.Nth(index).IsVisibleAsync())
            {
                return true;
            }
        }

        return false;
    }

    private static async Task TryCaptureScreenshotAsync(IPage page, string path)
    {
        try
        {
            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = path,
                FullPage = true
            });
        }
        catch
        {
            // Do not hide the real test failure if screenshot capture fails after navigation/browser errors.
        }
    }
}