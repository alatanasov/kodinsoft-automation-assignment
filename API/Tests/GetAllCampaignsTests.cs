using KodinSoft.Automation.Tests.Config;
using KodinSoft.Automation.Tests.Utils;

namespace KodinSoft.Automation.Tests.Api.Tests;

public class GetAllCampaignsTests : CampaignApiTestBase
{
    [Test]
    public async Task Should_Return_List_Of_Active_Campaigns()
    {
        var response = await Client.GetAllCampaignsAsync();
        response.Status.Should().Be(200, "retrieving all campaigns must return HTTP 200");

        var payload = response.GetPayload();

        payload.ValueKind.Should().Be(
            JsonValueKind.Array,
            "the API must return a list of campaigns"
        );

        payload.GetArrayLength().Should().BeGreaterThan(
            0,
            "at least one campaign should be returned"
        );

        payload[0].GetProperty("id").GetGuid()
            .Should().NotBeEmpty("each campaign in the list must have an identifier");

        payload[0].GetProperty("status").GetString()
            .Should().Be("Active", "all returned campaigns must be active");
    }
}