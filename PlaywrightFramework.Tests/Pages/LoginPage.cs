using Microsoft.Playwright;

namespace PlaywrightFramework.Tests.Pages;

/// <summary>
/// The SauceDemo login screen. Actions are exposed as intent-revealing methods;
/// the error banner is exposed as a locator so tests can assert on it with
/// Playwright's auto-waiting Expect() API.
/// </summary>
public class LoginPage(IPage page)
{
    // Prefer stable, test-dedicated hooks (data-test) over brittle CSS/text.
    private ILocator Username => page.Locator("[data-test='username']");
    private ILocator Password => page.Locator("[data-test='password']");
    private ILocator LoginButton => page.Locator("[data-test='login-button']");

    public ILocator ErrorMessage => page.Locator("[data-test='error']");

    public async Task GotoAsync() => await page.GotoAsync("/");

    public async Task LoginAsync(string user, string password)
    {
        await Username.FillAsync(user);
        await Password.FillAsync(password);
        await LoginButton.ClickAsync();
    }
}
