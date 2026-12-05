namespace DotNetMastery.Chapter02;

public class Notice
{
    public virtual string Kind()
    {
        return "notice";
    }
}

public sealed class Alert : Notice
{
    public override string Kind()
    {
        return "alert";
    }
}

public sealed class HiddenNotice : Notice
{
    private readonly string _kind = "hidden";

    public new string Kind()
    {
        return _kind;
    }
}

public static class Dispatch
{
    public static string KindOf(Notice notice)
    {
        if (notice is null)
        {
            throw new ArgumentNullException(nameof(notice));
        }

        return notice.Kind();
    }
}
