using System.Text.Json;

using Microsoft.Extensions.Options;

using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.Contract.Users.Events;
using NovaCore.Notifications.Application.Features.Events.Commands.ApplyRules;
using NovaCore.Notifications.Application.Features.Events.Commands.SendPasswordReset;
using NovaCore.Notifications.Application.Features.Events.Commands.SendVerificationCode;
using NovaCore.Notifications.Infrastructure.Messaging.Configuration;
using NovaCore.Notifications.Infrastructure.Messaging.Consumers;
using NovaCore.Notifications.Infrastructure.Messaging.Processing;
using NovaCore.Notifications.Infrastructure.Tenancy;

namespace NovaCore.Notifications.UnitTests.Infrastructure.Messaging.Consumers;

public sealed class AccountEventConsumerTests
{
    private readonly AccountEventConsumer _consumer = new(
        Substitute.For<ITenantRunner>(),
        Options.Create(new MessagingSourceSettings()),
        Substitute.For<IAppLogger<SourceEventConsumer>>());

    [Fact]
    public void Topics_ArePrefixedWithTheSourceService()
    {
        _consumer.Topics.ShouldContain("account-service.emailverificationcoderequestedintegrationevent");
    }

    [Fact]
    public void Plan_VerificationCode_KeepsTheEventIdentity()
    {
        var sent = new EmailVerificationCodeRequestedIntegrationEvent(
            "a@b.c",
            "123456",
            15);
        var message = JsonSerializer.Serialize(sent);

        var plan = _consumer.Plan(
            nameof(EmailVerificationCodeRequestedIntegrationEvent),
            message);

        var command = plan!.Commands
            .ShouldHaveSingleItem()
            .ShouldBeOfType<SendVerificationCodeCommand>();
        command.Code.ShouldBe("123456");
        command.RequestId.ShouldBe(sent.CorrelationId);
    }

    [Fact]
    public void Plan_VerificationCodeOfAnApp_RunsInItsTenantWithItsApp()
    {
        var tenantId = Guid.CreateVersion7();
        var appId = Guid.CreateVersion7();
        var sent = new EmailVerificationCodeRequestedIntegrationEvent(
            "a@b.c",
            "123456",
            15,
            TenantId: tenantId,
            AppId: appId);
        var message = JsonSerializer.Serialize(sent);

        var plan = _consumer.Plan(
            nameof(EmailVerificationCodeRequestedIntegrationEvent),
            message);

        plan.ShouldNotBeNull().TenantId.ShouldBe(tenantId);
        var command = plan.Commands
            .ShouldHaveSingleItem()
            .ShouldBeOfType<SendVerificationCodeCommand>();
        command.AppId.ShouldBe(appId);
    }

    [Fact]
    public void Plan_PasswordResetOfAnApp_RunsInItsTenantWithItsApp()
    {
        var tenantId = Guid.CreateVersion7();
        var appId = Guid.CreateVersion7();
        var sent = new PasswordResetRequestedIntegrationEvent(
            "account",
            "a@b.c",
            "https://x",
            15,
            TenantId: tenantId,
            AppId: appId);
        var message = JsonSerializer.Serialize(sent);

        var plan = _consumer.Plan(
            nameof(PasswordResetRequestedIntegrationEvent),
            message);

        plan.ShouldNotBeNull().TenantId.ShouldBe(tenantId);
        var command = plan.Commands
            .ShouldHaveSingleItem()
            .ShouldBeOfType<SendPasswordResetCommand>();
        command.AppId.ShouldBe(appId);
    }

    [Fact]
    public void Plan_NewProfile_LeavesThePasswordOutOfRuleValues()
    {
        var sent = new UserProfileCreatedIntegrationEvent(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "a@b.c",
            "a",
            "An",
            "",
            "Nguyen",
            TempPassword: "hunter2");
        var message = JsonSerializer.Serialize(sent);

        var plan = _consumer.Plan(
            nameof(UserProfileCreatedIntegrationEvent),
            message);

        plan!.TenantId.ShouldBe(sent.TenantId);
        var rules = plan.Commands
            .OfType<ApplyRulesCommand>()
            .ShouldHaveSingleItem();
        rules.Variables["email"].ShouldBe("a@b.c");
        rules.Variables.Values.ShouldNotContain("hunter2");
    }

    [Fact]
    public void Plan_UnknownEvent_ReturnsNull()
    {
        _consumer.Plan("Something", "{}").ShouldBeNull();
    }
}
