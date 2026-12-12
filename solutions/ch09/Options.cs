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
        if (options.MaxTitleLength is < 1 or > 200)
        {
            return ValidateOptionsResult.Fail("MaxTitleLength must be 1..200.");
        }

        if (string.IsNullOrEmpty(options.SigningKey) || Encoding.UTF8.GetByteCount(options.SigningKey) < 32)
        {
            return ValidateOptionsResult.Fail("SigningKey must be at least 32 bytes.");
        }

        if (options.EventInterval < TimeSpan.Zero)
        {
            return ValidateOptionsResult.Fail("EventInterval must not be negative.");
        }

        return ValidateOptionsResult.Success;
    }
}
