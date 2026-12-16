using NovaCore.Notifications.Application.Abstractions.Persistence.Campaigns;
using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;
using NovaCore.Notifications.Application.Abstractions.Persistence.Recipients;
using NovaCore.Notifications.Application.Common.Targets;
using NovaCore.Notifications.Application.Features.Campaigns.Commands.RunCampaign;
using NovaCore.Notifications.Domain.Campaigns;
using NovaCore.Notifications.Domain.Campaigns.Enums;
using NovaCore.Notifications.Domain.Campaigns.ValueObjects;
using NovaCore.Notifications.Domain.Groups;
using NovaCore.Notifications.Domain.Groups.Enums;
using NovaCore.Notifications.Domain.Recipients;

namespace NovaCore.Notifications.UnitTests.Application.Features;

public sealed class RunCampaignHandlerTests
{
    private readonly INotificationCampaignReadService _campaigns = Substitute.For<INotificationCampaignReadService>();
    private readonly INotificationGroupReadService _groups = Substitute.For<INotificationGroupReadService>();
    private readonly IRecipientReadService _recipients = Substitute.For<IRecipientReadService>();
    private readonly ITargetDelivery _delivery = Substitute.For<ITargetDelivery>();
    private readonly INotificationCampaignWriteService _writes = Substitute.For<INotificationCampaignWriteService>();

    [Fact]
    public async Task Handle_DueRecurring_DeliversAndPlansNextRun()
    {
        var group = NotificationGroup.Create(
            "All",
            null,
            AudienceType.All,
            null,
            null);
        var schedule = CampaignSchedule.Create(
            CampaignExecutionType.Recurring,
            DateTime.UtcNow.AddDays(-1),
            null,
            "0 9 * * *");
        var target = new NotificationTarget
        {
            Channel = ChannelType.InApp,
            TemplateId = Guid.CreateVersion7(),
        };
        var campaign = NotificationCampaign.Create(
            "c",
            null,
            group.Id,
            schedule,
            [target]);
        campaign.Activate();
        var recipient = Recipient.Create(
            Guid.CreateVersion7(),
            "a@b.c",
            "A",
            null);
        _campaigns
            .FindAsync(campaign.Id, Arg.Any<CancellationToken>())
            .Returns(campaign);
        _groups
            .FindAsync(group.Id, Arg.Any<CancellationToken>())
            .Returns(group);
        _recipients
            .ListByGroupAsync(
                default!,
                default,
                default,
                default)
            .ReturnsForAnyArgs([recipient]);

        await Sut().Handle(new RunCampaignCommand(campaign.Id));

        await _delivery.Received(1).DeliverAsync(
            Arg.Is<TargetedDelivery>(x => x!.UserId == recipient.Id && !x.IsRateLimited),
            Arg.Any<CancellationToken>());
        await _writes.Received(1).RecordExecutionAsync(
            campaign.Id,
            Arg.Any<DateTime>(),
            Arg.Is<DateTime?>(x => x > DateTime.UtcNow),
            Arg.Any<CancellationToken>());
    }

    private RunCampaignHandler Sut()
        => new(
            _campaigns,
            _groups,
            _recipients,
            _delivery,
            _writes,
            TimeProvider.System);
}
