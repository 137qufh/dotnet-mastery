using System.Runtime.Loader;

namespace DotNetMastery.Chapter07.Tests;

public class PluginTests
{
    [Fact]
    public void A_collectible_context_runs_and_then_unloads()
    {
        UnloadedPlugin unloaded = PluginHost.ExecuteAndUnload(PluginImage.Increment(), "SamplePlugin", "Run", 4);
        Assert.DoesNotContain(AssemblyLoadContext.All, context => context.Name == unloaded.ContextName);
        Collect(unloaded);
        Assert.Equal(5, unloaded.Value);
        Assert.False(unloaded.Context.IsAlive);
    }

    [Fact]
    public void Unload_is_repeatable()
    {
        UnloadedPlugin first = PluginHost.ExecuteAndUnload(PluginImage.Increment(), "SamplePlugin", "Run", 0);
        UnloadedPlugin second = PluginHost.ExecuteAndUnload(PluginImage.Increment(), "SamplePlugin", "Run", 10);
        Collect(first);
        Collect(second);
        Assert.Equal(1, first.Value);
        Assert.Equal(11, second.Value);
        Assert.False(first.Context.IsAlive);
        Assert.False(second.Context.IsAlive);
    }

    [Fact]
    public void An_instance_method_is_constructed_inside_the_collectible_context()
    {
        UnloadedPlugin unloaded = PluginHost.ExecuteAndUnload(PluginImage.InstanceIncrement(), "SamplePlugin", "Run", 3);
        Collect(unloaded);
        Assert.Equal(5, unloaded.Value);
        Assert.False(unloaded.Context.IsAlive);
    }

    [Fact]
    public void A_missing_type_fails_before_a_result_is_returned()
    {
        Assert.Throws<InvalidOperationException>(() =>
            PluginHost.ExecuteAndUnload(PluginImage.Increment(), "Missing", "Run", 1));
    }

    [Fact]
    public void A_missing_method_fails()
    {
        Assert.Throws<InvalidOperationException>(() =>
            PluginHost.ExecuteAndUnload(PluginImage.Increment(), "SamplePlugin", "Other", 1));
    }

    [Fact]
    public void A_method_that_does_not_return_int_fails()
    {
        byte[] image = PluginImage.Compile("""
            public static class SamplePlugin
            {
                public static string Run(int value) => value.ToString();
            }
            """);
        Assert.Throws<InvalidOperationException>(() =>
            PluginHost.ExecuteAndUnload(image, "SamplePlugin", "Run", 1));
    }

    [Fact]
    public void Null_or_empty_inputs_are_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => PluginHost.ExecuteAndUnload(null!, "T", "M", 1));
        Assert.Throws<ArgumentException>(() => PluginHost.ExecuteAndUnload([], "T", "M", 1));
        Assert.Throws<ArgumentException>(() => PluginHost.ExecuteAndUnload(PluginImage.Increment(), " ", "Run", 1));
        Assert.Throws<ArgumentException>(() => PluginHost.ExecuteAndUnload(PluginImage.Increment(), "SamplePlugin", "", 1));
    }

    [Fact]
    public void The_plugin_image_is_not_ReadyToRun_and_names_its_type()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".dll");
        File.WriteAllBytes(path, PluginImage.Increment());
        try
        {
            Assert.False(AssemblyFacts.HasReadyToRun(path));
            Assert.Contains("SamplePlugin", AssemblyFacts.DefinedTypeNames(path));
            string[] report = ProbeReport.Describe(path);
            Assert.Contains("token=", report);
            Assert.Contains("readytorun=false", report);
            Assert.Contains("types=1", report);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static void Collect(UnloadedPlugin unloaded)
    {
        for (int i = 0; i < 10 && unloaded.Context.IsAlive; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }
}
