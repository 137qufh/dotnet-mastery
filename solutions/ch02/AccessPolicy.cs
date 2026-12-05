namespace DotNetMastery.Chapter02;

public static class AccessPolicy
{
    public static EntryDecision Decide(string? title, string?[]? tags, AccessRight rights)
    {
        EntryDecision decision = EntryRules.Decide(title, tags);
        if (decision is RejectedEntry)
        {
            return decision;
        }

        if (!AccessRights.Has(rights, AccessRight.Write))
        {
            return new RejectedEntry("missing-write");
        }

        return decision;
    }
}
