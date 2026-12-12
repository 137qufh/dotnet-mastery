namespace DotNetMastery.Chapter09;

[ApiController]
[Authorize]
public sealed class LegacyEntryController : ControllerBase
{
    public LegacyEntryController(JournalStore store)
    {
        throw new NotImplementedException();
    }

    [HttpGet("/legacy/entries/{id}")]
    public IActionResult Get(string id)
    {
        throw new NotImplementedException();
    }
}
