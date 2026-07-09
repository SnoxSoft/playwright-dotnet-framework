using PlaywrightFramework.Tests.Config;
using PlaywrightFramework.Tests.Fixtures;
using PlaywrightFramework.Tests.Pages;

namespace PlaywrightFramework.Tests.Tests;

[TestClass]
public class LoginTests : BaseTest
{
    [TestMethod]
    public async Task StandardUser_CanLogIn_AndLandsOnInventory()
    {
        var login = new LoginPage(Page);
        await login.GotoAsync();
        await login.LoginAsync(TestConfig.Settings.StandardUser, TestConfig.Settings.Password);

        var inventory = new InventoryPage(Page);
        await Expect(inventory.Title).ToHaveTextAsync("Products");
        await Expect(Page).ToHaveURLAsync($"{TestConfig.Settings.BaseUrl}/inventory.html");
    }

    [TestMethod]
    public async Task LockedOutUser_SeesLockoutError()
    {
        var login = new LoginPage(Page);
        await login.GotoAsync();
        await login.LoginAsync("locked_out_user", TestConfig.Settings.Password);

        await Expect(login.ErrorMessage).ToContainTextAsync("locked out");
    }
}
