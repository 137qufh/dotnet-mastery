namespace DotNetMastery.Chapter02;

[Flags]
public enum AccessRight
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4,
}

public static class AccessRights
{
    public static bool Has(AccessRight value, AccessRight flag)
    {
        throw new NotImplementedException();
    }

    public static AccessRight Grant(AccessRight value, AccessRight flag)
    {
        throw new NotImplementedException();
    }

    public static AccessRight Revoke(AccessRight value, AccessRight flag)
    {
        throw new NotImplementedException();
    }

    public static AccessRight Toggle(AccessRight value, AccessRight flag)
    {
        throw new NotImplementedException();
    }

    public static AccessRight Intersect(AccessRight left, AccessRight right)
    {
        throw new NotImplementedException();
    }

    public static int BitCount(AccessRight value)
    {
        throw new NotImplementedException();
    }
}
