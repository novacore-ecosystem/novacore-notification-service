using NovaCore.Notifications.Domain.Campaigns.Enums;

namespace NovaCore.Notifications.Application.Features.Campaigns.Commands.UpdateCampaign;

public sealed record UpdateCampaignCommand(
    Guid Id,
    string Name,
    string? Description,
    Guid GroupId,
    CampaignExecutionType ExecutionType,
    DateTime StartAt,
    DateTime? EndAt,
    string? CronExpression,
    NotificationTarget[] Targets) : ICommand;
