using Microsoft.Extensions.Configuration;

namespace PlaywrightFramework.Tests.Config;

/// <summary>
/// Builds the layered test configuration once and exposes it as strongly-typed settings.
/// Sources, in increasing precedence:
///   appsettings.json → appsettings.{TEST_ENV}.json → appsettings.local.json (git-ignored)
///   → User Secrets → environment variables.
/// Secrets therefore never need to live in a committed file.
/// </summary>
public static class TestConfig
{
    public static TestSettings Settings { get; } = Load();

    private static TestSettings Load()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false);

        var environment = Environment.GetEnvironmentVariable("TEST_ENV");
        if (!string.IsNullOrWhiteSpace(environment))
            builder.AddJsonFile($"appsettings.{environment}.json", optional: true);

        builder
            .AddJsonFile("appsettings.local.json", optional: true)          // git-ignored local secrets
            .AddUserSecrets(typeof(TestConfig).Assembly, optional: true)
            .AddEnvironmentVariables();                                     // e.g. TestSettings__Password in CI

        var settings = new TestSettings();
        builder.Build().GetSection("TestSettings").Bind(settings);
        settings.Validate();
        return settings;
    }
}
