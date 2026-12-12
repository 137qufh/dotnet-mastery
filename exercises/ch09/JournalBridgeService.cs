namespace DotNetMastery.Chapter09;

public sealed class JournalBridgeService : JournalBridge.JournalBridgeBase
{
    public JournalBridgeService(JournalStore store)
    {
        throw new NotImplementedException();
    }

    public override Task<AddReply> Add(AddRequest request, ServerCallContext context)
    {
        throw new NotImplementedException();
    }

    public override Task Watch(WatchRequest request, IServerStreamWriter<WatchReply> responseStream, ServerCallContext context)
    {
        throw new NotImplementedException();
    }
}
