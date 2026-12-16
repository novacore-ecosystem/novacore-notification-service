using MediatR;

using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.Contract.Users.Events;
using NovaCore.Notifications.Application.Features.Events.Commands.ApplyRules;
using NovaCore.Notifications.Application.Features.Events.Commands.RegisterRecipient;
using NovaCore.Notifications.Application.Features.Events.Commands.SendPasswordReset;
using NovaCore.Notifications.Application.Features.Events.Commands.SendVerificationCode;
using NovaCore.Notifications.Application.Features.Events.Commands.SendVerificationLink;
using NovaCore.Notifications.Infrastructure.Messaging.Configuration;
using NovaCore.Notifications.Infrastructure.Messaging.Processing;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.Infrastructure.Messaging.Consumers;

/// <summary>
/// Sends account emails and keeps the recipient directory up to date
/// </summary>
public sealed class AccountEventConsumer(
    ITenantRunner tenantRunner,
    IOptions<MessagingSourceSettings> sources,
    IAppLogger<SourceEventConsumer> logger)
    : SourceEventConsumer(
        tenantRunner,
        sources.Value.Account,
        logger)
{
    protected override IReadOnlyList<string> EventTypes =>
    [
        nameof(EmailVerificationCodeRequestedIntegrationEvent),
        nameof(EmailVerificationRequestedIntegrationEvent),
        nameof(PasswordResetRequestedIntegrationEvent),
        nameof(UserRegisteredIntegrationEvent),
        nameof(UserProfileCreatedIntegrationEvent),
    ];

    public override EventPlan? Plan(
        string eventType,
        string message)
        => eventType switch
        {
            nameof(EmailVerificationCodeRequestedIntegrationEvent) => PlanCode(message),
            nameof(EmailVerificationRequestedIntegrationEvent) => PlanLink(message),
            nameof(PasswordResetRequestedIntegrationEvent) => PlanReset(message),
            nameof(UserRegisteredIntegrationEvent) => PlanRegistered(
                eventType,
                message),
            nameof(UserProfileCreatedIntegrationEvent) => PlanProfile(
                eventType,
                message),
            _ => null,
        };

    /// <summary>
    /// Plans the verification code email
    /// </summary>
    /// <param name="message">Event json</param>
    /// <returns>The plan</returns>
    private static EventPlan PlanCode(string message)
    {
        var received = Read<EmailVerificationCodeRequestedIntegrationEvent>(message);
        var command = new SendVerificationCodeCommand(
            received.Email,
            received.Code,
            received.ExpiresInMinutes,
            received.CorrelationId,
            received.AppId);

        return new EventPlan(received.TenantId, command);
    }

    /// <summary>
    /// Plans the verification link email
    /// </summary>
    /// <param name="message">Event json</param>
    /// <returns>The plan</returns>
    private static EventPlan PlanLink(string message)
    {
        var received = Read<EmailVerificationRequestedIntegrationEvent>(message);
        var command = new SendVerificationLinkCommand(
            received.Email,
            received.VerificationLink,
            received.CorrelationId,
            received.AppId);

        return new EventPlan(received.TenantId, command);
    }

    /// <summary>
    /// Plans the password reset email
    /// </summary>
    /// <param name="message">Event json</param>
    /// <returns>The plan</returns>
    private static EventPlan PlanReset(string message)
    {
        var received = Read<PasswordResetRequestedIntegrationEvent>(message);
        var command = new SendPasswordResetCommand(
            received.Email,
            received.ResetLink,
            received.ExpiresInMinutes,
            received.CorrelationId,
            received.AppId);

        return new EventPlan(received.TenantId, command);
    }

    /// <summary>
    /// Plans remembering a registered account
    /// </summary>
    /// <param name="eventType">Event name</param>
    /// <param name="message">Event json</param>
    /// <returns>The plan, or null when the account id is unreadable</returns>
    private static EventPlan? PlanRegistered(
        string eventType,
        string message)
    {
        var received = Read<UserRegisteredIntegrationEvent>(message);
        if (!Guid.TryParse(received.AccountId, out var userId)) return null;

        var register = new RegisterRecipientCommand(
            userId,
            received.Email,
            null,
            null,
            false);
        var rules = new ApplyRulesCommand(
            eventType,
            EventVariables.From(message),
            received.CorrelationId);

        return new EventPlan(
            null,
            register,
            rules);
    }

    /// <summary>
    /// Plans welcoming a new profile
    /// </summary>
    /// <param name="eventType">Event name</param>
    /// <param name="message">Event json</param>
    /// <returns>The plan</returns>
    private static EventPlan PlanProfile(
        string eventType,
        string message)
    {
        var received = Read<UserProfileCreatedIntegrationEvent>(message);
        var displayName = $"{received.FirstName} {received.LastName}".Trim();

        var register = new RegisterRecipientCommand(
            received.UserId,
            received.Email,
            displayName,
            received.Roles,
            true);
        var rules = new ApplyRulesCommand(
            eventType,
            EventVariables.From(message),
            received.CorrelationId);

        return new EventPlan(
            received.TenantId,
            register,
            rules);
    }
}
