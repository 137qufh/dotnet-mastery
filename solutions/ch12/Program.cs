namespace DotNetMastery.Chapter12;

public partial class Program
{
    public static void Main(string[] args)
    {
        var state = new ProbeState { Started = true };
        var drain = new DrainGate();
        WebApplication app = JournalHost.Build(args, state, drain);
        app.Run();
    }
}
