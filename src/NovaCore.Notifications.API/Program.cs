using Microsoft.AspNetCore.Server.Kestrel.Core;

using NovaCore.BuildingBlock.Caching.Redis.Tracing;
using NovaCore.BuildingBlock.Infrastructure.Observability;
using NovaCore.BuildingBlock.Messaging.Kafka.Tracing;
using NovaCore.BuildingBlock.Observability.Logging;
using NovaCore.BuildingBlock.Observability.Logging.Configuration;
using NovaCore.BuildingBlock.Observability.Logging.Seq;
using NovaCore.BuildingBlock.Observability.Logging.Seq.Configuration;
using NovaCore.BuildingBlock.Observability.Tracing;
using NovaCore.BuildingBlock.Observability.Tracing.Configuration;
using NovaCore.BuildingBlock.Vault;
using NovaCore.BuildingBlock.Vault.Configuration;
using NovaCore.Notifications.API;
using NovaCore.Notifications.Application;
using NovaCore.Notifications.Infrastructure;
using NovaCore.Notifications.Infrastructure.Tenancy;
using NovaCore.Notifications.Persistence;

using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Personal secret files are added after environment variables and the command line, so they always win; only Vault is read later
builder.Configuration
    .AddJsonFile(
        "appsettings.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.secret.json",
        optional: true,
        reloadOnChange: false);

var vault = builder.Configuration
    .GetSection("Vault")
    .Get<VaultOptions>() ?? new();
await builder.Configuration.AddVaultSecretsAsync(vault);

builder.Host.UseSerilog((context, config) => config
    .ConfigureAppLogging(
        "notification-api",
        context.Configuration
            .GetSection("Logging:App")
            .Get<AppLoggingOptions>())
    // Request pipeline, EF commands and HTTP client chatter drown out the service logs
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .MinimumLevel.Override("System.Net.Http", LogEventLevel.Warning)
    .WriteToSeq(
        context.Configuration
            .GetSection("Logging:Seq")
            .Get<SeqLoggingOptions>() ?? new()
            {
                Enabled = false,
            }));

// Tenancy comes first: the database context follows the current tenant
// The port comes from configuration so a local run can sit beside the gateway; containers keep 8080
builder.WebHost.ConfigureKestrel(options =>
{
    var httpPort = int.Parse(
        builder.Configuration["ASPNETCORE_HTTP_PORT"] ?? "8080");
    options.ListenAnyIP(
        httpPort,
        listen => listen.Protocols = HttpProtocols.Http1);
});

builder.Services
    .AddTenancy(builder.Configuration)
    .AddPersistence(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation(builder.Configuration)
    .AddOtlpTracing(
        "notification-api",
        builder.Configuration
            .GetSection("Tracing")
            .Get<TracingOptions>() ?? new()
            {
                Enabled = false,
            },
        tracing => tracing
        .AddPersistenceTracing()
        .AddKafkaMessagingTracing()
        .AddInfrastructureTracing()
        .AddRedisCacheTracing());

var app = builder.Build();

// Migrations and seeding run separately, before this service starts
app.UseApplication();

app.Run();
