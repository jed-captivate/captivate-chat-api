using Vienna.Configuration;
using Xunit;

namespace Vienna.Tests.Integration;

/// <summary>
/// Base class for integration tests.
/// Provides configuration and helper methods.
/// </summary>
public abstract class IntegrationTestBase : IAsyncLifetime
{
    protected readonly IntegrationTestConfiguration Config;
    protected string ApiKey => Config.ApiKey;
    protected string SecondApiKey => Config.SecondApiKey;
    protected EnvironmentMode Mode => Config.Mode == "Production"
        ? EnvironmentMode.Production
        : EnvironmentMode.Development;

    protected IntegrationTestBase()
    {
        Config = new IntegrationTestConfiguration();
    }

    /// <summary>
    /// Skip test if integration tests are not configured.
    /// </summary>
    protected void SkipIfNotConfigured()
    {
        if (!Config.CanRunIntegrationTests())
        {
            Xunit.Assert.True(false, "Integration tests not configured. Create appsettings.IntegrationTests.json with valid API keys.");
        }
    }

    public virtual Task InitializeAsync()
    {
        return Task.CompletedTask;
    }

    public virtual Task DisposeAsync()
    {
        return Task.CompletedTask;
    }
}
