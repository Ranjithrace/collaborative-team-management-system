using Xunit;

namespace CollaborativeSWManagementSystem.Tests.System;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class PlaywrightSmokeTestCollection
{
    public const string Name = "CSMS Playwright smoke tests";
}