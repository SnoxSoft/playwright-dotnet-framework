using Microsoft.Playwright;

namespace PlaywrightFramework.Tests.Components;

/// <summary>
/// Component object for a single product card on the inventory page. It is scoped to the
/// card's root locator, so the same class works for any product — the essence of the
/// component-object pattern: a reusable piece of UI rather than a whole page.
/// </summary>
public class InventoryItem(ILocator root)
{
    public ILocator Name => root.Locator(".inventory_item_name");
    public ILocator Price => root.Locator(".inventory_item_price");

    // The button toggles label between "Add to cart" and "Remove" as state changes.
    private ILocator AddButton => root.GetByRole(AriaRole.Button, new() { Name = "Add to cart" });
    private ILocator RemoveButton => root.GetByRole(AriaRole.Button, new() { Name = "Remove" });

    public async Task AddToCartAsync() => await AddButton.ClickAsync();
    public async Task RemoveAsync() => await RemoveButton.ClickAsync();
}
