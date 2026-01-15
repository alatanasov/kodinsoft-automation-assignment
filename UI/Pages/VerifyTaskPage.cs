using Microsoft.Playwright;

namespace KodinSoft.Automation.Tests.UI.Pages;

public class VerifyTaskPage(IPage page)
{
    private const string VerifyTaskPath = "/verify";

    private ILocator ObjectDetailsPanel =>
        page.GetByTestId("object-details-panel");

    private ILocator SubmitTaskButton =>
        page.GetByTestId("verify-submit-btn");

    public async Task EnsurePageIsLoadedAsync()
    {
        await page.WaitForURLAsync(url => url.Contains(VerifyTaskPath));
        await ObjectDetailsPanel.WaitForAsync();
    }

    public async Task SubmitTaskAsync()
    {
        await SubmitTaskButton.ClickAsync();
    }

    public async Task<string> GetObjectDetailsTextAsync()
    {
        return await ObjectDetailsPanel.InnerTextAsync();
    }
}