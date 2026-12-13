namespace NovaCore.Notifications.Application.Common.Templates;

/// <summary>
/// Built-in texts used when a tenant has no template of the same code.
/// </summary>
public static class SystemTemplates
{
    /// <summary>Code sent to confirm an email address.</summary>
    public const string EmailVerificationCode = "email-verification-code";
    /// <summary>Link sent to confirm an email address.</summary>
    public const string EmailVerificationLink = "email-verification-link";
    /// <summary>Link sent to choose a new password.</summary>
    public const string PasswordReset = "password-reset";
    /// <summary>Greeting of a new user.</summary>
    public const string Welcome = "welcome";
    /// <summary>An order was confirmed.</summary>
    public const string OrderConfirmed = "order-confirmed";
    /// <summary>An order was cancelled.</summary>
    public const string OrderCancelled = "order-cancelled";

    /// <summary>Codes every tenant and app gets an editable email template for.</summary>
    public static IReadOnlyList<string> Required { get; } = [EmailVerificationCode, EmailVerificationLink, PasswordReset, Welcome];

    private static readonly Dictionary<string, Dictionary<string, TemplateText>> _texts = new(StringComparer.OrdinalIgnoreCase)
    {
        [EmailVerificationCode] = new()
        {
            ["en"] = new(
                "Your verification code",
                "<h2>Verify your email address</h2><p>Your code is <strong>{{code}}</strong>.</p><p>It expires in {{expiresInMinutes}} minutes. Ignore this email if you did not ask for it.</p>"),
            ["vi"] = new(
                "Mã xác thực của bạn",
                "<h2>Xác thực địa chỉ email</h2><p>Mã của bạn là <strong>{{code}}</strong>.</p><p>Mã hết hạn sau {{expiresInMinutes}} phút. Hãy bỏ qua email này nếu bạn không yêu cầu.</p>"),
        },
        [EmailVerificationLink] = new()
        {
            ["en"] = new(
                "Verify your email address",
                "<h2>Verify your email address</h2><p><a href=\"{{verificationLink}}\">Verify email</a></p><p>Ignore this email if you did not create an account.</p>"),
            ["vi"] = new(
                "Xác thực địa chỉ email",
                "<h2>Xác thực địa chỉ email</h2><p><a href=\"{{verificationLink}}\">Xác thực email</a></p><p>Hãy bỏ qua email này nếu bạn không tạo tài khoản.</p>"),
        },
        [PasswordReset] = new()
        {
            ["en"] = new(
                "Reset your password",
                "<h2>Reset your password</h2><p><a href=\"{{resetLink}}\">Choose a new password</a></p><p>The link expires in {{expiresInMinutes}} minutes. Ignore this email if you did not ask for it.</p>"),
            ["vi"] = new(
                "Đặt lại mật khẩu",
                "<h2>Đặt lại mật khẩu</h2><p><a href=\"{{resetLink}}\">Chọn mật khẩu mới</a></p><p>Liên kết hết hạn sau {{expiresInMinutes}} phút. Hãy bỏ qua email này nếu bạn không yêu cầu.</p>"),
        },
        [Welcome] = new()
        {
            ["en"] = new("Welcome to NovaCore", "Hi {{displayName}}, your account has been created."),
            ["vi"] = new("Chào mừng đến với NovaCore", "Chào {{displayName}}, tài khoản của bạn đã được tạo."),
        },
        [OrderConfirmed] = new()
        {
            ["en"] = new("Order confirmed", "Your order {{orderId}} has been confirmed. Total: {{totalAmount}}."),
            ["vi"] = new("Đơn hàng đã được xác nhận", "Đơn hàng {{orderId}} đã được xác nhận. Tổng tiền: {{totalAmount}}."),
        },
        [OrderCancelled] = new()
        {
            ["en"] = new("Order cancelled", "Your order {{orderId}} was cancelled ({{reason}})."),
            ["vi"] = new("Đơn hàng đã bị huỷ", "Đơn hàng {{orderId}} đã bị huỷ ({{reason}})."),
        },
    };

    /// <summary>
    /// Gets the built-in texts of a code, per language.
    /// </summary>
    /// <param name="code">Template code</param>
    /// <returns>Texts keyed by language code</returns>
    public static IReadOnlyDictionary<string, TemplateText> TextsOf(string code) => _texts[code];

    /// <summary>
    /// Finds the built-in text of a code.
    /// </summary>
    /// <param name="code">Template code</param>
    /// <param name="language">Wanted language</param>
    /// <param name="fallbackLanguage">Fallback language</param>
    /// <returns>The text, or null when the code is not built in</returns>
    public static TemplateText? Find(
        string code,
        string? language,
        string fallbackLanguage)
    {
        if (!_texts.TryGetValue(code, out var byLanguage)) return null;

        return byLanguage.GetValueOrDefault(language ?? fallbackLanguage)
            ?? byLanguage[fallbackLanguage];
    }
}
