using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Abstractions.Delivery;

public interface IDispatchHoldStore
{
    /// <summary>
    /// Lists every hold.
    /// </summary>
    /// <returns>A collection of holds</returns>
    Task<IReadOnlyList<DispatchHold>> ListAsync(CancellationToken ct = default);

    /// <summary>
    /// Saves a new hold.
    /// </summary>
    /// <param name="hold">Hold</param>
    Task AddAsync(
        DispatchHold hold,
        CancellationToken ct = default);

    /// <summary>
    /// Removes a hold.
    /// </summary>
    /// <param name="id">Hold id</param>
    /// <param name="tenantId">Tenant to stay within, or null for any</param>
    /// <returns>False when there was none</returns>
    Task<bool> DeleteAsync(
        Guid id,
        Guid? tenantId,
        CancellationToken ct = default);
}
