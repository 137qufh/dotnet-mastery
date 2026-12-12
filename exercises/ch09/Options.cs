namespace DotNetMastery.Chapter09;

public sealed class JournalLimits
{
    public int MaxTitleLength { get; set; } = 80;

    public string SigningKey { get; set; } = string.Empty;

    public TimeSpan EventInterval { get; set; } = TimeSpan.FromSeconds(1);
}

public sealed class LimitValidation : IValidateOptions<JournalLimits>
{
    public ValidateOptionsResult Validate(string? name, JournalLimits options)
    {
        throw new NotImplementedException();
    }
}
