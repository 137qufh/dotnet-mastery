namespace DotNetMastery.Chapter09;

[ApiController]
[Authorize]
public sealed class LegacyEntryController : ControllerBase
{
    private readonly JournalStore _store;

    public LegacyEntryController(JournalStore store)
    {
        _store = store;
    }

    [HttpGet("/legacy/entries/{id}")]
    public IActionResult Get(string id)
    {
        string? subject = Subjects.Current(User);
        StoredEntry? entry = _store.Find(id);
        EntryDecision decision = EntryGate.Decide(subject, entry);
        if (decision != EntryDecision.Allowed)
        {
            return StatusCode(EntryGate.StatusCode(decision));
        }

        return Ok(entry);
    }
}
