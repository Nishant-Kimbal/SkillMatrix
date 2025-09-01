using MediatR;
using Application;
using Infrastructure;

namespace API;

public static partial class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Configure application settings
        builder.ConfigureApplication();

        // Configure services
        builder.ConfigureServices();

        var app = builder.Build();

        // Configure the HTTP request pipeline
        app.ConfigurePipeline();

        app.Run();
    }
}
