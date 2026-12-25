namespace NovaCore.Notifications.Infrastructure.ExternalApis.Zalo;

public static class ZaloConstants
{
    /// <summary>Header that carries the access token</summary>
    public const string AccessTokenHeader = "access_token";
    /// <summary>Base address of the OA APIs</summary>
    public const string ApiUrl = "https://openapi.zalo.me";
    /// <summary>Setting key of the access token in the channel settings</summary>
    public const string AccessTokenSetting = "accessToken";
}
