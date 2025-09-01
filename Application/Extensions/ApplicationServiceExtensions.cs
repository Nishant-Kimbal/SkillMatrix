using Microsoft.Extensions.DependencyInjection;
using Application.Services;
using Application.Mappings;

namespace Application;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Add AutoMapper
        services.AddAutoMapper(typeof(MappingProfile));
        
        // Add Application services here
        // This will be expanded as we add more application services
        
        return services;
    }
}
