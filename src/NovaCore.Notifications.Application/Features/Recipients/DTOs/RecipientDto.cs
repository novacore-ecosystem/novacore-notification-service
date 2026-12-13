using NovaCore.Notifications.Domain.Recipients;

namespace NovaCore.Notifications.Application.Features.Recipients.DTOs;

public sealed record RecipientDto(
    Guid Id,
    string Email,
    string DisplayName,
    string? Language,
    string[] Roles)
{
    public static RecipientDto From(Recipient recipient)
        => new(
            recipient.Id,
            recipient.Email,
            recipient.DisplayName,
            recipient.Language,
            [.. recipient.Roles]);
}
