namespace DotNetMastery.Capstone;

public sealed class OutboundGateway
{
    public OutboundGateway(HttpClient http, TimeSpan timeout)
    {
        throw new NotImplementedException();
    }

    public int Attempts { get; private set; }

    public Task<string> GetAsync(string path, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
