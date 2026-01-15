using Microsoft.Playwright;
using KodinSoft.Automation.Tests.Utils;

namespace KodinSoft.Automation.Tests.UI.Pages;

public class HomePage(IPage page)
{
    private const int DashboardRowWaitTimeoutMs = 10_000;

    private ILocator DashboardTable =>
        page.GetByTestId("dashboard-table");

    private ILocator TableRows =>
        page.Locator("[data-testid^='dashboard-table-row-']");

    private ILocator CreateTaskButton =>
        page.GetByTestId("dashboard-create-task-btn");

    public async Task NavigateAsync()
    {
        await page.GotoAsync($"{AppUrls.BaseUrl}/");
        await DashboardTable.WaitForAsync();
    }

    public async Task ClickCreateTaskAsync()
    {
        await CreateTaskButton.ClickAsync();
    }

    public async Task<ILocator?> FindTaskRowByObjectNameAsync(string objectName)
    {
        var matchingRow =
            TableRows.Filter(new LocatorFilterOptions { HasText = objectName }).First;

        try
        {
            await matchingRow.WaitForAsync(new LocatorWaitForOptions
            {
                Timeout = DashboardRowWaitTimeoutMs
            });

            return matchingRow;
        }
        catch (TimeoutException)
        {
            return null;
        }
    }
}