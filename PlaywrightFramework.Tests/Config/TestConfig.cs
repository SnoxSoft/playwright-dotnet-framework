namespace PlaywrightFramework.Tests.Config;

/// <summary>
/// Central, read-only access to test configuration.
/// Values come from environment variables (so CI and local runs can differ)
/// with sensible defaults for the public SauceDemo target.
/// </summary>
public static class TestConfig
{
    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("BASE_URL") ?? "https://www.saucedemo.com";

    // SauceDemo publishes these credentials openly on its login page,
    // so they are safe defaults. Real projects would inject secrets via CI.
    public static string StandardUser =>
        Environment.GetEnvironmentVariable("SAUCE_USER") ?? "standard_user";

    public static string Password =>
        Environment.GetEnvironmentVariable("SAUCE_PASSWORD") ?? "secret_sauce";
}
