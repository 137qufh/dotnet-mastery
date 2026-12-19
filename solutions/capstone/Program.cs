using Microsoft.Extensions.Options;

namespace DotNetMastery.Capstone;

public partial class Program
{
    public static int Main(string[] args)
    {
        string? key = Environment.GetEnvironmentVariable("Forge__SigningKey");
        int check = ForgeSelfCheck.Run(key, Console.Error);
        if (check != 0)
        {
            return check;
        }

        if (args.Contains("--check", StringComparer.Ordinal))
        {
            Console.WriteLine("Forge: ok");
            return 0;
        }

        WebApplication app = ForgeApp.Build(args);
        ForgeOptions options = app.Services.GetRequiredService<IOptions<ForgeOptions>>().Value;
        if (string.IsNullOrWhiteSpace(options.SigningKey))
        {
            Console.Error.WriteLine("Forge:SigningKey is required.");
            return 1;
        }

        app.Run();
        return 0;
    }
}
