using NovaCore.Notifications.Application.Abstractions.Persistence.Recipients;
using NovaCore.Notifications.Application.Abstractions.Persistence.Rules;
using NovaCore.Notifications.Application.Common.Targets;
using NovaCore.Notifications.Application.Features.Events.Commands.ApplyRules;
using NovaCore.Notifications.Domain.Rules;

namespace NovaCore.Notifications.UnitTests.Application.Features;

public sealed class ApplyRulesHandlerTests
{
    private readonly INotificationRuleReadService _rules = Substitute.For<INotificationRuleReadService>();
    private readonly ITargetDelivery _delivery = Substitute.For<ITargetDelivery>();

    [Fact]
    public async Task Handle_MatchingRule_DeliversToTheUserOfTheEvent()
    {
        var userId = Guid.CreateVersion7();
        var target = new NotificationTarget
        {
            Channel = ChannelType.InApp,
            TemplateId = Guid.CreateVersion7(),
        };
        var rule = NotificationRule.Create(
            "r",
            null,
            "OrderCreated",
            [target]);
        _rules
            .FindByEventAsync("OrderCreated", Arg.Any<CancellationToken>())
            .Returns([rule]);
        var handler = new ApplyRulesHandler(
            _rules,
            Substitute.For<IRecipientReadService>(),
            _delivery);
        var variables = new Dictionary<string, string>
        {
            ["customerId"] = userId.ToString(),
        };

        await handler.Handle(
            new ApplyRulesCommand(
                "OrderCreated",
                variables,
                "e1"));

        await _delivery.Received(1).DeliverAsync(
            Arg.Is<TargetedDelivery>(x => x!.UserId == userId && x.DedupPrefix == $"rule:{rule.Id}:e1"),
            Arg.Any<CancellationToken>());
    }
}
