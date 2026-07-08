using Microsoft.Playwright;

namespace PlaywrightFramework.Tests.Pages;

/// <summary>
/// The products listing shown after a successful login.
/// Exposes the locators tests assert on (page title, cart badge).
/// </summary>
public class InventoryPage(IPage page)
{
    public ILocator Title => page.Locator(".title");                     // "Products" header
    public ILocator CartBadge => page.Locator(".shopping_cart_badge");   // count bubble on the cart icon
}
