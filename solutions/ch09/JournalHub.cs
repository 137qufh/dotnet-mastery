using Microsoft.AspNetCore.SignalR;

namespace DotNetMastery.Chapter09;

[Authorize]
public sealed class JournalHub : Hub
{
    private readonly JournalStore _store;

    public JournalHub(JournalStore store)
    {
        _store = store;
    }

    public Task Add(string title, string tag)
    {
        string? subject = Subjects.Current(Context.User ?? new ClaimsPrincipal());
        if (subject is null)
        {
            throw new HubException("Unauthorized");
        }

        DateOnly day = DateOnly.FromDateTime(DateTime.UtcNow);
        StoredEntry entry = _store.Add(subject, day, title, tag);
        return Clients.All.SendAsync("added", entry.Id);
    }
}
