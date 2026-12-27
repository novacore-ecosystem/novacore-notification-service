using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Notifications.API.Security;

/// <summary>
/// Refuses callers who belong to a tenant, whatever permissions they hold
/// </summary>
public sealed class HostOperatorFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var user = context.HttpContext.User;
        var isRoot = bool.TryParse(user.FindFirst(AppClaimTypes.IsRoot)?.Value, out var flag) && flag;
        var isTenantUser = !string.IsNullOrEmpty(user.FindFirst(AppClaimTypes.TenantId)?.Value);
        if (isTenantUser && !isRoot)
            throw new ForbiddenException("Only platform operators may do this.");

        return await next(context);
    }
}
