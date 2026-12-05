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
        if (flag == AccessRight.None)
        {
            return false;
        }

        return (value & flag) == flag;
    }

    public static AccessRight Grant(AccessRight value, AccessRight flag)
    {
        return value | flag;
    }

    public static AccessRight Revoke(AccessRight value, AccessRight flag)
    {
        return value & ~flag;
    }

    public static AccessRight Toggle(AccessRight value, AccessRight flag)
    {
        if (flag == AccessRight.None)
        {
            return value;
        }

        return value ^ flag;
    }

    public static AccessRight Intersect(AccessRight left, AccessRight right)
    {
        return left & right;
    }

    public static int BitCount(AccessRight value)
    {
        return int.PopCount((int)value);
    }
}
