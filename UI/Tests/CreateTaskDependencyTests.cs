using KodinSoft.Automation.Tests.Config;
using KodinSoft.Automation.Tests.UI.Pages;

namespace KodinSoft.Automation.Tests.UI.Tests;

[TestFixture]
public class CreateTaskDependencyTests : PlaywrightUiTestBase
{
    [Test]
    public async Task Network_Options_Should_Update_When_Organisation_Changes()
    {
        const string kodinOrganisation = "Kodin";
        const string spacefluxOrganisation = "Spaceflux";

        var expectedKodinNetworks = new[]
        {
            "Kodin Network 1",
            "Kodin Network 2"
        };

        var expectedSpacefluxNetworks = new[]
        {
            "Kodin Network",
            "Spaceflux Network"
        };

        var homePage = new HomePage(Page);
        var createTaskPage = new CreateTaskPage(Page);

        await homePage.NavigateAsync();
        await homePage.ClickCreateTaskAsync();
        await createTaskPage.EnsurePageIsLoadedAsync();

        (await createTaskPage.IsNetworkDisabledAsync())
            .Should()
            .BeTrue(
                "the network field must be disabled before an organisation is selected"
            );

        await createTaskPage.SelectOrganisationAsync(kodinOrganisation);

        var kodinNetworkOptions =
            await createTaskPage.GetNetworkOptionsAsync();

        kodinNetworkOptions.Should().Contain(
            expectedKodinNetworks,
            "selecting the Kodin organisation should expose Kodin-related networks"
        );

        await createTaskPage.SelectOrganisationAsync(spacefluxOrganisation);

        var spacefluxNetworkOptions =
            await createTaskPage.GetNetworkOptionsAsync();

        spacefluxNetworkOptions.Should().Contain(
            expectedSpacefluxNetworks,
            "selecting the Spaceflux organisation should expose Spaceflux-related networks"
        );

        spacefluxNetworkOptions.Should().NotBeEquivalentTo(
            kodinNetworkOptions,
            "network options must change when the selected organisation changes"
        );
    }
}