using NovaCore.Notifications.Infrastructure.ExternalApis.Zalo.Models;

using Refit;

namespace NovaCore.Notifications.Infrastructure.ExternalApis.Zalo.Apis;

/// <summary>
/// OA APIs of Zalo, version 3.0
/// </summary>
public interface IZaloOaApiV3
{
    [Post("/v3.0/oa/message/cs")]
    Task<IApiResponse<ZaloSendAnswer>> SendCustomerServiceAsync(
        [Header(ZaloConstants.AccessTokenHeader)] string accessToken,
        [Body] ZaloSendRequest request,
        CancellationToken ct = default);
}
