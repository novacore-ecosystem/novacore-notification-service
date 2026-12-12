using NovaCore.Notifications.Application.Abstractions.Realtime;
using NovaCore.Notifications.Application.Abstractions.Tenancy;

namespace NovaCore.Notifications.Application.Features.Events.Commands.ApplyTenantVersion;

public sealed class ApplyTenantVersionHandler(
    ITenantContext tenantContext,
    IRealtimeNotifier realtimeNotifier) : ICommandHandler<ApplyTenantVersionCommand>
{
    public async Task Handle(
        ApplyTenantVersionCommand request,
        CancellationToken ct = default)
    {
        await tenantContext.RefreshAsync(request.TenantId, ct);

        var payload = new
        {
            request.TenantId,
            request.Version,
        };
        await realtimeNotifier.ToTenantAsync(
            request.TenantId,
            "TenantVersionChanged",
            payload,
            ct);
    }
}
