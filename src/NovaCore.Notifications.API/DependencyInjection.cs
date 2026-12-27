using System.Text.Json.Serialization;

using NovaCore.Notifications.Infrastructure;
using System.Text;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using NovaCore.BuildingBlock.MultiTenancy.Web;
using NovaCore.BuildingBlock.MultiTenancy.Web.Configuration;
using NovaCore.BuildingBlock.Web.Audit;
using NovaCore.BuildingBlock.Web.Cors;
using NovaCore.BuildingBlock.Web.CurrentUser;
using NovaCore.BuildingBlock.Web.DeadLetters;
using NovaCore.BuildingBlock.Web.DeadLetters.Configuration;
using NovaCore.BuildingBlock.Web.ExceptionHandling;
using NovaCore.BuildingBlock.Web.HealthChecks;
using NovaCore.BuildingBlock.Web.Swagger;
using NovaCore.BuildingBlock.Web.Swagger.Configuration;
using NovaCore.Notifications.API.Security;
using NovaCore.Notifications.Infrastructure.Realtime;

namespace NovaCore.Notifications.API;

public static class DependencyInjection
{
    /// <summary>CORS policy of browser callers</summary>
    internal const string CorsPolicy = "browser";

    /// <summary>Cookie that carries the access token of a browser session</summary>
    private const string _tokenCookie = "AccessToken";

    internal static readonly SwaggerDocOptions SwaggerOptions = new()
    {
        ServiceTitle = "NovaCore Notification Service",
        ServiceDescription = "Templates, channels, campaigns, delivery journal and notification center API",
        RoutePrefix = "/api/notifications",
        ContactUrl = "http://localhost:5100",
        UiTitle = "Notification Service",
        IncludeJwtBearerAuth = true,
    };

    /// <summary>
    /// Registers the HTTP surface
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddPresentation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddExceptionHandling()
            .AddCurrentUser()
            .AddTokenAuthentication(configuration)
            .AddBuildingBlockAuthorization()
            .AddTenantResolution(TenantResolution())
            .AddSwaggerDocumentation(SwaggerOptions)
            .AddHttpAuditMetadataProvider(ServiceNames.Self)
            .AddCors(configuration)
            .ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(
                new JsonStringEnumConverter(allowIntegerValues: false)))
            .AddCarter(
                new DependencyContextAssemblyCatalog(
                    typeof(DependencyInjection).Assembly))
            .AddHealthCheckServices()
            .AddDeadLetters();

        return services;
    }

    /// <summary>
    /// Leaves the platform routes without a tenant, they work on the host database
    /// </summary>
    /// <returns>Tenant resolution settings</returns>
    private static TenantResolutionOptions TenantResolution()
    {
        var options = new TenantResolutionOptions();
        options.SkipPaths.Add("/admin/mail-settings");

        return options;
    }

    /// <summary>
    /// Reads the browser origins
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>A collection of origins</returns>
    internal static string[] GetAllowedOrigins(IConfiguration configuration)
        => configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

    /// <summary>
    /// Validates access tokens, also those of live connections
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddTokenAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.Section))
            .Validate(
                HasSigningSettings,
                "Jwt needs SecretKey of at least 32 characters, Issuer and Audience.")
            .ValidateOnStart();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();
        services
            .AddOptions<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((bearer, jwt) =>
            {
                var settings = jwt.Value;
                bearer.TokenValidationParameters.IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(settings.SecretKey));
                bearer.TokenValidationParameters.ValidIssuer = settings.Issuer;
                bearer.TokenValidationParameters.ValidAudience = settings.Audience;
                bearer.TokenValidationParameters.ValidateIssuerSigningKey = true;
                bearer.TokenValidationParameters.ClockSkew = TimeSpan.Zero;
                bearer.Events = new JwtBearerEvents
                {
                    OnMessageReceived = ReadHubToken,
                };
            });

        return services;
    }

    /// <summary>
    /// Takes the token of a hub connection from the query or the session cookie, as browsers cannot set its headers
    /// </summary>
    /// <param name="context">Authentication context</param>
    /// <returns>A completed task</returns>
    private static Task ReadHubToken(MessageReceivedContext context)
    {
        var isHubRequest = context.Request.Path.StartsWithSegments(NotificationHub.Path);
        if (!isHubRequest) return Task.CompletedTask;

        var token = context.Request.Query["access_token"].ToString();
        if (string.IsNullOrEmpty(token))
            token = context.Request.Cookies[_tokenCookie] ?? string.Empty;

        if (!string.IsNullOrEmpty(token))
            context.Token = token;

        return Task.CompletedTask;
    }

    /// <summary>
    /// Allows the configured browser origins; none means no cross-origin access
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var origins = GetAllowedOrigins(configuration);

        return origins.Length == 0
            ? services.AddCors()
            : services.AddCorsPolicy(CorsPolicy, origins);
    }

    /// <summary>
    /// Exposes events that kept failing, to read them and run them again
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddDeadLetters(
        this IServiceCollection services)
    {
        var read = new DeadLetterEndpoint
        {
            Protect = builder => builder.RequirePermissions(
                NotificationsPermissions.Dispatch.View),
        };
        var retry = new DeadLetterEndpoint
        {
            Protect = builder => builder.RequirePermissions(
                NotificationsPermissions.Dispatch.Manage),
        };
        var options = new DeadLetterEndpointOptions
        {
            Search = read,
            Count = read,
            Get = read,
            Retry = retry,
            RetryMany = retry,
            RetryAll = retry,
        };
        services.AddDeadLetterEndpoints(options);

        return services;
    }

    /// <summary>
    /// Whether the signing settings are complete
    /// </summary>
    /// <param name="settings">JWT settings</param>
    /// <returns>True when complete</returns>
    private static bool HasSigningSettings(JwtSettings settings)
        => settings.SecretKey.Length >= 32
            && !string.IsNullOrWhiteSpace(settings.Issuer)
            && !string.IsNullOrWhiteSpace(settings.Audience);
}
