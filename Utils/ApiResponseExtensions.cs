using Microsoft.Playwright;

namespace KodinSoft.Automation.Tests.Utils;

public static class ApiResponseExtensions
{
    public static JsonElement GetPayload(this IAPIResponse response)
    {
        var body = response.TextAsync().GetAwaiter().GetResult();
        var json = JsonDocument.Parse(body);

        json.RootElement.TryGetProperty("payload", out var payload)
            .Should().BeTrue("API responses must contain a payload object");

        return payload;
    }
}