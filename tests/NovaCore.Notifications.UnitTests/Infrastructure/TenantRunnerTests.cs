using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.MultiTenancy.Stores;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.UnitTests.Infrastructure;

public sealed class TenantRunnerTests
{
    private readonly ITenantStore _store = Substitute.For<ITenantStore>();

    [Fact]
    public async Task ListAsync_TenantsOff_ReturnsOnlyTheHost()
    {
        var tenantIds = await Sut().ListAsync();

        tenantIds.ShouldBe([null]);
        await _store.DidNotReceiveWithAnyArgs().ListAsync();
    }

    [Fact]
    public async Task RunAsync_TenantsOff_RunsAsTheHost()
    {
        var ran = false;

        await Sut().RunAsync(
            Guid.CreateVersion7(),
            (_, _) =>
            {
                ran = true;
                return Task.CompletedTask;
            });

        ran.ShouldBeTrue();
        await _store.DidNotReceiveWithAnyArgs().FindByIdAsync(default);
    }

    private TenantRunner Sut()
        => new(
            Substitute.For<ICurrentTenant>(),
            _store,
            new ServiceCollection()
                .BuildServiceProvider()
                .GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new TenancySettings()));
}
