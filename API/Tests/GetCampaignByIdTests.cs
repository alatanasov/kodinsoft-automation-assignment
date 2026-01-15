using KodinSoft.Automation.Tests.Config;
using KodinSoft.Automation.Tests.Utils;

namespace KodinSoft.Automation.Tests.Api.Tests;

public class GetCampaignByIdTests : CampaignApiTestBase
{
    [Test]
    public async Task Should_Return_Active_Campaign_By_Id()
    {
        var response = await Client.GetCampaignByIdAsync(Guid.NewGuid());

        response.Status.Should().Be(
            200,
            "retrieving an existing campaign by id must succeed"
        );

        var payload = response.GetPayload();

        payload.GetProperty("id").GetGuid()
            .Should().NotBeEmpty("a retrieved campaign must have a valid identifier");

        payload.GetProperty("status").GetString()
            .Should().Be("Active", "retrieved campaigns must be active");
    }

    [Test]
    public async Task Should_Indicate_Campaign_Not_Found_When_Id_Is_Invalid()
    {
        var response = await Client.GetCampaignByIdAsync(Guid.Empty);

        response.Status.Should().Be(
            404,
            "the API must indicate that the requested campaign does not exist"
        );
    }
}