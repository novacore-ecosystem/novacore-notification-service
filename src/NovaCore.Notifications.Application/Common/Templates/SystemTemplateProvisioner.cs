using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Catalogs;

namespace NovaCore.Notifications.Application.Common.Templates;

/// <summary>
/// Stores the system templates a tenant does not have yet, so they can be listed and reworded.
/// </summary>
public sealed class SystemTemplateProvisioner(
    INotificationTemplateReadService templateReadService,
    INotificationTemplateWriteService templateWriteService) : ISystemTemplateProvisioner
{
    /// <summary>
    /// Adds the missing tenant defaults of the current tenant.
    /// </summary>
    public async Task EnsureDefaultsAsync(CancellationToken ct = default)
    {
        foreach (var definition in SystemTemplates.All)
        {
            var exists = await templateReadService.ExistsAsync(
                definition.Code,
                definition.Channel,
                null,
                ct);
            if (exists) continue;

            var template = NotificationTemplate.CreateSystem(
                definition,
                definition.Code,
                null,
                definition.Translations());
            await templateWriteService.AddAsync(template, ct);
        }
    }
}
