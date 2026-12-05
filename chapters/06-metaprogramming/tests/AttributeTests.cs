namespace DotNetMastery.Chapter06.Tests;

public class AttributeTests
{
    [Fact]
    public void Usage_is_not_repeatable_and_is_inherited()
    {
        var usage = (AttributeUsageAttribute)typeof(AuditDescribeAttribute).GetCustomAttributes(typeof(AttributeUsageAttribute), false)[0];
        Assert.False(usage.AllowMultiple);
        Assert.True(usage.Inherited);
        Assert.True(usage.ValidOn.HasFlag(AttributeTargets.Class));
        Assert.True(usage.ValidOn.HasFlag(AttributeTargets.Property));
    }

    [Fact]
    public void A_derived_type_sees_the_base_attribute_only_when_inheritance_is_requested()
    {
        Assert.Equal("base", AttributeReader.InheritedName(typeof(DerivedEntry)));
        Assert.Null(AttributeReader.DeclaredName(typeof(DerivedEntry)));
        Assert.Equal("base", AttributeReader.DeclaredName(typeof(BaseEntry)));
    }

    [Fact]
    public void Overridden_properties_keep_the_base_description()
    {
        Assert.Contains("Title=title", AttributeReader.DescribedProperties(typeof(DerivedEntry)));
    }

    [Fact]
    public void An_empty_audit_name_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => new AuditDescribeAttribute(""));
        Assert.Throws<ArgumentNullException>(() => new AuditDescribeAttribute(null!));
    }

    [AuditDescribe("base")]
    private class BaseEntry
    {
        [AuditDescribe("title")]
        public virtual string Title => "base";
    }

    private sealed class DerivedEntry : BaseEntry
    {
        public override string Title => "derived";
    }
}
