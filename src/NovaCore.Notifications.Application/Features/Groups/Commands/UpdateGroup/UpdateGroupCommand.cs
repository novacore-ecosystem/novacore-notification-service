using NovaCore.Notifications.Domain.Groups.Enums;

namespace NovaCore.Notifications.Application.Features.Groups.Commands.UpdateGroup;

public sealed record UpdateGroupCommand(
    Guid Id,
    string Name,
    string? Description,
    AudienceType AudienceType,
    Guid[]? UserIds,
    string[]? Roles) : ICommand;
