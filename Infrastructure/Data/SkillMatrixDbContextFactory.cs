using Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Linq;

namespace Infrastructure.Data;

public class SkillMatrixDbContextFactory : IDesignTimeDbContextFactory<SkillMatrixDbContext>
{
    public SkillMatrixDbContext CreateDbContext(string[] args)
    {
        var services = new ServiceCollection();

        // Try multiple possible paths for appsettings.json
        var basePath = Directory.GetCurrentDirectory();
        var possiblePaths = new[]
        {
            Path.Combine(basePath, "..", "API"),  // When running from Infrastructure
            Path.Combine(basePath, "API"),        // When running from solution root
            basePath                              // When running from API directory
        };

        var configPath = possiblePaths.FirstOrDefault(path => 
            File.Exists(Path.Combine(path, "appsettings.json"))) ?? basePath;

        var configuration = new ConfigurationBuilder()
            .SetBasePath(configPath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        services.AddSingleton<IConfiguration>(configuration);
        services.AddDbContext<SkillMatrixDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? "Host=localhost;Port=5432;Database=SkillMatrix;Username=postgres;Password=postgres";
            options.UseNpgsql(connectionString);
        });

        // For design-time, provide a basic current user service
        services.AddSingleton<ICurrentUserService, DesignTimeCurrentUserService>();

        var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<SkillMatrixDbContext>();
    }

    private class DesignTimeCurrentUserService : ICurrentUserService
    {
        public string? GetUserIdentifier() => "design-time";
    }
}

