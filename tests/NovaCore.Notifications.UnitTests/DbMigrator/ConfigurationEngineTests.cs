using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NovaCore.Notifications.Application.Common.Templates;
using NovaCore.Notifications.DbMigrator.Hosting;

namespace NovaCore.Notifications.UnitTests.DbMigrator;

public sealed class ConfigurationEngineTests
{
    [Fact]
    public async Task BuildServices_CanSeedTheSystemTemplates()
    {
        var settings = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=test;Username=u;Password=p",
            ["ConnectionStrings:MongoDB"] = "mongodb://localhost:27017",
            ["Kafka:BootstrapServers"] = "localhost:9092",
        };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        await using var provider = ConfigurationEngine.BuildServices(configuration)
            .BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        scope.ServiceProvider
            .GetRequiredService<ISystemTemplateProvisioner>()
            .ShouldNotBeNull();
    }
}
