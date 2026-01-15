using KodinSoft.Automation.Tests.Config;
using KodinSoft.Automation.Tests.UI.Pages;

namespace KodinSoft.Automation.Tests.UI.Tests;

[TestFixture]
public class CreateTaskValidationTests : PlaywrightUiTestBase
{
   private const string NameRequired = "Name is required";
   private const string OrganisationRequired = "Organisation is required";
   private const string NetworkRequired = "Network is required";
   private const string ObjectRequired = "Please select a space object";

    [Test]
    public async Task Should_Display_Correct_Validation_Messages_When_Submitting_Empty_Form()
    {
        var homePage = new HomePage(Page);
        var createTaskPage = new CreateTaskPage(Page);
        
        await homePage.NavigateAsync();
        await homePage.ClickCreateTaskAsync();
        await createTaskPage.EnsurePageIsLoadedAsync();

        await createTaskPage.SubmitAsync();

        (await createTaskPage.GetTaskNameErrorTextAsync())
            .Should()
            .Be(
                NameRequired,
                "task name is a required field and must show a validation message when left empty"
            );

        (await createTaskPage.GetOrganisationErrorTextAsync())
            .Should()
            .Be(
                OrganisationRequired,
                "organisation selection is required and must show a validation message when not selected"
            );

        (await createTaskPage.GetNetworkErrorTextAsync())
            .Should()
            .Be(
                NetworkRequired,
                "network selection is required and must show a validation message when not selected"
            );

        (await createTaskPage.GetObjectSearchErrorTextAsync())
            .Should()
            .Be(
                ObjectRequired,
                "a space object must be selected and must show a validation message when missing"
            );
    }
}