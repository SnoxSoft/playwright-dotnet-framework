using Microsoft.Playwright;

namespace PlaywrightFramework.Tests.Fixtures;

/// <summary>
/// Runs once before the whole test assembly. Installs the required Playwright
/// browser in-process, so the suite is self-sufficient in any runner (CLI, Rider,
/// CI) and needs no separate `playwright.ps1 install` step. No-op when already present.
/// </summary>
[TestClass]
public static class GlobalSetup
{
    [AssemblyInitialize]
    public static void EnsureBrowsersInstalled(TestContext _)
    {
        var exitCode = Program.Main(["install", "chromium"]);
        if (exitCode != 0)
            throw new InvalidOperationException(
                $"Playwright browser installation failed with exit code {exitCode}.");
    }
}
