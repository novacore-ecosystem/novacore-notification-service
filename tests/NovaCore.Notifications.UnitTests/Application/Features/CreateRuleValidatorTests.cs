using NovaCore.Notifications.Application.Features.Rules.Commands.CreateRule;

namespace NovaCore.Notifications.UnitTests.Application.Features;

public sealed class CreateRuleValidatorTests
{
    [Theory]
    [InlineData("OrderCreatedIntegrationEvent", true)]
    [InlineData("SomethingElseHappened", false)]
    public void Validate_AcceptsOnlyEventsRulesAreAppliedTo(
        string eventType,
        bool expected)
    {
        var command = new CreateRuleCommand(
            "Rule",
            null,
            eventType,
            []);

        var result = new CreateRuleValidator().Validate(command);

        result.IsValid.ShouldBe(expected);
    }
}
