using Microsoft.Extensions.Configuration;

namespace Vienna.Tests.Integration;

/// <summary>
/// Configuration for integration tests.
/// Reads from appsettings.IntegrationTests.json (gitignored).
/// </summary>
public class IntegrationTestConfiguration
{
    private readonly IConfiguration _configuration;

    public IntegrationTestConfiguration()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.IntegrationTests.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
    }

    /// <summary>
    /// Primary API key for testing.
    /// </summary>
    public string ApiKey => _configuration["CaptivateChatApi:ApiKey"]
        ?? throw new InvalidOperationException(
            "API key not configured. Please create appsettings.IntegrationTests.json from the example file.");

    /// <summary>
    /// Secondary API key for manager/multi-tenant tests.
    /// </summary>
    public string SecondApiKey => _configuration["CaptivateChatApi:SecondApiKey"]
        ?? throw new InvalidOperationException(
            "Second API key not configured. Please create appsettings.IntegrationTests.json from the example file.");

    /// <summary>
    /// Environment mode (Development or Production).
    /// </summary>
    public string Mode => _configuration["CaptivateChatApi:Mode"] ?? "Development";

    /// <summary>
    /// Whether to run integration tests (requires valid API keys).
    /// </summary>
    public bool RunIntegrationTests => bool.Parse(_configuration["TestConfiguration:RunIntegrationTests"] ?? "false");

    /// <summary>
    /// Connection timeout in milliseconds.
    /// </summary>
    public int ConnectionTimeout => int.Parse(_configuration["TestConfiguration:ConnectionTimeout"] ?? "10000");

    /// <summary>
    /// Test user ID for integration tests.
    /// </summary>
    public string TestUserId => _configuration["TestConfiguration:TestUserId"] ?? "test-user";

    /// <summary>
    /// Check if integration tests can run.
    /// </summary>
    public bool CanRunIntegrationTests()
    {
        try
        {
            return RunIntegrationTests
                && !string.IsNullOrWhiteSpace(ApiKey)
                && ApiKey != "YOUR_API_KEY_HERE"
                && ApiKey != "your-production-api-key";
        }
        catch
        {
            return false;
        }
    }
}
