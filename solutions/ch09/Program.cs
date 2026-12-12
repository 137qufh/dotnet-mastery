namespace DotNetMastery.Chapter09;

public partial class Program
{
    public static void Main(string[] args)
    {
        WebApplication app = JournalApplication.Build(args);
        app.Run();
    }
}
