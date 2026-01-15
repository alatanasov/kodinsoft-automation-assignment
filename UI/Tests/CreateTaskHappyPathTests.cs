using KodinSoft.Automation.Tests.Config;
using KodinSoft.Automation.Tests.UI.Pages;
using KodinSoft.Automation.Tests.Utils;
using Microsoft.Playwright;

namespace KodinSoft.Automation.Tests.UI.Tests;

[TestFixture]
public class CreateTaskHappyPathTests : PlaywrightUiTestBase
{
    private const string TaskName = "Automation Task";
    private const string Organisation = "Kodin";
    private const string Network = "Kodin Network 1";
    private const string SatelliteSearchTerm = "STARLINK";
    private const string SatelliteName = "STARLINK-30298";
    private const string ExpectedNoradId = "59123";

    [Test]
    public async Task Should_Create_Task_And_Display_It_In_The_Table()
    {
        var homePage = new HomePage(Page);
        var createTaskPage = new CreateTaskPage(Page);
        var verifyTaskPage = new VerifyTaskPage(Page);

        await homePage.NavigateAsync();
        await homePage.ClickCreateTaskAsync();
        await createTaskPage.EnsurePageIsLoadedAsync();

        await createTaskPage.FillTaskNameAsync(TaskName);
        await createTaskPage.SelectOrganisationAsync(Organisation);
        await createTaskPage.SelectNetworkAsync(Network);
        await createTaskPage.SelectSatelliteAsync(
            SatelliteSearchTerm,
            SatelliteName
        );

        await createTaskPage.SubmitAsync();

        await verifyTaskPage.EnsurePageIsLoadedAsync();

        var objectDetailsText =
            await verifyTaskPage.GetObjectDetailsTextAsync();

        objectDetailsText.Should().Contain(
            SatelliteName,
            "the verify page must display the selected satellite name"
        );

        objectDetailsText.Should().Contain(
            ExpectedNoradId,
            "the verify page must display the selected NORAD ID"
        );

        await verifyTaskPage.SubmitTaskAsync();

        await Page.WaitForURLAsync(
            url => url == $"{AppUrls.BaseUrl}/",
            new PageWaitForURLOptions
            {
                Timeout = 10_000
            }
        );

        var taskRow =
            await homePage.FindTaskRowByObjectNameAsync(SatelliteName);

        taskRow.Should().NotBeNull(
            "the newly created task must be visible in the dashboard table after submission"
        );

        var rowText = await taskRow!.InnerTextAsync();

        rowText.Should().Contain(
            ExpectedNoradId,
            "the dashboard table must display the task NORAD ID"
        );

        rowText.Should().Contain(
            SatelliteName,
            "the dashboard table must display the satellite name"
        );
    }
}