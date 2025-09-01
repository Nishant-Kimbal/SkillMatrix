namespace API;

public static partial class Program
{
    public static void ConfigurePipeline(this WebApplication app)
    {
        // Configure Swagger UI for development
        if (app.Environment.IsDevelopment())
        {
            app.ConfigureSwaggerUI();
        }

        // Configure middleware pipeline
        app.ConfigureMiddleware();
    }

    private static void ConfigureSwaggerUI(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Skill Matrix API V1");
            c.SwaggerEndpoint("/swagger/v2/swagger.json", "Skill Matrix API V2");
            c.RoutePrefix = string.Empty; // Set Swagger UI at root URL
        });
    }

    private static void ConfigureMiddleware(this WebApplication app)
    {
        app.UseHttpsRedirection();
        
        // Use CORS
        app.UseCors("AllowAll");
        
        app.UseAuthentication();
        app.UseAuthorization();
        
        // Map health checks
        app.MapHealthChecks("/health");
        
        app.MapControllers();
    }
}
