using PlaywrightFramework.Tests.Config;
using PlaywrightFramework.Tests.Fixtures;
using PlaywrightFramework.Tests.Pages;

namespace PlaywrightFramework.Tests.Tests;

[TestClass]
public class CartTests : BaseTest
{
    // Local helper for now. If a third test needs it, promote to a shared login flow
    // (rule of three) rather than abstracting prematurely.
    private async Task<InventoryPage> LoginAsStandardUserAsync()
    {
        var login = new LoginPage(Page);
        await login.GotoAsync();
        await login.LoginAsync(TestConfig.Settings.StandardUser, TestConfig.Settings.Password);
        return new InventoryPage(Page);
    }

    [TestMethod]
    public async Task AddingItem_ShowsOneInCartBadge()
    {
        var inventory = await LoginAsStandardUserAsync();

        await inventory.ItemByName("Sauce Labs Backpack").AddToCartAsync();

        await Expect(inventory.CartBadge).ToHaveTextAsync("1");
    }

    [TestMethod]
    public async Task RemovingItem_EmptiesTheCartBadge()
    {
        var inventory = await LoginAsStandardUserAsync();
        var backpack = inventory.ItemByName("Sauce Labs Backpack");

        await backpack.AddToCartAsync();
        await Expect(inventory.CartBadge).ToHaveTextAsync("1");

        await backpack.RemoveAsync();
        await Expect(inventory.CartBadge).ToHaveCountAsync(0);   // badge disappears when the cart is empty
    }
}
