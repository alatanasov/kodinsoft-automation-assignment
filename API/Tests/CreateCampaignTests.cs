using KodinSoft.Automation.Tests.Config;
using KodinSoft.Automation.Tests.Utils;

namespace KodinSoft.Automation.Tests.Api.Tests;

public class CreateCampaignTests : CampaignApiTestBase
{
    [Test]
    public async Task Should_Create_New_Active_Campaign()
    {
        var request = new
        {
            name = "Campaign 1"
        };

        var response = await Client.CreateCampaignAsync(request);

        response.Status.Should().Be(
            201,
            "creating a campaign with valid input must succeed"
        );

        var payload = response.GetPayload();

        payload.GetProperty("id").GetGuid()
            .Should().NotBeEmpty("the API must generate a unique campaign identifier");

        payload.GetProperty("name").GetString()
            .Should().Be("Campaign 1", "the created campaign must preserve the provided name");

        payload.GetProperty("status").GetString()
            .Should().Be("Active", "newly created campaigns must start in Active state");
    }

    [Test]
    public async Task Should_Reject_Campaign_Creation_When_Name_Is_Missing()
    {
        var invalidRequest = new { };

        var response = await Client.CreateCampaignAsync(invalidRequest);

        response.Status.Should().Be(
            400,
            "the API must reject campaign creation requests with missing required fields"
        );
    }
}