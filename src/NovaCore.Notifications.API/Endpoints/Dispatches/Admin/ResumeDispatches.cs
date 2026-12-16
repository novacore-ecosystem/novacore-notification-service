using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Dispatches.Commands.ResumeDispatches;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed record ResumeDispatchesRequest(DispatchFilter? Filter);

public sealed class ResumeDispatchesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/dispatches/resume",
                async (
                    [FromBody] ResumeDispatchesRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new ResumeDispatchesCommand(
                        request.Filter ?? new());
                    var count = await sender.Send(command, ct);
                    return ApiResponse<long>.Ok(count);
                })
            .WithTags("Dispatches (Admin)")
            .RequirePermissions(NotificationsPermissions.Dispatch.Manage)
            .WithSummary("Notifications_ResumeDispatches")
            .WithDisplayName("Resume Dispatches API")
            .Produces<ApiResponse<long>>();
    }
}
