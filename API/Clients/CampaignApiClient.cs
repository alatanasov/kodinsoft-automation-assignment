using Microsoft.Playwright;

namespace KodinSoft.Automation.Tests.Api.Clients;

public class CampaignApiClient
{
    private readonly IAPIRequestContext _api;
    private readonly string _baseUrl;

    public CampaignApiClient(IAPIRequestContext api, string baseUrl)
    {
        _api = api ?? throw new ArgumentNullException(nameof(api));
        _baseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
    }

    public Task<IAPIResponse> CreateCampaignAsync(object request) =>
        _api.PostAsync($"{_baseUrl}/Campaign", new()
        {
            DataObject = request
        });

    public Task<IAPIResponse> GetCampaignByIdAsync(Guid id) =>
        _api.GetAsync($"{_baseUrl}/Campaign/{id}");

    public Task<IAPIResponse> GetAllCampaignsAsync() =>
        _api.GetAsync($"{_baseUrl}/Campaign");
}