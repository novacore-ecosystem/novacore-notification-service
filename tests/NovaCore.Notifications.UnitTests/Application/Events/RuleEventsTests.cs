using NovaCore.Notifications.Application.Common.Events;

namespace NovaCore.Notifications.UnitTests.Application.Events;

public sealed class RuleEventsTests
{
    [Fact]
    public void All_OffersTheSimpleValuesInCamelCase()
    {
        var ruleEvent = RuleEvents.All.Single(x => x.EventType == "OrderCreatedIntegrationEvent");

        ruleEvent.Variables.ShouldContain("orderId");
        ruleEvent.Variables.ShouldContain("totalAmount");
        ruleEvent.Variables.ShouldNotContain("items");
    }

    [Fact]
    public void All_LeavesSecretsOut()
    {
        var variables = RuleEvents.All
            .SelectMany(x => x.Variables)
            .ToArray();

        variables.ShouldNotBeEmpty();
        variables.ShouldAllBe(x => !RuleEvents.IsSecret(x));
    }

    [Theory]
    [InlineData("OrderCancelledIntegrationEvent", true)]
    [InlineData("SomethingElseHappened", false)]
    public void Contains_TellsWhetherRulesAreApplied(
        string eventType,
        bool expected)
    {
        RuleEvents.Contains(eventType).ShouldBe(expected);
    }
}
