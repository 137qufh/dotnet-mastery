using System.Collections.Concurrent;
using Polly;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace DotNetMastery.Capstone;

public sealed class OutboundGateway
{
    private readonly HttpClient http;
    private readonly ResiliencePipeline<HttpResponseMessage> pipeline;
    private readonly ConcurrentDictionary<string, Task<string>> flights = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, string> cache = new(StringComparer.Ordinal);

    public OutboundGateway(HttpClient http, TimeSpan timeout)
    {
        ArgumentNullException.ThrowIfNull(http);
        this.http = http;
        pipeline = new ResiliencePipelineBuilder<HttpResponseMessage>()
            .AddRetry(new Polly.Retry.RetryStrategyOptions<HttpResponseMessage>
            {
                MaxRetryAttempts = 2,
                Delay = TimeSpan.Zero,
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .Handle<HttpRequestException>()
                    .HandleResult(response => (int)response.StatusCode >= 500),
            })
            .AddCircuitBreaker(new CircuitBreakerStrategyOptions<HttpResponseMessage>
            {
                FailureRatio = 1,
                MinimumThroughput = 4,
                SamplingDuration = TimeSpan.FromSeconds(30),
                BreakDuration = TimeSpan.FromSeconds(5),
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .Handle<HttpRequestException>()
                    .HandleResult(response => (int)response.StatusCode >= 500),
            })
            .AddTimeout(timeout)
            .Build();
    }

    public int Attempts { get; private set; }

    public Task<string> GetAsync(string path, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (cache.TryGetValue(path, out string? cached))
        {
            return Task.FromResult(cached);
        }

        Task<string> flight = flights.GetOrAdd(path, key => FetchAsync(key, cancellationToken));
        return AwaitAndCache(path, flight);
    }

    private async Task<string> AwaitAndCache(string path, Task<string> flight)
    {
        try
        {
            string value = await flight.ConfigureAwait(false);
            cache[path] = value;
            return value;
        }
        finally
        {
            flights.TryRemove(path, out _);
        }
    }

    private async Task<string> FetchAsync(string path, CancellationToken cancellationToken)
    {
        HttpResponseMessage response = await pipeline.ExecuteAsync(
            async token =>
            {
                Attempts++;
                return await http.GetAsync(path, token).ConfigureAwait(false);
            },
            cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
    }
}
