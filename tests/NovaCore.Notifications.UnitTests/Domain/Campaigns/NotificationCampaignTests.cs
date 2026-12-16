using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Notifications.Domain.Campaigns;
using NovaCore.Notifications.Domain.Campaigns.Enums;
using NovaCore.Notifications.Domain.Campaigns.ValueObjects;
using NovaCore.Notifications.Domain.Enums;
using NovaCore.Notifications.Domain.ValueObjects;

namespace NovaCore.Notifications.UnitTests.Domain.Campaigns;

public sealed class NotificationCampaignTests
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
    public void IsDue_OnlyWhenActiveAndStarted()
    {
        var campaign = Create();
        campaign.IsDue(_start).ShouldBeFalse();

        campaign.Activate();

        campaign.IsDue(_start.AddSeconds(-1)).ShouldBeFalse();
        campaign.IsDue(_start).ShouldBeTrue();
    }

    [Fact]
    public void RecordExecution_WithoutNextRun_Completes()
    {
        var campaign = Create();
        campaign.Activate();

        campaign.RecordExecution(_start, null);

        campaign.Status.ShouldBe(CampaignStatus.Completed);
    }

    [Fact]
    public void Update_WhileActive_Throws()
    {
        var campaign = Create();
        campaign.Activate();

        Should.Throw<InvalidStatusException>(() => campaign.Update(
            "New",
            null,
            campaign.GroupId,
            campaign.Schedule,
            campaign.Targets));
    }

    private static NotificationCampaign Create()
    {
        var target = new NotificationTarget
        {
            Channel = ChannelType.Email,
            TemplateId = Guid.NewGuid(),
        };
        var schedule = CampaignSchedule.Create(
            CampaignExecutionType.Once,
            _start);

        return NotificationCampaign.Create(
            "Campaign",
            null,
            Guid.NewGuid(),
            schedule,
            [target]);
    }
}
