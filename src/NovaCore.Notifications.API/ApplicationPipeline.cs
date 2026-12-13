using NovaCore.BuildingBlock.MultiTenancy.Web;
using NovaCore.BuildingBlock.Web.Cors;
using NovaCore.BuildingBlock.Web.DeadLetters;
using NovaCore.BuildingBlock.Web.ExceptionHandling;
using NovaCore.BuildingBlock.Web.Middleware;
using NovaCore.BuildingBlock.Web.Swagger;
using NovaCore.Notifications.Infrastructure.Realtime;

namespace NovaCore.Notifications.API;

public static class ApplicationPipeline
{
    /// <summary>
    /// Configures the request pipeline.
    /// </summary>
    /// <param name="app">Web application</param>
    /// <returns>The same application</returns>
    public static WebApplication UseApplication(this WebApplication app)
    {
        app.UseGlobalExceptionHandling();
        app.UseSwaggerDocumentation(DependencyInjection.SwaggerOptions.UiTitle);
        if (DependencyInjection.GetAllowedOrigins(app.Configuration).Length > 0)
            app.UseCorsPolicy(DependencyInjection.CorsPolicy);

        app.UseAuthentication();
        app.UseMiddleware<RequestContextMiddleware>();
        if (app.Configuration.GetValue("MultiTenancy:Enabled", false))
            app.UseTenantResolution();
        app.UseAuthorization();
        app.MapEndpoints();

        return app;
    }

    /// <summary>
    /// Maps REST, the hub and health endpoints.
    /// </summary>
    /// <param name="app">Web application</param>
    private static void MapEndpoints(this WebApplication app)
    {
        app.MapCarter();
        app.MapDeadLetterEndpoints();
        app.MapHub<NotificationHub>(NotificationHub.Path);
        app.MapHealthChecks("/health");
    }
}
