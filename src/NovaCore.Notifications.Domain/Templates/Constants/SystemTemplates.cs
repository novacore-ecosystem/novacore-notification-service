using NovaCore.Notifications.Domain.Templates.ValueObjects;

namespace NovaCore.Notifications.Domain.Templates.Constants;

/// <summary>
/// The templates the system sends on its own. Each belongs to exactly one event
/// </summary>
/// <remarks>
/// They work without any stored template; a stored one only changes the wording.
/// </remarks>
public static class SystemTemplates
{
    public const string EmailVerificationCode = "email-verification-code";
    public const string EmailVerificationLink = "email-verification-link";
    public const string PasswordReset = "password-reset";
    public const string Welcome = "welcome";
    public const string OrderConfirmed = "order-confirmed";
    public const string OrderCancelled = "order-cancelled";

    private static readonly TemplateVariable _expiresInMinutes = new(
        "expiresInMinutes",
        "Minutes until it expires",
        false);
    private static readonly TemplateVariable _orderId = new(
        "orderId",
        "Order id",
        true);

    /// <summary>Every system template</summary>
    public static IReadOnlyList<SystemTemplate> All { get; } =
    [
        new(
            EmailVerificationCode,
            ChannelType.Email,
            "EmailVerificationCodeRequestedIntegrationEvent",
            "Code that proves ownership of an email address",
            [
                new(
                    "code",
                    "Verification code",
                    true),
                _expiresInMinutes,
            ],
            [
                new(
                    "en",
                    "Your verification code",
                    "<h2>Verify your email address</h2><p>Your code is <strong>{{code}}</strong>.</p><p>It expires in {{expiresInMinutes}} minutes. Ignore this email if you did not ask for it.</p>"),
                new(
                    "vi",
                    "Mã xác thực của bạn",
                    "<h2>Xác thực địa chỉ email</h2><p>Mã của bạn là <strong>{{code}}</strong>.</p><p>Mã hết hạn sau {{expiresInMinutes}} phút. Hãy bỏ qua email này nếu bạn không yêu cầu.</p>"),
            ]),
        new(
            EmailVerificationLink,
            ChannelType.Email,
            "EmailVerificationRequestedIntegrationEvent",
            "Link that proves ownership of an email address",
            [new(
                "verificationLink",
                "Verification link",
                true)],
            [
                new(
                    "en",
                    "Verify your email address",
                    "<h2>Verify your email address</h2><p><a href=\"{{verificationLink}}\">Verify email</a></p><p>Ignore this email if you did not create an account.</p>"),
                new(
                    "vi",
                    "Xác thực địa chỉ email",
                    "<h2>Xác thực địa chỉ email</h2><p><a href=\"{{verificationLink}}\">Xác thực email</a></p><p>Hãy bỏ qua email này nếu bạn không tạo tài khoản.</p>"),
            ]),
        new(
            PasswordReset,
            ChannelType.Email,
            "PasswordResetRequestedIntegrationEvent",
            "Link to choose a new password",
            [
                new(
                    "resetLink",
                    "Password reset link",
                    true),
                _expiresInMinutes,
            ],
            [
                new(
                    "en",
                    "Reset your password",
                    "<h2>Reset your password</h2><p><a href=\"{{resetLink}}\">Choose a new password</a></p><p>The link expires in {{expiresInMinutes}} minutes. Ignore this email if you did not ask for it.</p>"),
                new(
                    "vi",
                    "Đặt lại mật khẩu",
                    "<h2>Đặt lại mật khẩu</h2><p><a href=\"{{resetLink}}\">Chọn mật khẩu mới</a></p><p>Liên kết hết hạn sau {{expiresInMinutes}} phút. Hãy bỏ qua email này nếu bạn không yêu cầu.</p>"),
            ]),
        new(
            Welcome,
            ChannelType.InApp,
            "UserProfileCreatedIntegrationEvent",
            "Greeting of a new user",
            [new("displayName", "Name of the user", false)],
            [
                new(
                    "en",
                    "Welcome",
                    "Hi {{displayName}}, your account has been created."),
                new(
                    "vi",
                    "Chào mừng bạn",
                    "Chào {{displayName}}, tài khoản của bạn đã được tạo."),
            ]),
        new(
            OrderConfirmed,
            ChannelType.InApp,
            "OrderConfirmedIntegrationEvent",
            "An order was confirmed",
            [
                _orderId,
                new(
                    "totalAmount",
                    "Order total",
                    false),
            ],
            [
                new(
                    "en",
                    "Order confirmed",
                    "Your order {{orderId}} has been confirmed. Total: {{totalAmount}}."),
                new(
                    "vi",
                    "Đơn hàng đã được xác nhận",
                    "Đơn hàng {{orderId}} đã được xác nhận. Tổng tiền: {{totalAmount}}."),
            ]),
        new(
            OrderCancelled,
            ChannelType.InApp,
            "OrderCancelledIntegrationEvent",
            "An order was cancelled",
            [
                _orderId,
                new(
                    "reason",
                    "Why it was cancelled",
                    false),
            ],
            [
                new(
                    "en",
                    "Order cancelled",
                    "Your order {{orderId}} was cancelled ({{reason}})."),
                new(
                    "vi",
                    "Đơn hàng đã bị huỷ",
                    "Đơn hàng {{orderId}} đã bị huỷ ({{reason}})."),
            ]),
    ];

    /// <summary>
    /// Finds the system template of a code on a channel
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="channel">Channel</param>
    /// <returns>The definition, or null for a custom template</returns>
    public static SystemTemplate? Find(
        string code,
        ChannelType channel)
        => All.FirstOrDefault(x => x.Channel == channel && string.Equals(
            x.Code,
            code,
            StringComparison.OrdinalIgnoreCase));
}
