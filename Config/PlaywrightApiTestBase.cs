using Microsoft.Playwright;

namespace KodinSoft.Automation.Tests.Config;

public abstract class PlaywrightApiTestBase
{
    private IPlaywright _playwright = null!;
    protected IAPIRequestContext ApiContext = null!;

    [OneTimeSetUp]
    public async Task GlobalSetup()
    {
        _playwright = await Playwright.CreateAsync();

        ApiContext = await _playwright.APIRequest.NewContextAsync(new()
        {
            IgnoreHTTPSErrors = true
        });
    }

    [OneTimeTearDown]
    public async Task GlobalTeardown()
    {
        await ApiContext.DisposeAsync();
        _playwright.Dispose();
    }
}