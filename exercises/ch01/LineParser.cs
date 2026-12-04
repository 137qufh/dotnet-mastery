namespace DotNetMastery.Chapter01;

public static class LineParser
{
    // yyyy-MM-dd|title|tag,tag  — exactly three '|' fields. The tag field may be empty.
    // A bad shape or a bad date throws FormatException. Title and tag rules throw ArgumentException.
    public static JournalEntry Parse(string line)
    {
        throw new NotImplementedException();
    }
}
