using NovaCore.Notifications.Application.Features.Recipients.DTOs;

namespace NovaCore.Notifications.Application.Features.Recipients.Queries.ListRecipients;

public sealed record ListRecipientsQuery(
    string? Search,
    string? Role,
    int Page,
    int PageSize) : IQuery<PaginatedResult<RecipientDto>>;
