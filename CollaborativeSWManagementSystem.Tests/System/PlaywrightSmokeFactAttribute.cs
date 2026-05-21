using Xunit;

namespace CollaborativeSWManagementSystem.Tests.System;

/// <summary>
/// Keeps browser/system smoke tests opt-in so the normal unit-test command from CSMS-147
/// does not fail when the MVC app is not running locally. Set CSMS_RUN_PLAYWRIGHT_SMOKE=true
/// when executing CSMS-148 evidence runs.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class PlaywrightSmokeFactAttribute : FactAttribute
{
    public PlaywrightSmokeFactAttribute()
    {
        var shouldRun = string.Equals(
            Environment.GetEnvironmentVariable("CSMS_RUN_PLAYWRIGHT_SMOKE"),
            "true",
            StringComparison.OrdinalIgnoreCase);

        if (!shouldRun)
        {
            Skip = "Set CSMS_RUN_PLAYWRIGHT_SMOKE=true and run the CSMS MVC app locally to execute Playwright smoke tests.";
        }
    }
}