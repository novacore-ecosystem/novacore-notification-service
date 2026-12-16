using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Notifications.Domain.Campaigns.Enums;
using NovaCore.Notifications.Domain.Campaigns.ValueObjects;
using NovaCore.Notifications.Domain.Enums;
using NovaCore.Notifications.Domain.ValueObjects;

namespace NovaCore.Notifications.UnitTests.Domain.Campaigns.ValueObjects;

public sealed class CampaignScheduleTests
{
    private static readonly DateTime _start = new(
        2026,
        1,
        1,
        0,
        0,
        0,
        DateTimeKind.Utc);

    [Fact]
    public void Create_RecurringWithoutCron_Throws()
    {
        Should.Throw<InvalidArgumentException>(() => CampaignSchedule.Create(
            CampaignExecutionType.Recurring,
            _start));
    }

    [Fact]
    public void Create_EndBeforeStart_Throws()
    {
        Should.Throw<InvalidArgumentException>(() => CampaignSchedule.Create(
            CampaignExecutionType.Once,
            _start,
            _start.AddDays(-1)));
    }
}
