using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using PlaywrightFramework.Tests.Config;

namespace PlaywrightFramework.Tests.Fixtures;

/// <summary>
/// Base class for all test classes. Inherits Playwright's <see cref="PageTest"/>,
/// which gives every test its own isolated browser + context + page, created and
/// disposed automatically. We override the context defaults in one central place.
/// </summary>
public abstract class BaseTest : PageTest
{
    // Applied to the BrowserContext of every test in every derived class.
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = TestConfig.BaseUrl,          // lets pages navigate with relative paths ("/")
        ViewportSize = new() { Width = 1280, Height = 800 },
        Locale = "en-US",
    };
}
