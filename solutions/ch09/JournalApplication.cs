using System.Net;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace DotNetMastery.Chapter09;

public static class JournalApplication
{
    public static WebApplication Build(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(options =>
        {
            options.Listen(IPAddress.Loopback, 0, listen => listen.Protocols = HttpProtocols.Http1AndHttp2);
        });

        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<IdSource>();
        builder.Services.AddSingleton<JournalStore>();
        builder.Services.AddSingleton<IdempotencyStore>();
        builder.Services.AddSingleton<CatalogCounter>();
        builder.Services.AddSingleton<StatsCounter>();
        builder.Services.AddSingleton<StreamProbe>();
        builder.Services.AddProblemDetails();
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddHybridCache();
        builder.Services.AddGrpc();
        builder.Services.AddSignalR();
        builder.Services.AddOutputCache();
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("journal", policy => policy
                .WithOrigins("https://journal.example")
                .WithMethods(HttpMethods.Get, HttpMethods.Post, HttpMethods.Put, HttpMethods.Options)
                .WithHeaders("Authorization", "Content-Type", "Idempotency-Key")
                .AllowCredentials());
        });

        builder.Services.AddOptions<JournalLimits>()
            .Bind(builder.Configuration.GetSection("Journal"))
            .ValidateOnStart();
        builder.Services.AddSingleton<IValidateOptions<JournalLimits>, LimitValidation>();

        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("events", httpContext =>
            {
                // FixedWindowRateLimiterOptions in this SDK has no TimeProvider.
                // The window below reads the app clock so a test can Advance it.
                TimeProvider time = httpContext.RequestServices.GetRequiredService<TimeProvider>();
                return RateLimitPartition.Get("events", _ => new ClockWindowLimiter(time, permitLimit: 2, window: TimeSpan.FromMinutes(1)));
            });
        });

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                var parameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = JournalTokens.Issuer,
                    ValidateAudience = true,
                    ValidAudience = JournalTokens.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = "sub",
                };
                string signingKey = builder.Configuration["Journal:SigningKey"] ?? string.Empty;
                if (Encoding.UTF8.GetByteCount(signingKey) >= 32)
                {
                    parameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
                }

                options.TokenValidationParameters = parameters;
            });
        builder.Services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build());

        WebApplication app = builder.Build();
        // Cors before authentication so a preflight, which has no token, is not challenged.
        // Authorization before idempotency so a 401 is not stored and replayed.
        // Output cache only on the anonymous catalog route.
        app.UseExceptionHandler();
        app.UseCors("journal");
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseOutputCache();
        app.UseMiddleware<IdempotencyMiddleware>();
        app.MapControllers();
        app.MapGrpcService<JournalBridgeService>().AllowAnonymous();
        app.MapHub<JournalHub>("/hubs/journal");
        app.MapOpenApi().AllowAnonymous();
        JournalRoutes.Map(app);
        return app;
    }
}
