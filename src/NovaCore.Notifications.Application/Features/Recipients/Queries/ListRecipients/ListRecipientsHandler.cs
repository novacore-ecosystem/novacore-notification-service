using NovaCore.Notifications.Application.Abstractions.Persistence.Recipients;
using NovaCore.Notifications.Application.Features.Recipients.DTOs;

namespace NovaCore.Notifications.Application.Features.Recipients.Queries.ListRecipients;

public sealed class ListRecipientsHandler(
    IRecipientReadService recipientReadService) : IQueryHandler<ListRecipientsQuery, PaginatedResult<RecipientDto>>
{
    public async Task<PaginatedResult<RecipientDto>> Handle(
        ListRecipientsQuery request,
        CancellationToken ct = default)
    {
        return await recipientReadService.ListAsync(
            request.Search,
            request.Role,
            request.Page,
            request.PageSize,
            ct);
    }
}
