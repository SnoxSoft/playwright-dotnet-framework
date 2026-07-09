namespace PlaywrightFramework.Tests.Config;

/// <summary>Strongly-typed view of the "TestSettings" configuration section.</summary>
public class TestSettings
{
    public string BaseUrl { get; set; } = "";
    public string StandardUser { get; set; } = "";
    public string Password { get; set; } = "";

    /// <summary>Fail fast with an actionable message if a required value is missing.</summary>
    public void Validate()
    {
        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(BaseUrl)) missing.Add(nameof(BaseUrl));
        if (string.IsNullOrWhiteSpace(StandardUser)) missing.Add(nameof(StandardUser));
        if (string.IsNullOrWhiteSpace(Password)) missing.Add(nameof(Password));

        if (missing.Count > 0)
            throw new InvalidOperationException(
                $"Missing TestSettings values: {string.Join(", ", missing)}. " +
                "Copy appsettings.local.json.example to appsettings.local.json and fill it in, " +
                "or provide the values via User Secrets or environment variables.");
    }
}
