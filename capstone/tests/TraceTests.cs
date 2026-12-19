using System.Diagnostics;
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Trace;

namespace DotNetMastery.Capstone.Tests;

public class TraceTests
{
    [Fact]
    public async Task Creating_an_entry_records_http_database_and_outbound_spans()
    {
        await using var factory = new ForgeFactory();
        HttpClient client = factory.ClientFor("ada");
        using HttpRequestMessage request = new(HttpMethod.Post, "/entries")
        {
            Content = ForgeFactory.Json("""{"day":"2026-12-05","title":"ship","tag":"work"}"""),
        };
        request.Headers.TryAddWithoutValidation("Idempotency-Key", "trace-1");
        HttpResponseMessage response = await client.SendAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        factory.Services.GetRequiredService<TracerProvider>().ForceFlush();
        List<Activity> traces = factory.Services.GetRequiredService<List<Activity>>()
            .Where(span => Equals(span.GetTagItem("forge.key"), "trace-1"))
            .ToList();
        Assert.Contains(traces, span => span.DisplayName == "forge.http");
        Assert.Contains(traces, span => span.DisplayName == "forge.db");
        Assert.Contains(traces, span => span.DisplayName == "forge.outbound");
        Activity http = traces.Single(span => span.DisplayName == "forge.http");
        Activity db = traces.Single(span => span.DisplayName == "forge.db");
        Activity outbound = traces.Single(span => span.DisplayName == "forge.outbound");
        Assert.Equal(http.TraceId, db.TraceId);
        Assert.Equal(http.TraceId, outbound.TraceId);
    }
}
