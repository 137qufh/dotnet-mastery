namespace DotNetMastery.Chapter02;

public class Notice
{
    public virtual string Kind()
    {
        throw new NotImplementedException();
    }
}

public sealed class Alert : Notice
{
    public override string Kind()
    {
        throw new NotImplementedException();
    }
}

public sealed class HiddenNotice : Notice
{
    public new string Kind()
    {
        throw new NotImplementedException();
    }
}

public static class Dispatch
{
    public static string KindOf(Notice notice)
    {
        throw new NotImplementedException();
    }
}
