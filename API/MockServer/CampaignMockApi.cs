using System.Net;
using System.Net.Sockets;

namespace KodinSoft.Automation.Tests.Api.MockServer;

public sealed class CampaignMockApi : IDisposable
{
    private readonly WebApplication _app;

    public string BaseUrl { get; }

    public CampaignMockApi()
    {
        var port = GetFreePort();
        BaseUrl = $"http://localhost:{port}";

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls(BaseUrl);

        _app = builder.Build();

        _app.MapPost("/Campaign", async (HttpContext context) =>
        {
            var body = await JsonSerializer.DeserializeAsync<JsonElement>(context.Request.Body);

            if (!body.TryGetProperty("name", out var name) ||
                string.IsNullOrWhiteSpace(name.GetString()))
            {
                return Results.BadRequest(new
                {
                    error = "Campaign name is required"
                });
            }

            return Results.Created("/Campaign", new
            {
                payload = CreateCampaignPayload(name.GetString()!)
            });
        });

        _app.MapGet("/Campaign/{id:guid}", (Guid id) =>
        {
            if (id == Guid.Empty)
            {
                return Results.NotFound(new
                {
                    error = "Campaign not found"
                });
            }

            return Results.Ok(new
            {
                payload = CreateCampaignPayload("Campaign 1")
            });
        });

        _app.MapGet("/Campaign", () =>
        {
            return Results.Ok(new
            {
                payload = new[]
                {
                    CreateCampaignPayload("Campaign 1")
                }
            });
        });

        _app.Start();
    }

    public void Dispose()
    {
        _app.StopAsync().GetAwaiter().GetResult();
        ((IDisposable)_app).Dispose();
    }

    private static object CreateCampaignPayload(string name) => new
    {
        id = Guid.NewGuid(),
        ownerId = Guid.NewGuid(),
        createdAt = DateTime.UtcNow,
        updatedAt = DateTime.UtcNow,
        name,
        targetMode = "noradid",
        tle = "string",
        noradId = "string",
        explicitSensors = new[] { "string" },
        trackLength = 36000,
        minMeasurementsPerTrack = 0,
        minTrackSeparation = 604800,
        startEndDates = new[]
        {
            new
            {
                start = DateTime.UtcNow,
                end = DateTime.UtcNow.AddHours(1)
            }
        },
        isDataExclusive = true,
        status = "Active",
        deliverAllInFoV = true
    };

    private static int GetFreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }
}