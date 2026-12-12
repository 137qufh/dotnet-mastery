using Microsoft.AspNetCore.SignalR;

namespace DotNetMastery.Chapter09;

[Authorize]
public sealed class JournalHub : Hub
{
    public JournalHub(JournalStore store)
    {
        throw new NotImplementedException();
    }

    public Task Add(string title, string tag)
    {
        throw new NotImplementedException();
    }
}
