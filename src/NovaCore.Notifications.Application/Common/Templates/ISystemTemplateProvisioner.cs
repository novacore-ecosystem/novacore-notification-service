namespace NovaCore.Notifications.Application.Common.Templates;

public interface ISystemTemplateProvisioner
{
    Task EnsureDefaultsAsync(CancellationToken ct = default);
}
