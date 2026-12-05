namespace DotNetMastery.Chapter06;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
public sealed class AuditDescribeAttribute : Attribute
{
    public AuditDescribeAttribute(string name)
    {
        throw new NotImplementedException();
    }

    public string Name { get; }
}
