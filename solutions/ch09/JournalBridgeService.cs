namespace DotNetMastery.Chapter09;

public sealed class JournalBridgeService : JournalBridge.JournalBridgeBase
{
    private readonly JournalStore _store;

    public JournalBridgeService(JournalStore store)
    {
        _store = store;
    }

    public override Task<AddReply> Add(AddRequest request, ServerCallContext context)
    {
        try
        {
            DateOnly day = DateOnly.Parse(request.Day, CultureInfo.InvariantCulture);
            StoredEntry entry = _store.Add(request.Owner, day, request.Title, request.Tag);
            return Task.FromResult(new AddReply { Id = entry.Id });
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, ex.Message));
        }
    }

    public override Task Watch(WatchRequest request, IServerStreamWriter<WatchReply> responseStream, ServerCallContext context)
    {
        return WatchCore(responseStream, context);
    }

    private async Task WatchCore(IServerStreamWriter<WatchReply> responseStream, ServerCallContext context)
    {
        foreach (StoredEntry entry in _store.List(null))
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            await responseStream.WriteAsync(new WatchReply { Id = entry.Id, Title = entry.Title }).ConfigureAwait(false);
        }
    }
}
