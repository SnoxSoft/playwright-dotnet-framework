using Microsoft.Playwright;
using PlaywrightFramework.Tests.Components;

namespace PlaywrightFramework.Tests.Pages;

/// <summary>
/// The products listing shown after a successful login. Exposes page-level locators
/// and a factory for the product-card component object.
/// </summary>
public class InventoryPage(IPage page)
{
    public ILocator Title => page.Locator(".title");                     // "Products" header
    public ILocator CartBadge => page.Locator(".shopping_cart_badge");   // count bubble on the cart icon

    /// <summary>Returns the product card whose text contains <paramref name="name"/>.</summary>
    public InventoryItem ItemByName(string name) =>
        new(page.Locator($".inventory_item:has-text(\"{name}\")"));
}
