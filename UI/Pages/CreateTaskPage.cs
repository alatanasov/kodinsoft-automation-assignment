using Microsoft.Playwright;

namespace KodinSoft.Automation.Tests.UI.Pages;

public class CreateTaskPage(IPage page)
{
    private const string CreateTaskPath = "/create-task";
    private const string ErrorMessageSelector = "p.text-foreground-error";

    private ILocator TaskNameInput =>
        page.GetByTestId("task-name-input");

    private ILocator OrganisationSelect =>
        page.GetByTestId("organisation-select");

    private ILocator NetworkSelect =>
        page.GetByTestId("network-select");

    private ILocator ObjectSearchInput =>
        page.GetByTestId("object-search-input");

    private ILocator SubmitButton =>
        page.GetByTestId("create-task-submit-btn");

    private ILocator TaskNameError =>
        GetErrorLocator(TaskNameInput);

    private ILocator OrganisationError =>
        GetErrorLocator(OrganisationSelect);

    private ILocator NetworkError =>
        GetErrorLocator(NetworkSelect);

    private ILocator ObjectSearchError =>
        GetErrorLocator(ObjectSearchInput);

    public async Task EnsurePageIsLoadedAsync()
    {
        await page.WaitForURLAsync($"**{CreateTaskPath}");
        await TaskNameInput.WaitForAsync();
    }

    public async Task FillTaskNameAsync(string taskName)
    {
        await TaskNameInput.FillAsync(taskName);
    }

    public async Task SelectOrganisationAsync(string organisation)
    {
        await OrganisationSelect.SelectOptionAsync(new SelectOptionValue
        {
            Label = organisation
        });
    }

    public async Task SelectNetworkAsync(string network)
    {
        await NetworkSelect.SelectOptionAsync(new SelectOptionValue
        {
            Label = network
        });
    }

    public async Task SelectSatelliteAsync(string searchTerm, string satelliteName)
    {
        await ObjectSearchInput.FillAsync(searchTerm);

        var satelliteButton = page
            .Locator("button")
            .Filter(new LocatorFilterOptions { HasText = satelliteName })
            .First;

        await satelliteButton.WaitForAsync();
        await satelliteButton.ClickAsync();
    }

    public async Task SubmitAsync()
    {
        await SubmitButton.ClickAsync();
    }

    public async Task<string> GetTaskNameErrorTextAsync()
    {
        await TaskNameError.WaitForAsync();
        return await TaskNameError.InnerTextAsync();
    }

    public async Task<string> GetOrganisationErrorTextAsync()
    {
        await OrganisationError.WaitForAsync();
        return await OrganisationError.InnerTextAsync();
    }

    public async Task<string> GetNetworkErrorTextAsync()
    {
        await NetworkError.WaitForAsync();
        return await NetworkError.InnerTextAsync();
    }

    public async Task<string> GetObjectSearchErrorTextAsync()
    {
        await ObjectSearchError.WaitForAsync();
        return await ObjectSearchError.InnerTextAsync();
    }

    public async Task<bool> IsNetworkDisabledAsync()
    {
        return await NetworkSelect.IsDisabledAsync();
    }

    public async Task<IReadOnlyList<string>> GetNetworkOptionsAsync()
    {
        await NetworkSelect.IsEnabledAsync();

        var options = await NetworkSelect
            .Locator("option")
            .AllInnerTextsAsync();

        return options
            .Where(o => !string.Equals(o, "Select network", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private static ILocator GetErrorLocator(ILocator inputLocator)
    {
        return inputLocator.Locator("..").Locator(ErrorMessageSelector);
    }
}
