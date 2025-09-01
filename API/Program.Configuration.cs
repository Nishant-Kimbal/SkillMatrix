using Microsoft.Extensions.Configuration;

namespace API;

public static partial class Program
{
    public static void ConfigureApplication(this WebApplicationBuilder builder)
    {
        // Configure logging
        builder.ConfigureLogging();

        // Configure CORS
        builder.ConfigureCors();

        // Configure health checks
        builder.ConfigureHealthChecks();
    }

    private static void ConfigureLogging(this WebApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();
        builder.Logging.AddConsole();
        builder.Logging.AddDebug();
    }

    private static void ConfigureCors(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });
    }

    private static void ConfigureHealthChecks(this WebApplicationBuilder builder)
    {
        builder.Services.AddHealthChecks();
    }
}


