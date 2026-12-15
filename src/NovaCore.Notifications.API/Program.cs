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
using NovaCore.Notifications.API;
using NovaCore.Notifications.Application;
using NovaCore.Notifications.Infrastructure;
using NovaCore.Notifications.Infrastructure.Tenancy;
using NovaCore.Notifications.Persistence;

using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Personal settings win over the shared files; environment variables and then Vault still win over them
builder.Configuration
    .AddJsonFile(
        "appsettings.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddEnvironmentVariables()
    .AddCommandLine(args);

// Local runs may keep the Vault address, token and paths in the personal secret file
(string Variable, string Setting)[] vaultSettings =
[
    ("VAULT_ADDR", "Vault:Address"),
    ("VAULT_TOKEN", "Vault:Token"),
    ("VAULT_PATHS", "Vault:Paths")
];
foreach (var (variable, setting) in vaultSettings)
{
    if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(variable)))
        Environment.SetEnvironmentVariable(variable, builder.Configuration[setting]);
}

await builder.Configuration.AddVaultSecretsAsync();

builder.Host.UseSerilog((context, config) => config
    .ConfigureAppLogging("notification-api", context.Configuration.GetSection("Logging:App").Get<AppLoggingOptions>())
    .WriteToSeq(context.Configuration.GetSection("Logging:Seq").Get<SeqLoggingOptions>() ?? new() { Enabled = false }));

// Tenancy comes first: the database context follows the current tenant
builder.Services
    .AddTenancy(builder.Configuration)
    .AddPersistence(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation(builder.Configuration)
    .AddOtlpTracing(
        "notification-api",
        builder.Configuration.GetSection("Tracing").Get<TracingOptions>() ?? new() { Enabled = false },
        tracing => tracing
        .AddPersistenceTracing()
        .AddKafkaMessagingTracing()
        .AddInfrastructureTracing()
        .AddRedisCacheTracing());

var app = builder.Build();

// Migrations and seeding belong to the DbMigrator, which runs before this service starts
app.UseApplication();

app.Run();
