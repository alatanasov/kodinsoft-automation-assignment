using KodinSoft.Automation.Tests.Api.Clients;
using KodinSoft.Automation.Tests.Api.MockServer;

namespace KodinSoft.Automation.Tests.Config;

public abstract class CampaignApiTestBase : PlaywrightApiTestBase
{
    protected CampaignApiClient Client = null!;
    private CampaignMockApi _api = null!;

    [OneTimeSetUp]
    public void StartApi()
    {
        _api = new CampaignMockApi();
        Client = new CampaignApiClient(ApiContext, _api.BaseUrl);
    }

    [OneTimeTearDown]
    public void StopApi()
    {
        _api.Dispose();
    }
}