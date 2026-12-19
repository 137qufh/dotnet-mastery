namespace DotNetMastery.Chapter12.Tests;

public class LoggingTests
{
    [Fact]
    public void Added_writes_the_owner_when_information_is_enabled()
    {
        var logger = new ListLogger(LogLevel.Information);
        JournalLog.WriteAdded(logger, 4, "ada");
        Assert.Contains(logger.Lines, line => line.Contains("ada", StringComparison.Ordinal) && line.Contains('4'));
    }

    [Fact]
    public void Added_writes_nothing_when_the_minimum_is_warning()
    {
        var logger = new ListLogger(LogLevel.Warning);
        JournalLog.WriteAdded(logger, 4, "ada");
        Assert.Empty(logger.Lines);
    }

    [Fact]
    public void Rejected_writes_at_warning()
    {
        var logger = new ListLogger(LogLevel.Warning);
        JournalLog.WriteRejected(logger, "blank");
        Assert.Contains(logger.Lines, line => line.Contains("blank", StringComparison.Ordinal));
    }

    [Fact]
    public void An_interpolated_hole_still_runs_when_the_caller_builds_the_string()
    {
        int holes = 0;
        string text = JournalLog.FormatInterpolated("ship", () =>
        {
            holes++;
            return "x";
        });
        Assert.Equal(1, holes);
        Assert.Equal("added ship x", text);
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("secret-token", "***")]
    public void Mask_hides_a_present_secret(string? value, string expected)
    {
        Assert.Equal(expected, SecretRedactor.Mask(value));
    }

    [Theory]
    [InlineData("AccessToken", true)]
    [InlineData("Password", true)]
    [InlineData("ClientSecret", true)]
    [InlineData("Authorization", true)]
    [InlineData("Owner", false)]
    [InlineData("Title", false)]
    public void Sensitive_names_are_recognized(string name, bool sensitive)
    {
        Assert.Equal(sensitive, SecretRedactor.IsSensitiveName(name));
    }

    [Fact]
    public void WriteAdded_rejects_a_blank_owner()
    {
        var logger = new ListLogger(LogLevel.Information);
        Assert.Throws<ArgumentException>(() => JournalLog.WriteAdded(logger, 1, " "));
    }

    [Fact]
    public void WriteAdded_rejects_a_null_logger()
    {
        Assert.Throws<ArgumentNullException>(() => JournalLog.WriteAdded(null!, 1, "ada"));
    }

    [Fact]
    public void Scope_lines_are_recorded()
    {
        var logger = new ListLogger(LogLevel.Information);
        using (logger.BeginScope("entry-4"))
        {
            JournalLog.WriteAdded(logger, 4, "ada");
        }

        Assert.Equal("scope:entry-4", logger.Lines[0]);
    }

    [Fact]
    public void Warning_logger_still_enables_warning()
    {
        var logger = new ListLogger(LogLevel.Warning);
        Assert.False(logger.IsEnabled(LogLevel.Information));
        Assert.True(logger.IsEnabled(LogLevel.Warning));
        Assert.False(logger.IsEnabled(LogLevel.None));
    }

    [Fact]
    public void WriteRejected_rejects_a_blank_reason()
    {
        var logger = new ListLogger(LogLevel.Warning);
        Assert.Throws<ArgumentException>(() => JournalLog.WriteRejected(logger, " "));
    }

    [Fact]
    public void FormatInterpolated_rejects_a_null_callback()
    {
        Assert.Throws<ArgumentNullException>(() => JournalLog.FormatInterpolated("ship", null!));
    }

    [Fact]
    public void Sensitive_name_rejects_blank()
    {
        Assert.Throws<ArgumentException>(() => SecretRedactor.IsSensitiveName(" "));
    }

    [Theory]
    [InlineData("token")]
    [InlineData("TOKEN")]
    [InlineData("user-password")]
    [InlineData("ApiSecret")]
    public void Sensitive_names_ignore_case_and_surrounding_text(string name)
    {
        Assert.True(SecretRedactor.IsSensitiveName(name));
    }

    [Theory]
    [InlineData("ada")]
    [InlineData("bea")]
    [InlineData("cy")]
    public void Added_keeps_each_owner(string owner)
    {
        var logger = new ListLogger(LogLevel.Information);
        JournalLog.WriteAdded(logger, 2, owner);
        Assert.Contains(logger.Lines, line => line.Contains(owner, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(9)]
    [InlineData(40)]
    public void Added_keeps_each_entry_id(int entryId)
    {
        var logger = new ListLogger(LogLevel.Information);
        JournalLog.WriteAdded(logger, entryId, "ada");
        Assert.Contains(logger.Lines, line => line.Contains(entryId.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("blank")]
    [InlineData("too-long")]
    [InlineData("newline")]
    public void Rejected_keeps_each_reason(string reason)
    {
        var logger = new ListLogger(LogLevel.Warning);
        JournalLog.WriteRejected(logger, reason);
        Assert.Contains(logger.Lines, line => line.Contains(reason, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("owner")]
    [InlineData("title")]
    [InlineData("tag")]
    [InlineData("day")]
    public void Ordinary_names_are_not_sensitive(string name)
    {
        Assert.False(SecretRedactor.IsSensitiveName(name));
    }

    [Theory]
    [InlineData("password")]
    [InlineData("PASSWORD")]
    [InlineData("secret")]
    [InlineData("authorization")]
    [InlineData("Authorization")]
    public void More_sensitive_names_are_recognized(string name)
    {
        Assert.True(SecretRedactor.IsSensitiveName(name));
    }

    [Theory]
    [InlineData("nyx")]
    [InlineData("ada lovelace")]
    [InlineData("owner-1")]
    public void Added_accepts_more_owners(string owner)
    {
        var logger = new ListLogger(LogLevel.Debug);
        JournalLog.WriteAdded(logger, 8, owner);
        Assert.NotEmpty(logger.Lines);
    }
}
