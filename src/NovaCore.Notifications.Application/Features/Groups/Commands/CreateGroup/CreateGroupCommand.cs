using NovaCore.Notifications.Domain.Groups.Enums;

namespace NovaCore.Notifications.Application.Features.Groups.Commands.CreateGroup;

public sealed record CreateGroupCommand(
    string Name,
    string? Description,
    AudienceType AudienceType,
    Guid[]? UserIds,
    string[]? Roles) : ICommand<Guid>;
